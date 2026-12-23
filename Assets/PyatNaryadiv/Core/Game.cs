using System;
using System.Collections.Generic;

namespace PyatNaryadiv
{
    public enum Align { Left, Center, Right }

    /// <summary>Те, що гра просить у рушія. Координати віртуальні: 1280x720.</summary>
    public interface IHost
    {
        void Image(string key, Func<Canvas> make, float x, float y, float w, float h, float alpha);
        void Preload(string key, Func<Canvas> make); // намалювати заздалегідь у фоні
        void ClearPreload();                         // забути заготовки попередньої ночі
        void Fill(float x, float y, float w, float h, Col c);
        void Text(float x, float y, float w, float h, string s, int size, Col c, Align a, bool bold);
        void Play(Snd s, float volume);
        void Loop(Snd s, float volume);              // 0 = зупинити
        int LoadNight();
        void SaveNight(int n);
        void Quit();
    }

    public enum Screen { Menu, Briefing, Night, Scare, Dead, Survived, Ending }

    /// <summary>Екрани, керування та інтерфейс.</summary>
    public class Game
    {
        public const float VW = 1280, VH = 720;
        static readonly string[] RoomNames = { "ПЛАЦ", "АУДИТОРІЯ", "КАПТЕРКА", "МУЗЕЙ СЛАВИ", "ЛІВИЙ КОРИДОР", "ПРАВИЙ КОРИДОР", "КЛУБ", "ТУАЛЕТ", "ЇДАЛЬНЯ", "ЗБРОЙОВА" };
        // лівий верхній кут кнопки кожної камери на мапі; останній елемент — кабінет
        static readonly float[] MapX = { 1076, 1138, 1200, 1014, 1014, 1138, 952, 1200, 1138, 1014, 1076 },
                                MapY = { 448, 500, 500, 500, 556, 556, 500, 556, 448, 448, 612 };
        const float MapW = 52, MapH = 36, PanelX = 944, PanelY = 440, PanelW = 312, PanelH = 214;
        static readonly Col White = Col.Hex(0xf1ead6), Dim = Col.Hex(0xb8b29c), Gold = Col.Hex(0xe9bd4a), Red = Col.Hex(0xff6a50), Green = Col.Hex(0x8fe39a);

        struct Btn { public float X, Y, W, H; public Action Do; }

        public Screen Screen = Screen.Menu;
        public NightSim Sim;
        public float MouseX, MouseY;
        public bool Paused;
        readonly IHost host;
        readonly Random rng;
        readonly List<Btn> buttons = new List<Btn>();
        readonly List<int> bag = new List<int>();
        float clock, stateTime, sayLeft, sayPause, camNoise, speakerIn, paperAnswerIn;
        string sayWho = "", say = "", paperAnswer = "", result = "";
        Who paperWho;
        int night = 1, saved = 1;

        public Game(IHost h, int seed) { host = h; rng = new Random(seed); saved = Clamp(h.LoadNight()); night = saved; PreloadAll(night); }
        static int Clamp(int n) { return Math.Max(1, Math.Min(5, n)); }

        void Go(Screen s) { Screen = s; stateTime = 0; Paused = false; }
        public void StartNight(int n) { night = Clamp(n); host.Loop(Snd.Ambience, 0); Go(Screen.Briefing); host.Play(Snd.Speaker, .8f); }
        void BeginShift()
        {
            host.ClearPreload(); PreloadAll(night);
            Sim = new NightSim(night, rng.Next()); say = ""; sayLeft = 0; speakerIn = 30; paperAnswerIn = -1; Go(Screen.Night); host.Loop(Snd.Ambience, 1);
        }
        void ToMenu() { host.Loop(Snd.Ambience, 0); host.Loop(Snd.Static, 0); host.Loop(Snd.Ring, 0); Sim = null; Go(Screen.Menu); }

        void Say(string who, string text) { sayWho = who; say = text; sayLeft = 3f + text.Length * .055f; }

