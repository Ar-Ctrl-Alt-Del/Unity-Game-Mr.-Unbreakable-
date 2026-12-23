using System;
using System.Collections.Generic;

namespace PyatNaryadiv
{
    public enum Who { None, Colonel, Quartermaster, Drum, Sergeant }
    public enum Ev { Step, Arrived, Blocked, DoorToggle, LightToggle, CamToggle, CamSwitch, Ring, PhoneDropped, PhoneMissed,
                     PaperUsed, PaperWasted, DrumRun, Hour, PowerOut, Caught, Won, Jingle,
                     Order, OrderDone, OrderFailed, NormFailed, Leave, Return, DeskOk, DeskWrong, WorkTick, Shout, SgtCheck, SgtGone }

    public struct GameEvent { public Ev Type; public Who Who; public bool Left; public int Kind; }

    /// <summary>Ворог, що блукає кімнатами. Коли стоїть біля дверей, Room == -1.</summary>
    public class Enemy
    {
        public Who Id;
        public int Level;               // 0..20, як часто ходить
        public int Room, Prev = -1;
        public bool AtDoor, DoorLeft;
        public float MoveTimer, DoorTimer;
        public bool[] Allowed;          // куди йому можна ходити
        public bool[] Doors;            // [0] ліві, [1] праві
        public float Purpose;           // шанс іти саме до тебе, а не куди заманеться
    }

    /// <summary>Наказ посеред ночі. Room == -1: виконується за столом (послідовність клавіш на норматив).</summary>
    public class Quest
    {
        public int Id, Room;
        public float Deadline, Progress, NormLeft;
        public int[] Seq; public int SeqPos;
        public bool Desk { get { return Room < 0; } }
    }

    /// <summary>Уся логіка однієї ночі. Нічого не знає про Unity, тому баланс легко міняти саме тут.</summary>
    public class NightSim
    {
        // ---- БАЛАНС: крути ці числа ----
        public const float HourSeconds = 45f;          // реальних секунд на одну ігрову годину
        public const float MovePeriod = 4.5f;          // середній час між спробами зробити крок
        public const float DrainIdle = 0.15f;          // % енергії за секунду, коли все вимкнено
        public const float DrainPerDevice = 0.17f;     // + за кожні двері, світло, камеру
        static readonly int[] ColonelLevel = { 6, 8, 9, 10, 12 };
        static readonly int[] QuarterLevel = { 0, 5, 6, 8, 10 };
        static readonly float[] DrumSeconds = { 0, 75, 62, 52, 44 }; // за скільки оркестр заведеться без нагляду, 0 = вимкнено
        static readonly float[] PhoneSeconds = { 5f, 4.5f, 4f, 3.5f, 3f }; // скільки дзвонить телефон, доки не з'їсть енергію
        public const float OrderSeconds = 90f;         // скільки часу на виконання наказу
        public const float SgtGrace = 2.5f, SgtWatch = 4f; // сержант: час, щоб усе вимкнути, і скільки сидіти в темряві
        /// <summary>Накази: кімната, де їх виконувати (-1 = за столом). Назви в Lines.Orders.</summary>
        public static readonly int[] OrderRooms = { 0, 7, 8, 3, -1, -1, -1, 2, 9 };

        // ---- КАРТА ----
        public const int Parade = 0, Classroom = 1, Storage = 2, Museum = 3, HallLeft = 4, HallRight = 5, Club = 6,
                         Toilet = 7, Canteen = 8, Armory = 9;
        public const int RoomCount = 10;
        /// <summary>Які кімнати з'єднані. Коридори ведуть ще й до дверей кабінету.</summary>
        public static readonly int[][] Links =
        {
            new[] { Armory, Canteen, Museum, Classroom },   // плац
            new[] { Parade, Canteen, Storage, HallRight },  // аудиторія
            new[] { Canteen, Classroom, Toilet },           // каптерка
            new[] { Parade, Armory, Club, HallLeft },       // музей
            new[] { Museum, Club },                         // лівий коридор
            new[] { Classroom, Toilet },                    // правий коридор
            new[] { Museum, HallLeft },                     // клуб
            new[] { Storage, HallRight },                   // туалет
            new[] { Parade, Classroom, Storage },           // їдальня
            new[] { Parade, Museum },                       // збройова
        };
        /// <summary>Скільки кроків від кімнати до дверей кабінету.</summary>
        public static readonly int[] Dist = Distances();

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
        float phoneIn, jingleIn = 4, orderIn, sgtIn, sgtGrace = -1, sgtCheck = -1;
        int lastHour, lastOrder = -1;
        public Quest Order;                            // поточний наказ або null
        public int AwayRoom = -1;                      // >=0: ти вийшов з кабінету виконувати наказ
        public bool DeskActive;                        // виконуєш наказ за столом
        public bool Away { get { return AwayRoom >= 0; } }
        public bool Busy { get { return Away || DeskActive; } }
        public float SgtGraceLeft { get { return sgtGrace; } }
        public float SgtCheckLeft { get { return sgtCheck; } }
        public float NormSeconds { get { return 11f - Night; } }

