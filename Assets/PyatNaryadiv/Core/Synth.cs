using System;

namespace PyatNaryadiv
{
    public enum Snd { Step, Boots, Door, Click, CamOn, Static, Ring, Knock, Scream, PowerDown, Win, Drums, Ambience, Paper, Speaker, Medals, Whistle }

    /// <summary>Звуки без файлів: прості синтезовані хвилі.</summary>
    public static class Synth
    {
        public const int Rate = 22050;
        public static float[] Make(Snd s)
        {
            switch (s)
            {
                case Snd.Medals: return Tinkle();
                case Snd.Whistle: return Gen(1.3f, (t, r) => t < 1.1f ? (Sin(2900 + 120 * Sin(28, t), t) * .5f + r * .08f) * Math.Min(1, t * 40) * (1 - t / 1.1f * .5f) : 0);
                case Snd.Step: return Hits(.7f, .28f, 70, .35f, 2);
                case Snd.Boots: return Hits(1.1f, .24f, 85, .6f, 4);
                case Snd.Knock: return Hits(.8f, .2f, 120, .9f, 3);
                case Snd.Drums: return Hits(4.4f, .22f, 60, .8f, 20);
                case Snd.Door: return Gen(.5f, (t, r) => (Sin(55, t) * .7f + r * .6f) * Exp(t, 9) + r * .15f * (t < .18f ? 1 : 0));
                case Snd.Click: return Gen(.06f, (t, r) => (Sin(900, t) + r * .4f) * Exp(t, 70) * .4f);
                case Snd.CamOn: return Gen(.25f, (t, r) => (r * .35f + Sin(1400 - 3000 * t, t) * .15f) * Exp(t, 10));
                case Snd.Static: return Gen(2f, (t, r) => r * .06f + Sin(100, t) * .03f);
                case Snd.Ring: return Gen(2f, (t, r) => t < 1.1f ? (Sin(440, t) + Sin(480, t)) * .2f * (Sin(22, t) > 0 ? 1 : .3f) : 0);
                case Snd.Paper: return Gen(.4f, (t, r) => r * .3f * Math.Abs(Sin(6, t)) * Exp(t, 5));
                case Snd.Speaker: return Gen(.35f, (t, r) => Sin(t < .17f ? 660 : 880, t) * .18f * Exp(t % .17f, 8));
                case Snd.PowerDown: return Gen(1.8f, (t, r) => Saw(160 * (float)Math.Exp(-t * 1.8), t) * .35f * (1 - t / 1.8f));
                case Snd.Ambience: return Gen(8f, (t, r) => Sin(50, t) * .07f + Sin(75, t) * .05f * (1 + Sin(.25f, t)) + Sin(37.5f, t) * .06f * (1 + Sin(.125f, t)) + r * .008f);
                case Snd.Win: return Tune(new[] { 523f, 523, 523, 659, 784, 659, 784, 1047 }, new[] { .14f, .14f, .14f, .28f, .28f, .14f, .28f, .9f });
                default: // скример: крик + мідні труби не в ноту
                    return Gen(1.7f, (t, r) =>
                    {
                        float v = 1 + .06f * Sin(13, t);
                        float a = Saw(430 * v, t) + Saw(457 * v, t) + Saw(611, t) + (Saw(903 * v, t)) * .7f;
                        return Clip((a * .5f + r * .7f) * 1.5f) * .85f * (1 - Math.Max(0, t - 1.2f) / .5f);
                    });
            }
        }
        /// <summary>Тихе дзеленчання медалей, однакове в обох вухах.</summary>
        static float[] Tinkle()
        {
            var a = new float[Rate]; var r = new Random(11);
            for (int n = 0; n < 9; n++)
            {
                int start = (int)(r.NextDouble() * .65 * Rate); float f = 2300 + (float)r.NextDouble() * 2400, amp = .18f + (float)r.NextDouble() * .2f;
                for (int i = start; i < a.Length; i++) { float t = (i - start) / (float)Rate; a[i] += (Sin(f, t) + .45f * Sin(f * 2.76f, t) + .2f * Sin(f * 5.4f, t)) * amp * Exp(t, 16); }
            }
            for (int i = 0; i < a.Length; i++) a[i] = Clip(a[i]);
            return a;
        }
        static float Sin(float f, float t) { return (float)Math.Sin(2 * Math.PI * f * t); }
        static float Saw(float f, float t) { float p = f * t; return 2 * (p - (float)Math.Floor(p)) - 1; }
        static float Exp(float t, float k) { return (float)Math.Exp(-t * k); }
        static float Clip(float v) { return Math.Max(-1, Math.Min(1, v)); }
        static float[] Gen(float len, Func<float, float, float> f)
        {
            var a = new float[(int)(len * Rate)]; var r = new Random(7);
            for (int i = 0; i < a.Length; i++) a[i] = Clip(f(i / (float)Rate, (float)r.NextDouble() * 2 - 1));
            return a;
        }
        static float[] Hits(float len, float gap, float freq, float vol, int n)
        {
            return Gen(len, (t, r) => { int k = (int)(t / gap); if (k >= n) return 0; float u = t - k * gap; return (Sin(freq * (1 - u), u) + r * .35f * Exp(u, 60)) * Exp(u, 16) * vol; });
        }
        static float[] Tune(float[] f, float[] d)
        {
            float total = 0; foreach (var x in d) total += x;
            return Gen(total, (t, r) => { int i = 0; float u = t; while (i < f.Length - 1 && u > d[i]) u -= d[i++]; return (Saw(f[i], t) * .5f + Sin(f[i] * 2, t) * .3f) * .4f * Math.Min(1, u * 60) * Exp(u, 2.2f); });
        }
    }
}