        // ---------- час ----------
        public void Tick(float dt)
        {
            clock += dt;
            if (Paused) return;
            stateTime += dt;
            if (Screen == Screen.Scare && stateTime > 1.6f) { Go(Screen.Dead); return; }
            if (Screen != Screen.Night) return;

            Sim.Tick(dt);
            sayLeft -= dt; camNoise = Math.Max(0, camNoise - dt * 2.5f);
            if (paperAnswerIn > 0) { paperAnswerIn -= dt; if (paperAnswerIn <= 0) Say(Name(paperWho), paperAnswer); }
            speakerIn -= dt;
            if (speakerIn <= 0 && !Sim.PowerOut)
            {
                if (sayLeft <= 0 && paperAnswerIn <= 0) { Say("ГУЧНОМОВЕЦЬ · НЕЗЛАМСЬКИЙ", NextSpeaker()); host.Play(Snd.Speaker, .5f); speakerIn = 38 + (float)rng.NextDouble() * 27; }
                else speakerIn = 2;
            }
            while (Sim.Events.Count > 0) Handle(Sim.Events.Dequeue());
            if (Screen == Screen.Night)
            {
                host.Loop(Snd.Static, Sim.CamOpen ? 1 : 0);
                host.Loop(Snd.Ring, Sim.PhoneLeft >= 0 ? 1 : 0);
            }
            else { host.Loop(Snd.Static, 0); host.Loop(Snd.Ring, 0); host.Loop(Snd.Ambience, 0); }
        }

        string NextSpeaker() // без повторів, доки не скінчаться всі
        {
            if (bag.Count == 0) for (int i = 0; i < Lines.Speaker.Length; i++) bag.Add(i);
            int k = rng.Next(bag.Count), id = bag[k]; bag.RemoveAt(k); return Lines.Speaker[id];
        }
        static string Name(Who w) { return w == Who.Colonel ? "ПОЛКОВНИК НЕЗЛАМСЬКИЙ" : w == Who.Quartermaster ? "ПРАПОРЩИК ТУШОНКА" : w == Who.Sergeant ? "СЕРЖАНТ ВІДБІЙ" : "ОРКЕСТР"; }
        const string Boss = "ГУЧНОМОВЕЦЬ · НЕЗЛАМСЬКИЙ";