        public NightSim(int night, int seed)
        {
            Night = Math.Max(1, Math.Min(5, night));
            rng = new Random(seed);
            Colonel = new Enemy
            {
                Id = Who.Colonel, Level = ColonelLevel[Night - 1], MoveTimer = 12f,
                Allowed = Rooms(Parade, Classroom, Storage, Museum, HallLeft, HallRight, Club, Toilet, Canteen, Armory),
                Doors = new[] { true, true }, Purpose = 0.5f + 0.06f * Night,
            };
            Quarter = new Enemy
            {
                Id = Who.Quartermaster, Level = QuarterLevel[Night - 1], MoveTimer = 18f,
                Allowed = Rooms(Storage, Canteen, Classroom, Toilet, HallRight),
                Doors = new[] { false, true }, Purpose = 0.55f,
            };
            Colonel.Room = Night == 1 ? Parade : FarRoom(Colonel);
            Quarter.Room = Storage;
            phoneIn = Night == 1 ? 110f : Rnd(35, 60);
            orderIn = Night == 1 ? 60f : Rnd(30, 55);
            sgtIn = Rnd(50, 80);
        }

        static bool[] Rooms(params int[] r) { var a = new bool[RoomCount]; foreach (int i in r) a[i] = true; return a; }
        static int[] Distances()
        {
            var d = new int[RoomCount]; for (int i = 0; i < RoomCount; i++) d[i] = 99;
            var q = new Queue<int>(); d[HallLeft] = d[HallRight] = 1; q.Enqueue(HallLeft); q.Enqueue(HallRight);
            while (q.Count > 0) { int r = q.Dequeue(); foreach (int n in Links[r]) if (d[n] > d[r] + 1) { d[n] = d[r] + 1; q.Enqueue(n); } }
            return d;
        }

        public int Hour { get { return Math.Min(6, (int)(Time / HourSeconds)); } }
        public float DrumSecondsTotal { get { return DrumSeconds[Night - 1]; } }
        public int Usage
        {
            get { return (DoorL ? 1 : 0) + (DoorR ? 1 : 0) + (LightL || LightR ? 1 : 0) + (CamOpen ? 1 : 0); }
        }

        float Rnd(float a, float b) { return a + (float)rng.NextDouble() * (b - a); }
        void Emit(Ev t, Who w = Who.None, bool left = false, int kind = 0) { Events.Enqueue(new GameEvent { Type = t, Who = w, Left = left, Kind = kind }); }

        /// <summary>Випадкова дальня кімната (3 кроки від тебе), куди відходять після невдачі.</summary>
        int FarRoom(Enemy e)
        {
            var list = new List<int>();
            for (int i = 0; i < RoomCount; i++) if (e.Allowed[i] && Dist[i] >= 3 && i != Club) list.Add(i);
            return list[rng.Next(list.Count)];
        }
        void SendAway(Enemy e)
        {
            e.AtDoor = false; e.Room = FarRoom(e); e.Prev = -1;
        }

        public Who AtDoor(bool left)
        {
            if (Colonel.AtDoor && Colonel.DoorLeft == left) return Who.Colonel;
            if (Quarter.AtDoor && Quarter.DoorLeft == left) return Who.Quartermaster;
            return Who.None;
        }

        // ---- дії гравця ----
        bool Locked { get { return Over || PowerOut || Busy; } }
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
            if (Over || PowerOut || Away || PhoneLeft < 0) return;
            PhoneLeft = -1; phoneIn = Rnd(45, 80); Emit(Ev.PhoneDropped);
        }
        /// <summary>Довідка: раз за ніч відсилає всіх, хто стоїть біля дверей.</summary>
        public void UsePaper()
        {
            if (Locked || Papers <= 0) return;
            Papers--;
            var who = Who.None;
            if (Quarter.AtDoor) { who = Who.Quartermaster; SendAway(Quarter); Quarter.MoveTimer = 12; }
            if (Colonel.AtDoor) { who = Who.Colonel; SendAway(Colonel); Colonel.MoveTimer = 12; }
            Emit(who == Who.None ? Ev.PaperWasted : Ev.PaperUsed, who);
        }

