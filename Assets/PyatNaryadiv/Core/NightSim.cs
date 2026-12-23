using System;
using System.Collections.Generic;

namespace PyatNaryadiv
{
    public enum Who { None, Colonel, Quartermaster, Drum }
    public enum Ev { Step, Arrived, Blocked, DoorToggle, LightToggle, CamToggle, CamSwitch, Ring, PhoneDropped, PhoneMissed,
                     PaperUsed, PaperWasted, DrumRun, Hour, PowerOut, Caught, Won }

    public struct GameEvent { public Ev Type; public Who Who; public bool Left; }

    /// <summary>Ворог, що ходить кімнатами. Path закінчується коридором; Pos == Path.Length означає "стоїть біля дверей".</summary>
    public class Enemy
    {
        public Who Id;
        public int Level;               // 0..20, як часто ходить
        public int[] Path;
        public int Pos;
        public bool GoesLeft;
        public float MoveTimer, DoorTimer;
        public bool AtDoor { get { return Pos >= Path.Length; } }
        public int Room { get { return AtDoor ? -1 : Path[Pos]; } }
    }

    /// <summary>Уся логіка однієї ночі. Нічого не знає про Unity, тому баланс легко міняти саме тут.</summary>
    public class NightSim
    {
        // ---- БАЛАНС: крути ці числа ----
        public const float HourSeconds = 45f;          // реальних секунд на одну ігрову годину
        public const float MovePeriod = 4.5f;          // як часто вороги "кидають кубик" на рух
        public const float DrainIdle = 0.15f;          // % енергії за секунду, коли все вимкнено
        public const float DrainPerDevice = 0.17f;    // + за кожні двері, світло, камеру
        static readonly int[] ColonelLevel = { 4, 5, 7, 9, 11 };
        static readonly int[] QuarterLevel = { 0, 3, 5, 7, 9 };
        static readonly float[] DrumSeconds = { 0, 75, 62, 52, 44 }; // за скільки оркестр заведеться без нагляду, 0 = вимкнено

        public const int Parade = 0, Classroom = 1, Storage = 2, Museum = 3, HallLeft = 4, HallRight = 5, Club = 6;
        public const int RoomCount = 7;

        public readonly int Night;                     // 1..5
        public float Time, Power = 100f;
        public bool DoorL, DoorR, LightL, LightR, CamOpen;
        public int Cam = Parade;
        public int Papers = 1;
        public float Drum;                             // 0..1
        public float DrumRun = -1;                     // >=0: біжить, секунд до дверей
        public float PhoneLeft = -1;                   // >=0: дзвонить
        public bool PowerOut; public float OutTimer;
        public bool Over, Won; public Who Killer;
        public readonly Enemy Colonel, Quarter;
        public readonly Queue<GameEvent> Events = new Queue<GameEvent>();

        readonly Random rng;
        float phoneIn;
        int lastHour;

        public NightSim(int night, int seed)
        {
            Night = Math.Max(1, Math.Min(5, night));
            rng = new Random(seed);
            Colonel = new Enemy { Id = Who.Colonel, Level = ColonelLevel[Night - 1], MoveTimer = 14f };
            Quarter = new Enemy { Id = Who.Quartermaster, Level = QuarterLevel[Night - 1], MoveTimer = 20f };
            NewRoute(Colonel); NewRoute(Quarter);
            phoneIn = Night == 1 ? 110f : Rnd(35, 60);
        }

        public int Hour { get { return Math.Min(6, (int)(Time / HourSeconds)); } }
        public float DrumSecondsTotal { get { return DrumSeconds[Night - 1]; } }
        public int Usage
        {
            get { return (DoorL ? 1 : 0) + (DoorR ? 1 : 0) + (LightL || LightR ? 1 : 0) + (CamOpen ? 1 : 0); }
        }

        float Rnd(float a, float b) { return a + (float)rng.NextDouble() * (b - a); }
        void Emit(Ev t, Who w = Who.None, bool left = false) { Events.Enqueue(new GameEvent { Type = t, Who = w, Left = left }); }

        void NewRoute(Enemy e)
        {
            e.Pos = 0;
            if (e.Id == Who.Colonel)
            {
                e.GoesLeft = rng.NextDouble() < 0.6;
                e.Path = e.GoesLeft ? new[] { Parade, Museum, HallLeft } : new[] { Parade, Classroom, HallRight };
            }
            else { e.GoesLeft = false; e.Path = new[] { Storage, Classroom, HallRight }; }
        }

        public Who AtDoor(bool left)
        {
            if (Colonel.AtDoor && Colonel.GoesLeft == left) return Who.Colonel;
            if (Quarter.AtDoor && Quarter.GoesLeft == left) return Who.Quartermaster;
            return Who.None;
        }