        void Handle(GameEvent e)
        {
            switch (e.Type)
            {
                case Ev.Jingle: host.Play(Snd.Medals, .12f + .03f * night); break;
                case Ev.Step: host.Play(e.Who == Who.Colonel ? Snd.Boots : Snd.Step, .3f); if (Sim.CamOpen) camNoise = 1; break;
                case Ev.Arrived: host.Play(e.Who == Who.Colonel ? Snd.Boots : Snd.Step, .9f); if (Sim.CamOpen) camNoise = 1; break;
                case Ev.Blocked:
                    host.Play(Snd.Knock, 1); Say(Name(e.Who), Lines.Pick(rng, e.Who == Who.Colonel ? Lines.ColonelBlocked : e.Who == Who.Quartermaster ? Lines.QuarterBlocked : Lines.DrumBlocked)); break;
                case Ev.DoorToggle: host.Play(Snd.Door, .8f); break;
                case Ev.LightToggle: host.Play(Snd.Click, .8f); break;
                case Ev.CamToggle: host.Play(Snd.CamOn, .8f); camNoise = .7f; break;
                case Ev.CamSwitch: host.Play(Snd.Click, .8f); camNoise = .8f; break;
                case Ev.Ring: Say("ТЕЛЕФОН", "Невідомий номер. Дуже офіційний невідомий номер. Скидай!"); break;
                case Ev.PhoneDropped: host.Play(Snd.Click, 1); Say("ТЕЛЕФОН", Lines.Pick(rng, Lines.PhoneDropped)); break;
                case Ev.PhoneMissed: Say("ТЕЛЕФОН", Lines.Pick(rng, Lines.PhoneMissed)); break;
                case Ev.PaperUsed:
                    var x = Lines.Excuses[rng.Next(Lines.Excuses.Length)]; host.Play(Snd.Paper, 1); Say("ТИ", x[0]); paperWho = e.Who; paperAnswer = x[1]; paperAnswerIn = 2.4f; break;
                case Ev.PaperWasted: host.Play(Snd.Paper, 1); Say("КОРИДОР", Lines.Pick(rng, Lines.PaperWasted)); break;
                case Ev.DrumRun: host.Play(Snd.Drums, 1); Say("КЛУБ", "Оркестр пішов у наступ! ЛІВІ ДВЕРІ!"); break;
                case Ev.PowerOut: host.Play(Snd.PowerDown, 1); Say("ЩИТОК", Lines.Pick(rng, Lines.PowerOut)); break;
                case Ev.Caught:
                    host.Play(Snd.Scream, 1); result = Lines.Pick(rng, e.Who == Who.Colonel ? Lines.ColonelWin : e.Who == Who.Quartermaster ? Lines.QuarterWin : e.Who == Who.Sergeant ? Lines.SgtWin : Lines.DrumWin);
                    if (e.Kind == 1) result = result.Split('\n')[0] + "\n" + Lines.CaughtAway;
                    Go(Screen.Scare); break;
                case Ev.Order: host.Play(Snd.Speaker, .6f); Say(Boss, string.Format(Lines.Pick(rng, Lines.OrderGiven), Lines.Orders[e.Kind])); break;
                case Ev.OrderDone: host.Play(Snd.Win, .35f); Say(Boss, Lines.Rewards[e.Kind]); break;
                case Ev.OrderFailed: host.Play(Snd.Knock, .7f); Say(Boss, Lines.Penalties[e.Kind]); break;
                case Ev.NormFailed: host.Play(Snd.Knock, .7f); Say(Boss, Lines.NormFailed + " " + Lines.Penalties[e.Kind]); break;
                case Ev.Leave: case Ev.Return: host.Play(Snd.Door, .5f); break;
                case Ev.DeskOk: host.Play(Snd.Click, .6f); break;
                case Ev.DeskWrong: host.Play(Snd.Knock, .35f); break;
                case Ev.WorkTick: host.Play(Snd.Paper, .2f); break;
                case Ev.Shout: host.Play(Snd.Whistle, 1); Say("СЕРЖАНТ ВІДБІЙ", Lines.Pick(rng, Lines.SgtShout)); break;
                case Ev.SgtGone: Say("КОРИДОР", Lines.Pick(rng, Lines.SgtGone)); break;
                case Ev.Won:
                    host.Play(Snd.Win, .9f); if (night < 5 && night + 1 > saved) { saved = night + 1; host.SaveNight(saved); } Go(Screen.Survived); break;
            }
        }

        // ---------- ввід ----------
        public void Click(float x, float y)
        {
            for (int i = buttons.Count - 1; i >= 0; i--)
            {
                var b = buttons[i];
                if (x >= b.X && y >= b.Y && x < b.X + b.W && y < b.Y + b.H) { b.Do(); return; }
            }
        }
        /// <summary>k: A D Q E F H R W S, 0..9, Up Down Left Right, Space, Enter, Escape</summary>
        public void Key(string k)
        {
            if (Screen == Screen.Night)
            {
                if (k == "Escape") { Paused = !Paused; return; }
                if (Paused) return;
                if (Sim.Away) { if (k == "Space") Sim.Work(); else if (k == "R") Sim.GoBack(); return; }
                if (Sim.DeskActive)
                {
                    int d = k == "Up" || k == "W" ? 0 : k == "Right" || k == "D" ? 1 : k == "Down" || k == "S" ? 2 : k == "Left" || k == "A" ? 3 : -1;
                    if (d >= 0) Sim.DeskKey(d); else if (k == "H") Sim.DropCall();
                    return;
                }
                switch (k)
                {
                    case "R": Sim.StartOrder(); break;
                    case "A": Sim.ToggleDoor(true); break;
                    case "D": Sim.ToggleDoor(false); break;
                    case "Q": Sim.ToggleLight(true); break;
                    case "E": Sim.ToggleLight(false); break;
                    case "Space": Sim.ToggleCam(); break;
                    case "F": Sim.UsePaper(); break;
                    case "H": Sim.DropCall(); break;
                    default: if (k.Length == 1 && k[0] >= '0' && k[0] <= '9') Sim.SelectCam(k[0] == '0' ? 9 : k[0] - '1'); break;
                }
                return;
            }
            if (k == "Escape" && Screen != Screen.Menu && Screen != Screen.Scare) { ToMenu(); return; }
            if (k != "Enter" && k != "Space" || stateTime < .4f) return;
            switch (Screen)
            {
                case Screen.Menu: StartNight(saved); break;
                case Screen.Briefing: BeginShift(); break;
                case Screen.Dead: BeginShift(); break;
                case Screen.Survived: AfterSurvive(); break;
                case Screen.Ending: ToMenu(); break;
            }
        }
        void AfterSurvive() { if (night >= 5) Go(Screen.Ending); else StartNight(night + 1); }