        // ---- накази ----
        public void StartOrder()
        {
            if (Locked || Order == null) return;
            CamOpen = LightL = LightR = false;
            if (Order.Desk)
            {
                DeskActive = true; Order.SeqPos = 0; Order.NormLeft = NormSeconds;
                Order.Seq = new int[6 + Night]; for (int i = 0; i < Order.Seq.Length; i++) Order.Seq[i] = rng.Next(4);
                Emit(Ev.Leave, Who.None, false, -1);
            }
            else { AwayRoom = Order.Room; Emit(Ev.Leave, Who.None, false, Order.Room); }
        }
        /// <summary>Стрілка за столом: 0 вгору, 1 вправо, 2 вниз, 3 вліво.</summary>
        public void DeskKey(int dir)
        {
            if (!DeskActive || Over) return;
            if (dir == Order.Seq[Order.SeqPos]) { Order.SeqPos++; Emit(Ev.DeskOk); }
            else { Order.SeqPos = 0; Emit(Ev.DeskWrong); }
            if (Order.SeqPos >= Order.Seq.Length) { DeskActive = false; Complete(); }
        }
        /// <summary>Одне натискання роботи на виїзному наказі.</summary>
        public void Work()
        {
            if (!Away || Over) return;
            Order.Progress += 0.025f; Emit(Ev.WorkTick);
            if (Order.Progress >= 1) { AwayRoom = -1; Emit(Ev.Return); Complete(); }
        }
        public void GoBack()
        {
            if (!Away || Over) return;
            AwayRoom = -1; Emit(Ev.Return);
        }
        void Complete()
        {
            int k = rng.Next(3);
            if (k == 0) Power = Math.Min(100, Power + 12);
            else if (k == 1) Papers++;
            else { Colonel.Level = Math.Max(2, Colonel.Level - 3); if (!Colonel.AtDoor) { SendAway(Colonel); Colonel.MoveTimer = 20; } }
            EndOrder(); Emit(Ev.OrderDone, Who.None, false, k);
        }
        void Fail(bool norm)
        {
            DeskActive = false; AwayRoom = -1;
            int k = rng.Next(DrumSecondsTotal > 0 ? 3 : 2);
            if (k == 0) Power -= 10;
            else if (k == 1) Colonel.Level += 2;
            else Drum = Math.Min(.9f, Drum + .35f);
            EndOrder(); Emit(norm ? Ev.NormFailed : Ev.OrderFailed, Who.None, false, k);
        }
        void EndOrder() { Order = null; orderIn = Rnd(60, 100); }

        void TickOrder(float dt)
        {
            if (Order == null)
            {
                orderIn -= dt;
                if (orderIn > 0 || Time > HourSeconds * 5.6f) return;
                int id; do id = rng.Next(OrderRooms.Length); while (id == lastOrder);
                if (DrumSecondsTotal <= 0 && OrderRooms[id] < 0 && rng.NextDouble() < .5) id = 0;
                lastOrder = id;
                Order = new Quest { Id = id, Room = OrderRooms[id], Deadline = OrderSeconds };
                Emit(Ev.Order, Who.None, false, id);
                return;
            }
            Order.Deadline -= dt;
            if (DeskActive) { Order.NormLeft -= dt; if (Order.NormLeft <= 0) { Fail(true); return; } }
            else if (Order.Deadline <= 0 && !Away) { Fail(false); return; }
            if (Away)
            {
                if (Colonel.Room == AwayRoom) Catch(Who.Colonel, false);
                else if (Quarter.Level > 0 && Quarter.Room == AwayRoom) Catch(Who.Quartermaster, false);
            }
        }