        // ---- дії гравця ----
        bool Locked { get { return Over || PowerOut; } }
        public void ToggleDoor(bool left)
        {
            if (Locked) return;
            if (left) DoorL = !DoorL; else DoorR = !DoorR;
            Emit(Ev.DoorToggle, Who.None, left);
        }
        public void ToggleLight(bool left)
        {
            if (Locked || CamOpen) return;
            if (left) { LightL = !LightL; LightR = false; } else { LightR = !LightR; LightL = false; }
            Emit(Ev.LightToggle, Who.None, left);
        }
        public void ToggleCam()
        {
            if (Locked) return;
            CamOpen = !CamOpen; LightL = LightR = false;
            Emit(Ev.CamToggle);
        }
        public void SelectCam(int i)
        {
            if (Locked || !CamOpen || i < 0 || i >= RoomCount || i == Cam) return;
            Cam = i; Emit(Ev.CamSwitch);
        }
        public void DropCall()
        {
            if (Locked || PhoneLeft < 0) return;
            PhoneLeft = -1; phoneIn = Rnd(45, 80); Emit(Ev.PhoneDropped);
        }
        /// <summary>Довідка: раз за ніч відсилає всіх, хто стоїть біля дверей.</summary>
        public void UsePaper()
        {
            if (Locked || Papers <= 0) return;
            Papers--;
            var who = Who.None;
            if (Quarter.AtDoor) { who = Who.Quartermaster; NewRoute(Quarter); Quarter.MoveTimer = 12; }
            if (Colonel.AtDoor) { who = Who.Colonel; NewRoute(Colonel); Colonel.MoveTimer = 12; }
            Emit(who == Who.None ? Ev.PaperWasted : Ev.PaperUsed, who);
        }

        // ---- час ----
        public void Tick(float dt)
        {
            if (Over) return;
            Time += dt;
            if (Time >= HourSeconds * 6) { Over = Won = true; Emit(Ev.Won); return; }
            if (Hour != lastHour)
            {
                lastHour = Hour; Emit(Ev.Hour);
                if (Hour >= 2 && Hour <= 4) { Colonel.Level++; if (Quarter.Level > 0) Quarter.Level++; }
            }

            if (PowerOut)
            {
                OutTimer -= dt;
                if (OutTimer <= 0) Catch(Who.Colonel, true);
                return;
            }

            Power -= (DrainIdle + DrainPerDevice * Usage) * dt;
            TickPhone(dt);
            TickEnemy(Colonel, dt);
            if (!Over) TickEnemy(Quarter, dt);
            if (!Over) TickDrum(dt);

            if (Power <= 0 && !Over)
            {
                Power = 0; PowerOut = true; OutTimer = Rnd(8, 18);
                DoorL = DoorR = LightL = LightR = CamOpen = false; PhoneLeft = -1;
                Emit(Ev.PowerOut);
            }
        }

        void TickPhone(float dt)
        {
            if (PhoneLeft >= 0)
            {
                PhoneLeft -= dt;
                if (PhoneLeft < 0) { Power -= 5; phoneIn = Rnd(45, 80); Emit(Ev.PhoneMissed); }
                return;
            }
            phoneIn -= dt;
            if (phoneIn <= 0) { PhoneLeft = 8; Emit(Ev.Ring); }
        }

        void TickEnemy(Enemy e, float dt)
        {
            if (e.Level <= 0) return;
            if (e.AtDoor)
            {
                e.DoorTimer -= dt;
                if (e.DoorTimer > 0) return;
                bool closed = e.GoesLeft ? DoorL : DoorR;
                if (closed)
                {
                    bool left = e.GoesLeft;
                    Power -= 1;
                    NewRoute(e); e.MoveTimer = Rnd(6, 10);
                    Emit(Ev.Blocked, e.Id, left);
                }
                else Catch(e.Id, e.GoesLeft);
                return;
            }
            e.MoveTimer -= dt;
            if (e.MoveTimer > 0) return;
            e.MoveTimer = MovePeriod;
            if (rng.Next(20) >= e.Level) return;
            bool last = e.Pos == e.Path.Length - 1;
            if (last && AtDoor(e.GoesLeft) != Who.None) return; // біля дверей уже черга
            e.Pos++;
            if (e.AtDoor) { e.DoorTimer = Rnd(11f, 14f) - Night * 0.7f; Emit(Ev.Arrived, e.Id, e.GoesLeft); }
            else Emit(Ev.Step, e.Id, e.GoesLeft);
        }

        void TickDrum(float dt)
        {
            float total = DrumSecondsTotal;
            if (total <= 0) return;
            if (DrumRun >= 0)
            {
                DrumRun -= dt;
                if (DrumRun >= 0) return;
                if (DoorL) { Drum = 0; Power -= 3; Emit(Ev.Blocked, Who.Drum, true); }
                else Catch(Who.Drum, true);
                return;
            }
            bool watched = CamOpen && Cam == Club;
            Drum += watched ? -dt / 7f : dt / total;
            if (Drum < 0) Drum = 0;
            if (Drum >= 1) { DrumRun = 4.5f; Emit(Ev.DrumRun, Who.Drum, true); }
        }

        void Catch(Who w, bool left) { Over = true; Killer = w; CamOpen = false; Emit(Ev.Caught, w, left); }
    }
}