        // ---------- малювання ----------
        void Button(float x, float y, float w, float h, string text, Action act, bool on = false, bool enabled = true, int size = 22)
        {
            bool hover = enabled && MouseX >= x && MouseX < x + w && MouseY >= y && MouseY < y + h;
            host.Fill(x, y, w, h, Col.Hex(on ? 0xe9bd4a : hover ? 0x8e2b1f : 0x23261f, enabled ? .94f : .7f));
            host.Text(x, y, w, h, text, size, on ? Col.Hex(0x1b1710) : enabled ? White : Col.Hex(0x8f8b7c), Align.Center, true);
            if (enabled) buttons.Add(new Btn { X = x, Y = y, W = w, H = h, Do = act });
        }
        void Full(string key, Func<Canvas> f, float a = 1) { host.Image(key, f, 0, 0, VW, VH, a); }
        void Noise(float a) { int n = (int)(clock * 18) % 3; Full("static" + n, () => Art.Static(n + 1), a); }

        public void Draw()
        {
            buttons.Clear();
            switch (Screen)
            {
                case Screen.Menu: DrawMenu(); break;
                case Screen.Briefing:
                    host.Fill(0, 0, VW, VH, Col.Hex(0x0b0c0a));
                    host.Text(140, 110, 1000, 60, "НІЧ " + night, 52, Gold, Align.Left, true);
                    host.Text(140, 185, 1000, 34, "Наказ зачитує полковник Незламський", 22, Dim, Align.Left, false);
                    string b = Lines.Briefing[night - 1]; int shown = Math.Min(b.Length, (int)(stateTime * 55));
                    host.Text(140, 245, 1000, 270, b.Substring(0, shown), 27, White, Align.Left, false);
                    Button(140, 560, 300, 58, "ЗАСТУПИТИ", BeginShift); break;
                case Screen.Night: DrawNight(); break;
                case Screen.Scare:
                    var w = Sim.Killer; float z = .8f + Math.Min(1, stateTime * 6) * .3f, sh = 26 * (1.7f - stateTime);
                    float ox = (float)(rng.NextDouble() - .5) * sh, oy = (float)(rng.NextDouble() - .5) * sh;
                    host.Image("scare" + w, () => Art.Scare(w), VW / 2 - VW * z / 2 + ox, VH / 2 - VH * z / 2 + oy, VW * z, VH * z, 1); Noise(.12f); break;
                case Screen.Dead:
                    host.Fill(0, 0, VW, VH, Col.Hex(0x100504)); Noise(Math.Max(.05f, .6f - stateTime));
                    string[] r = result.Split(new[] { '\n' }, 2);
                    host.Text(90, 190, 1100, 80, r[0], 56, Red, Align.Center, true); host.Text(190, 290, 900, 120, r[1], 28, White, Align.Center, false);
                    host.Text(190, 410, 900, 36, "Протримався до 0" + Sim.Hour + ":00 · ніч " + night, 21, Dim, Align.Center, false);
                    Button(350, 500, 280, 58, "ЩЕ РАЗ", BeginShift); Button(650, 500, 280, 58, "У МЕНЮ", ToMenu); break;
                case Screen.Survived:
                    Full("morning", Art.Morning); host.Fill(0, 220, VW, 190, new Col(0, 0, 0, .55f)); host.Text(0, 232, VW, 90, "06:00", 72, Gold, Align.Center, true);
                    host.Text(140, 326, 1000, 70, Lines.Survived[night - 1].Substring(7), 26, White, Align.Center, false);
                    Button(490, 500, 300, 58, night < 5 ? "НАСТУПНА НІЧ" : "ДЕМБЕЛЬ", AfterSurvive); break;
                case Screen.Ending:
                    Full("morning", Art.Morning); host.Fill(0, 0, VW, VH, new Col(0, 0, 0, .72f)); host.Text(0, 50, VW, 70, "ДЕМБЕЛЬ", 54, Gold, Align.Center, true);
                    host.Text(150, 140, 980, 420, Lines.Ending, 25, White, Align.Center, false); Button(490, 600, 300, 58, "У МЕНЮ", ToMenu); break;
            }
        }