        /// <summary>Сержант Відбій: кричить, і тоді світло та камери мають бути вимкнені.</summary>
        void TickSergeant(float dt)
        {
            if (Night < 3) return;
            if (sgtCheck >= 0)
            {
                if (LightL || LightR || CamOpen) { Catch(Who.Sergeant, false); return; }
                sgtCheck -= dt;
                if (sgtCheck < 0) { sgtIn = Rnd(70, 110) - Night * 6; Emit(Ev.SgtGone, Who.Sergeant); }
                return;
            }
            if (sgtGrace >= 0)
            {
                sgtGrace -= dt;
                if (sgtGrace < 0) { sgtCheck = SgtWatch; Emit(Ev.SgtCheck, Who.Sergeant); }
                return;
            }
            sgtIn -= dt;
            if (sgtIn > 0) return;
            if (Away) { sgtIn = 5; return; }
            sgtGrace = SgtGrace; Emit(Ev.Shout, Who.Sergeant);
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
            if (!Over) TickOrder(dt);
            if (!Over) TickSergeant(dt);
            TickJingle(dt);

            if (Power <= 0 && !Over)
            {
                Power = 0; PowerOut = true; OutTimer = Rnd(8, 18);
                DoorL = DoorR = LightL = LightR = CamOpen = false; PhoneLeft = -1;
                DeskActive = false; AwayRoom = -1; sgtGrace = sgtCheck = -1; Order = null; orderIn = 9999;
                Emit(Ev.PowerOut);
            }
        }

        /// <summary>Медалі тихо дзеленчать, коли полковник поруч. Звук без напрямку: з якого боку він, не зрозуміло.</summary>
        void TickJingle(float dt)
        {
            bool near = Colonel.AtDoor || Colonel.Room == HallLeft || Colonel.Room == HallRight;
            if (!near) { jingleIn = Math.Min(jingleIn, Rnd(1, 3)); return; }
            jingleIn -= dt;
            if (jingleIn <= 0) { jingleIn = Rnd(2.5f, 6.5f); Emit(Ev.Jingle, Who.Colonel); }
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
            if (phoneIn <= 0) { PhoneLeft = PhoneSeconds[Night - 1]; Emit(Ev.Ring); }
        }

        void TickEnemy(Enemy e, float dt)
        {
            if (e.Level <= 0) return;
            if (e.AtDoor)
            {
                if (sgtGrace >= 0 || sgtCheck >= 0) return; // під час відбою всі біля дверей стоять струнко й чекають
                e.DoorTimer -= dt;
                if (e.DoorTimer > 0) return;
                bool closed = e.DoorLeft ? DoorL : DoorR;
                if (closed)
                {
                    bool left = e.DoorLeft;
                    Power -= 1;
                    SendAway(e); e.MoveTimer = Rnd(6, 10);
                    Emit(Ev.Blocked, e.Id, left);
                }
                else Catch(e.Id, e.DoorLeft);
                return;
            }
            e.MoveTimer -= dt;
            if (e.MoveTimer > 0) return;
            e.MoveTimer = Rnd(MovePeriod * 0.5f, MovePeriod * 1.5f);   // ритм кроків рваний
            if (rng.Next(20) >= e.Level) return;
            // інколи полковник проскакує дві кімнати одразу
            int steps = e.Id == Who.Colonel && rng.NextDouble() < 0.07 + 0.03 * Night ? 2 : 1;
            for (int i = 0; i < steps && !e.AtDoor; i++) Step(e);
        }

        void Step(Enemy e)
        {
            if (e.Room == HallLeft || e.Room == HallRight)
            {
                bool left = e.Room == HallLeft;
                if (e.Doors[left ? 0 : 1] && AtDoor(left) == Who.None && rng.NextDouble() < 0.62 + 0.05 * Night)
                {
                    e.AtDoor = true; e.DoorLeft = left; e.Prev = e.Room; e.Room = -1;
                    e.DoorTimer = Rnd(11f, 14f) - Night * 0.7f;
                    Emit(Ev.Arrived, e.Id, left);
                    return;
                }
                if (rng.NextDouble() < 0.5) return; // постояв у коридорі, подумав про себе
            }
            var opts = new List<int>();
            foreach (int n in Links[e.Room]) if (e.Allowed[n] && n != e.Prev) opts.Add(n);
            if (opts.Count == 0) opts.Add(e.Prev);
            int next;
            var closer = opts.FindAll(n => Dist[n] < Dist[e.Room]);
            if (closer.Count > 0 && rng.NextDouble() < e.Purpose) next = closer[rng.Next(closer.Count)];
            else next = opts[rng.Next(opts.Count)];
            e.Prev = e.Room; e.Room = next;
            Emit(Ev.Step, e.Id, next == HallLeft);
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

        void Catch(Who w, bool left) { Over = true; Killer = w; CamOpen = false; DeskActive = false; Emit(Ev.Caught, w, left, Away ? 1 : 0); }
    }
}
