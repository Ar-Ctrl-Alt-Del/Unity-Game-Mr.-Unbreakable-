using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace PyatNaryadiv
{
    /// <summary>
    /// Місток між грою та Unity. Запускається сам після натискання Play у будь-якій сцені,
    /// нічого вішати на об'єкти не треба.
    /// </summary>
    public class UnityHost : MonoBehaviour, IHost
    {
        const string SaveKey = "PyatNaryadiv.Night";
        const int MaxTextures = 160;

        // Малювання йде у фоновому потоці, у відеопам'ять картинка вантажиться вже готова.
        struct Pixels { public int W, H; public Color32[] Data; }
        readonly ConcurrentQueue<KeyValuePair<string, Func<Canvas>>> jobs = new ConcurrentQueue<KeyValuePair<string, Func<Canvas>>>();
        readonly ConcurrentDictionary<string, Pixels> ready = new ConcurrentDictionary<string, Pixels>();
        volatile bool stopped;

        Game game;
        Texture2D white;
        GUIStyle style;
        AudioSource oneShot;
        float scale = 1, offX, offY;
        readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        readonly Queue<string> order = new Queue<string>();
        readonly Dictionary<Snd, AudioClip> clips = new Dictionary<Snd, AudioClip>();
        readonly Dictionary<Snd, AudioSource> loops = new Dictionary<Snd, AudioSource>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var go = new GameObject("PyatNaryadiv");
            DontDestroyOnLoad(go);
            go.AddComponent<UnityHost>();
        }

        void Awake()
        {
            if (Camera.main == null)
            {
                var cam = gameObject.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.cullingMask = 0;
            }
            if (Camera.main == null || Camera.main.GetComponent<AudioListener>() == null) gameObject.AddComponent<AudioListener>();

            white = new Texture2D(1, 1);
            white.SetPixel(0, 0, Color.white);
            white.Apply();
            oneShot = gameObject.AddComponent<AudioSource>();
            oneShot.playOnAwake = false;
            game = new Game(this, Environment.TickCount);
            new Thread(Worker) { IsBackground = true, Name = "PyatNaryadiv art" }.Start();
        }

        void Worker()
        {
            KeyValuePair<string, Func<Canvas>> job;
            while (!stopped)
            {
                if (jobs.TryDequeue(out job)) ready[job.Key] = Convert(job.Value());
                else Thread.Sleep(20);
            }
        }
        void OnDestroy() { stopped = true; }
        readonly HashSet<string> requested = new HashSet<string>();
        public void Preload(string key, Func<Canvas> make)
        {
            if (textures.ContainsKey(key) || !requested.Add(key)) return;
            jobs.Enqueue(new KeyValuePair<string, Func<Canvas>>(key, make));
        }
        public void ClearPreload()
        {
            KeyValuePair<string, Func<Canvas>> j;
            while (jobs.TryDequeue(out j)) { }
            ready.Clear(); requested.Clear();
        }

        void Update() { game.Tick(Mathf.Min(Time.deltaTime, 0.1f)); }

        void OnGUI()
        {
            scale = Mathf.Min(UnityEngine.Screen.width / Game.VW, UnityEngine.Screen.height / Game.VH);
            offX = (UnityEngine.Screen.width - Game.VW * scale) / 2;
            offY = (UnityEngine.Screen.height - Game.VH * scale) / 2;

            var e = Event.current;
            game.MouseX = (e.mousePosition.x - offX) / scale;
            game.MouseY = (e.mousePosition.y - offY) / scale;

            if (e.type == EventType.MouseDown && e.button == 0) { game.Click(game.MouseX, game.MouseY); e.Use(); }
            else if (e.type == EventType.KeyDown) { string k = KeyName(e.keyCode); if (k != null && !held.Contains(e.keyCode)) { held.Add(e.keyCode); game.Key(k); e.Use(); } }
            else if (e.type == EventType.KeyUp) held.Remove(e.keyCode);
            else if (e.type == EventType.Repaint)
            {
                if (style == null) style = new GUIStyle { wordWrap = true, richText = false, font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Helvetica", "Liberation Sans", "DejaVu Sans" }, 24) };
                Draw(white, 0, 0, UnityEngine.Screen.width, UnityEngine.Screen.height, Color.black);
                game.Draw();
                // чорні смуги по краях, щоб збільшений скример не вилазив за кадр
                if (offX > 0) { Draw(white, 0, 0, offX, UnityEngine.Screen.height, Color.black); Draw(white, UnityEngine.Screen.width - offX, 0, offX, UnityEngine.Screen.height, Color.black); }
                if (offY > 0) { Draw(white, 0, 0, UnityEngine.Screen.width, offY, Color.black); Draw(white, 0, UnityEngine.Screen.height - offY, UnityEngine.Screen.width, offY, Color.black); }
            }
        }

        readonly HashSet<KeyCode> held = new HashSet<KeyCode>(); // без автоповтору клавіш
        void OnApplicationFocus(bool focus) { held.Clear(); }

        static string KeyName(KeyCode k)
        {
            if (k >= KeyCode.Alpha0 && k <= KeyCode.Alpha9) return ((int)(k - KeyCode.Alpha0)).ToString();
            switch (k)
            {
                case KeyCode.A: case KeyCode.D: case KeyCode.Q: case KeyCode.E: case KeyCode.F: case KeyCode.H: case KeyCode.R: case KeyCode.W: case KeyCode.S: return k.ToString();
                case KeyCode.UpArrow: return "Up";
                case KeyCode.DownArrow: return "Down";
                case KeyCode.LeftArrow: return "Left";
                case KeyCode.RightArrow: return "Right";
                case KeyCode.Space: return "Space";
                case KeyCode.Return: case KeyCode.KeypadEnter: return "Enter";
                case KeyCode.Escape: return "Escape";
                default: return null;
            }
        }

        static void Draw(Texture2D t, float x, float y, float w, float h, Color c)
        {
            var old = GUI.color; GUI.color = c;
            GUI.DrawTexture(new Rect(x, y, w, h), t, ScaleMode.StretchToFill, true);
            GUI.color = old;
        }
        static Color Conv(Col c) { return new Color(c.R, c.G, c.B, c.A); }

        // ---------- IHost ----------
        public void Image(string key, Func<Canvas> make, float x, float y, float w, float h, float alpha)
        {
            Texture2D t;
            if (!textures.TryGetValue(key, out t))
            {
                if (order.Count >= MaxTextures) { string old = order.Dequeue(); Destroy(textures[old]); textures.Remove(old); }
                Pixels p;
                if (!ready.TryRemove(key, out p)) p = Convert(make());
                t = ToTexture(p); textures[key] = t; order.Enqueue(key);
            }
            Draw(t, offX + x * scale, offY + y * scale, w * scale, h * scale, new Color(1, 1, 1, alpha));
        }
        static Pixels Convert(Canvas c)
        {
            var px = new Color32[c.W * c.H];
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    int i = (y * c.W + x) * 4;
                    px[(c.H - 1 - y) * c.W + x] = new Color32(B(c.P[i]), B(c.P[i + 1]), B(c.P[i + 2]), B(c.P[i + 3]));
                }
            return new Pixels { W = c.W, H = c.H, Data = px };
        }
        static Texture2D ToTexture(Pixels p)
        {
            var t = new Texture2D(p.W, p.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            t.SetPixels32(p.Data); t.Apply();
            return t;
        }
        static byte B(float v) { return (byte)(Math.Max(0f, Math.Min(1f, v)) * 255f); }

        public void Fill(float x, float y, float w, float h, Col c) { Draw(white, offX + x * scale, offY + y * scale, w * scale, h * scale, Conv(c)); }

        public void Text(float x, float y, float w, float h, string s, int size, Col c, Align a, bool bold)
        {
            style.fontSize = Mathf.Max(8, Mathf.RoundToInt(size * scale));
            style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            bool oneLine = h < size * 2.2f;
            style.alignment = a == Align.Center ? TextAnchor.MiddleCenter : a == Align.Right ? TextAnchor.MiddleRight : oneLine ? TextAnchor.MiddleLeft : TextAnchor.UpperLeft;
            style.normal.textColor = Conv(c);
            GUI.Label(new Rect(offX + x * scale, offY + y * scale, w * scale, h * scale), s, style);
        }

        AudioClip Clip(Snd s)
        {
            AudioClip c;
            if (clips.TryGetValue(s, out c)) return c;
            var data = Synth.Make(s);
            c = AudioClip.Create(s.ToString(), data.Length, 1, Synth.Rate, false);
            c.SetData(data, 0);
            return clips[s] = c;
        }
        public void Play(Snd s, float volume) { oneShot.PlayOneShot(Clip(s), volume); }
        public void Loop(Snd s, float volume)
        {
            AudioSource src;
            if (!loops.TryGetValue(s, out src))
            {
                if (volume <= 0) return;
                src = gameObject.AddComponent<AudioSource>(); src.playOnAwake = false; src.loop = true; src.clip = Clip(s); loops[s] = src;
            }
            src.volume = volume;
            if (volume > 0 && !src.isPlaying) src.Play(); else if (volume <= 0 && src.isPlaying) src.Stop();
        }

        public int LoadNight() { return PlayerPrefs.GetInt(SaveKey, 1); }
        public void SaveNight(int n) { PlayerPrefs.SetInt(SaveKey, n); PlayerPrefs.Save(); }
        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