        void DrawMenu()
        {
            Full("menu", Art.Menu); Noise(.04f);
            host.Text(80, 80, 900, 80, Lines.Title, 66, White, Align.Left, true); host.Text(84, 160, 700, 40, Lines.Subtitle, 27, Gold, Align.Left, false);
            Button(84, 240, 320, 56, "НОВА ГРА", () => StartNight(1)); if (saved > 1) Button(84, 306, 320, 56, "ПРОДОВЖИТИ · НІЧ " + saved, () => StartNight(saved));
            Button(84, 372, 320, 56, "ВИЙТИ", host.Quit);
            host.Text(84, 466, 640, 190, "A / D — двері      Q / E — світло в коридорі\nПробіл — камери, 1–9 і 0 — вибір камери\nF — показати довідку      R — виконати наказ\nH — скинути дзвінок      Esc — пауза", 20, Dim, Align.Left, false);
            host.Text(84, 668, 1000, 28, "Усі персонажі, кафедра та медалі вигадані. Медалі особливо.", 16, Dim, Align.Left, false);
        }

        void DrawNight()
        {
            var s = Sim;
            if (s.Away) DrawAway(); else if (s.CamOpen) DrawCams(); else DrawOffice();
            if (s.DeskActive) DrawDesk();

            // верхня панель
            host.Text(VW - 270, 18, 240, 50, "0" + s.Hour + ":00", 42, White, Align.Right, true); host.Text(VW - 270, 66, 240, 28, "Ніч " + night, 20, Dim, Align.Right, false);
            if (!s.PowerOut)
            {
                host.Text(30, 18, 330, 34, "Енергія " + (int)Math.Ceiling(s.Power) + "%", 26, s.Power < 20 ? Red : White, Align.Left, true);
                for (int i = 0; i < 5; i++) host.Fill(30 + i * 26, 58, 20, 12, i <= s.Usage ? (i < 2 ? Green : i < 3 ? Gold : Red) : new Col(1, 1, 1, .14f));
                if (!s.CamOpen && !s.Busy) Button(30, 82, 206, 36, s.Papers > 0 ? "Довідка [F]" + (s.Papers > 1 ? " ×" + s.Papers : "") : "Довідку з'їдено", s.UsePaper, false, s.Papers > 0, 17);
                if (s.Order != null && !s.Busy)
                {
                    var o = s.Order; int t = Math.Max(0, (int)Math.Ceiling(o.Deadline));
                    host.Fill(30, 126, 440, 66, new Col(0, 0, 0, .72f));
                    host.Text(42, 130, 420, 22, "НАКАЗ · " + t / 60 + ":" + (t % 60).ToString("00") + (o.Desk ? " · за столом" : " · КАМ " + (o.Room + 1) + " " + RoomNames[o.Room]), 16, t < 20 ? Red : Gold, Align.Left, true);
                    host.Text(42, 154, 420, 32, Lines.Orders[o.Id], 19, White, Align.Left, false);
                    Button(30, 198, 210, 36, "Виконати [R]", s.StartOrder, false, true, 17);
                }
                if (s.SgtGraceLeft >= 0 || s.SgtCheckLeft >= 0) host.Fill(240, 234, 800, 54, new Col(0, 0, 0, .8f));
                if (s.SgtGraceLeft >= 0 && (int)(clock * 6) % 2 == 0)
                    host.Text(0, 236, VW, 50, "ВІДБІЙ! ВИМКНИ СВІТЛО Й КАМЕРИ · " + (int)Math.Ceiling(s.SgtGraceLeft), 34, Red, Align.Center, true);
                if (s.SgtCheckLeft >= 0) host.Text(0, 236, VW, 40, "Тихо... сержант слухає · " + (int)Math.Ceiling(s.SgtCheckLeft), 26, Col.Hex(0xc98a7a), Align.Center, true);
                if (s.PhoneLeft >= 0) Button(500, 84, 400, 54, "СКИНУТИ ДЗВІНОК [H] · " + (int)Math.Ceiling(s.PhoneLeft), s.DropCall, (int)(clock * 5) % 2 == 0);
            }
            // субтитри
            if (sayLeft > 0)
            {
                float y = 548;
                host.Fill(190, y, 780 - (s.CamOpen ? 60 : -120), 92, new Col(0, 0, 0, .78f)); float w = 740 - (s.CamOpen ? 60 : -120);
                host.Text(210, y + 8, w, 24, sayWho, 16, Gold, Align.Left, true); host.Text(210, y + 32, w, 56, say, 20, White, Align.Left, false);
            }
            if (Paused)
            {
                buttons.Clear(); host.Fill(0, 0, VW, VH, new Col(0, 0, 0, .75f)); host.Text(0, 220, VW, 70, "ПЕРЕКУР", 54, Gold, Align.Center, true); host.Text(0, 296, VW, 34, "Навіть вороги стоять струнко", 22, White, Align.Center, false);
                Button(490, 370, 300, 56, "ПРОДОВЖИТИ", () => Paused = false); Button(490, 440, 300, 56, "У МЕНЮ", ToMenu);
            }
        }

        void Office(bool ll, bool lr, bool dl, bool dr, Who a, Who b, bool dark, bool preload, int med)
        {
            if (a != Who.Colonel && b != Who.Colonel) med = 0;
            string key = "office" + ll + lr + dl + dr + a + b + dark + med; Func<Canvas> f = () => Art.Office(ll, lr, dl, dr, a, b, dark, med);
            if (preload) host.Preload(key, f); else Full(key, f);
        }
        void Room(int cam, bool c, bool q, int d, bool preload, int med)
        {
            if (!c) med = 0;
            string key = "room" + cam + c + q + d + med; Func<Canvas> f = () => Art.Room(cam, c, q, d, med);
            if (preload) host.Preload(key, f); else Full(key, f);
        }
        void PreloadAll(int m) // щоб гра не смикалась, коли вперше вмикаєш світло чи камеру
        {
            host.Preload("menu", Art.Menu);
            for (int i = 0; i < 3; i++) { int n = i; host.Preload("static" + n, () => Art.Static(n + 1)); }
            const Who no = Who.None, C = Who.Colonel, Q = Who.Quartermaster;
            foreach (var w in new[] { C, Q, Who.Drum, Who.Sergeant }) { var k = w; host.Preload("scare" + k, () => Art.Scare(k)); }
            for (int x = 0; x < 4; x++)
            {
                bool dl = (x & 1) != 0, dr = (x & 2) != 0;
                Office(false, false, dl, dr, no, no, false, true, m); Office(true, false, dl, dr, no, no, false, true, m); Office(false, true, dl, dr, no, no, false, true, m);
                if (!dl) Office(true, false, dl, dr, C, no, false, true, m);
                if (!dr) { Office(false, true, dl, dr, no, C, false, true, m); Office(false, true, dl, dr, no, Q, false, true, m); }
            }
            Office(false, false, false, false, no, no, true, true, m);
            var qRooms = new[] { NightSim.Storage, NightSim.Canteen, NightSim.Classroom, NightSim.Toilet, NightSim.HallRight };
            for (int i = 0; i < NightSim.RoomCount; i++)
            {
                Room(i, false, false, 0, true, m); Room(i, true, false, 0, true, m);
                if (Array.IndexOf(qRooms, i) >= 0) { Room(i, false, true, 0, true, m); Room(i, true, true, 0, true, m); }
            }
            for (int d = 1; d < 4; d++) { Room(NightSim.Club, false, false, d, true, m); Room(NightSim.Club, true, false, d, true, m); }
            host.Preload("maplines", () => Art.MapLines(MapCX(), MapCY(), PanelX, PanelY, PanelW, PanelH));
            host.Preload("morning", Art.Morning);
        }
        static float[] MapCX() { var a = new float[MapX.Length]; for (int i = 0; i < a.Length; i++) a[i] = MapX[i] + MapW / 2; return a; }
        static float[] MapCY() { var a = new float[MapY.Length]; for (int i = 0; i < a.Length; i++) a[i] = MapY[i] + MapH / 2; return a; }

        void DrawOffice()
        {
            var s = Sim; bool ll = s.LightL, lr = s.LightR, dl = s.DoorL, dr = s.DoorR, dark = s.PowerOut;
            Who a = ll && !dl ? s.AtDoor(true) : Who.None, b = lr && !dr ? s.AtDoor(false) : Who.None;
            Office(ll, lr, dl, dr, a, b, dark, false, night);
            if (dark) { host.Fill(0, 0, VW, VH, new Col(0, 0, 0, .25f + .25f * (float)Math.Sin(clock * 3))); return; }
            host.Text(638, 134, 176, 104, "А ТИ\nСЛУЖИВ?", 29, Col.Hex(0x8e1f19), Align.Center, true); // плакат
            // силует за зачиненими дверима не видно: лише напис зі світлом
            if (s.Busy) return; // за зачиненими дверима нічого не видно: слухай кроки й медалі
            Button(24, 586, 140, 50, "Двері [A]", () => s.ToggleDoor(true), dl, true, 18); Button(24, 644, 140, 50, "Світло [Q]", () => s.ToggleLight(true), ll, true, 18);
            Button(1116, 586, 140, 50, "Двері [D]", () => s.ToggleDoor(false), dr, true, 18); Button(1116, 644, 140, 50, "Світло [E]", () => s.ToggleLight(false), lr, true, 18);
            Button(440, 652, 400, 44, "Камери [Пробіл]", s.ToggleCam, false, true, 19);
        }

        void DrawAway()
        {
            var s = Sim; int room = s.AwayRoom; var o = s.Order;
            Room(room, false, false, 0, false, night); host.Fill(0, 0, VW, VH, new Col(.12f, .08f, 0, .22f));
            host.Text(0, 22, VW, 40, "ТИ ТУТ · " + RoomNames[room], 26, Gold, Align.Center, true);
            host.Fill(300, 250, 680, 190, new Col(0, 0, 0, .74f));
            host.Text(320, 262, 640, 30, Lines.Orders[o.Id], 24, White, Align.Center, true);
            host.Fill(340, 312, 600, 22, new Col(1, 1, 1, .12f)); host.Fill(340, 312, 600 * Math.Min(1, o.Progress), 22, Gold);
            host.Text(320, 344, 640, 28, "ПРОБІЛ — працювати      R — бігом у кабінет", 20, Dim, Align.Center, true);
            host.Text(320, 380, 640, 50, Lines.AwayHints[(int)(clock / 6) % Lines.AwayHints.Length], 18, Col.Hex(0xe9a090), Align.Center, false);
            Button(490, 652, 300, 44, "Бігом назад [R]", s.GoBack, false, true, 19);
        }

        void DrawDesk()
        {
            var o = Sim.Order; host.Fill(0, 0, VW, VH, new Col(0, 0, 0, .62f));
            host.Fill(250, 170, 780, 300, new Col(.08f, .09f, .07f, .95f));
            host.Text(270, 186, 740, 34, Lines.Orders[o.Id], 28, White, Align.Center, true);
            host.Text(270, 226, 740, 28, "Норматив: " + Math.Max(0, o.NormLeft).ToString("0.0") + " с", 22, o.NormLeft < 3 ? Red : Gold, Align.Center, true);
            string[] arrows = { "↑", "→", "↓", "←" }; int n = o.Seq.Length; float bw = 60, gap = 10, x0 = 640 - (n * bw + (n - 1) * gap) / 2;
            for (int i = 0; i < n; i++)
            {
                var col = i < o.SeqPos ? Col.Hex(0x3f7a4a) : i == o.SeqPos ? Col.Hex(0xe9bd4a) : Col.Hex(0x2c2f28);
                host.Fill(x0 + i * (bw + gap), 280, bw, bw, col);
                host.Text(x0 + i * (bw + gap), 280, bw, bw, arrows[o.Seq[i]], 36, i == o.SeqPos ? Col.Hex(0x1b1710) : White, Align.Center, true);
            }
            host.Text(270, 370, 740, 60, "Стрілки або W A S D. Помилився — починай спочатку.\nПоки ти зайнятий, двері й камери без нагляду.", 19, Dim, Align.Center, false);
        }

        void DrawCams()
        {
            var s = Sim; int cam = s.Cam; bool c = s.Colonel.Room == cam, q = s.Quarter.Level > 0 && s.Quarter.Room == cam;
            int d = cam != NightSim.Club ? 0 : s.DrumRun >= 0 ? 3 : s.DrumSecondsTotal <= 0 || s.Drum < .4f ? 0 : s.Drum < .75f ? 1 : 2;
            Room(cam, c, q, d, false, night); Noise(.07f + camNoise * .8f);
            host.Text(0, 22, VW, 40, "КАМ " + (cam + 1) + " · " + RoomNames[cam], 26, White, Align.Center, true);
            if ((int)(clock * 1.5f) % 2 == 0) host.Text(30, 84, 200, 30, "● ЗАПИС", 19, Red, Align.Left, true);
            if (s.DrumSecondsTotal > 0)
            {
                host.Text(944, 392, 300, 24, "Оркестр" + (s.Drum > .75f ? ": ДИВИСЬ У КЛУБ!" : ""), 17, s.Drum > .75f ? Red : Dim, Align.Left, true);
                host.Fill(944, 418, 300, 12, new Col(0, 0, 0, .7f)); host.Fill(944, 418, 300 * Math.Min(1, s.Drum), 12, s.Drum > .75f ? Red : Gold);
            }
            host.Fill(PanelX, PanelY, PanelW, PanelH, new Col(0, 0, 0, .6f));
            host.Image("maplines", () => Art.MapLines(MapCX(), MapCY(), PanelX, PanelY, PanelW, PanelH), PanelX, PanelY, PanelW, PanelH, 1);
            for (int i = 0; i < NightSim.RoomCount; i++) { int k = i; Button(MapX[i], MapY[i], MapW, MapH, (i + 1).ToString(), () => s.SelectCam(k), i == cam, true, 19); }
            int o = NightSim.RoomCount; host.Fill(MapX[o], MapY[o], MapW, MapH - 4, Col.Hex(0x3f5a46)); host.Text(MapX[o], MapY[o], MapW, MapH - 4, "ТИ", 17, White, Align.Center, true);
            Button(440, 652, 400, 44, "Закрити камери [Пробіл]", s.ToggleCam, false, true, 19);
        }
    }
}
