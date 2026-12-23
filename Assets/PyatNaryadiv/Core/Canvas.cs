using System;

namespace PyatNaryadiv
{
    public struct Col
    {
        public float R, G, B, A;
        public Col(float r, float g, float b, float a = 1f) { R = r; G = g; B = b; A = a; }
        public static Col Hex(int rgb, float a = 1f) { return new Col((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, a); }
        public Col Mul(float k) { return new Col(R * k, G * k, B * k, A); }
        public Col Alpha(float a) { return new Col(R, G, B, a); }
    }

    /// <summary>Простий програмний растеризатор: уся графіка гри малюється кодом. (0,0) — лівий верхній кут.</summary>
    public class Canvas
    {
        public readonly int W, H;
        public readonly float[] P; // rgba
        public Canvas(int w, int h) { W = w; H = h; P = new float[w * h * 4]; }

        public void Set(int x, int y, Col c, float cover = 1f)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            float a = c.A * cover; if (a <= 0) return; if (a > 1) a = 1;
            int i = (y * W + x) * 4;
            P[i] += (c.R - P[i]) * a; P[i + 1] += (c.G - P[i + 1]) * a; P[i + 2] += (c.B - P[i + 2]) * a;
            P[i + 3] += (1 - P[i + 3]) * a;
        }
        public void Rect(float x, float y, float w, float h, Col c)
        {
            for (int j = (int)y; j < (int)(y + h); j++) for (int i = (int)x; i < (int)(x + w); i++) Set(i, j, c);
        }
        public void Grad(float x, float y, float w, float h, Col a, Col b)
        {
            for (int j = (int)y; j < (int)(y + h); j++)
            {
                float t = (j - y) / h;
                var c = new Col(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t, a.A + (b.A - a.A) * t);
                for (int i = (int)x; i < (int)(x + w); i++) Set(i, j, c);
            }
        }
        public void Ellipse(float cx, float cy, float rx, float ry, Col c)
        {
            float m = Math.Min(rx, ry);
            for (int j = (int)(cy - ry) - 1; j <= cy + ry + 1; j++)
                for (int i = (int)(cx - rx) - 1; i <= cx + rx + 1; i++)
                {
                    float dx = (i + .5f - cx) / rx, dy = (j + .5f - cy) / ry;
                    float d = (1 - (float)Math.Sqrt(dx * dx + dy * dy)) * m + .5f;
                    Set(i, j, c, Math.Max(0, Math.Min(1, d)));
                }
        }
        public void Poly(Col c, params float[] v)
        {
            float minY = 1e9f, maxY = -1e9f, minX = 1e9f, maxX = -1e9f; int n = v.Length / 2;
            for (int k = 0; k < n; k++) { minX = Math.Min(minX, v[k * 2]); maxX = Math.Max(maxX, v[k * 2]); minY = Math.Min(minY, v[k * 2 + 1]); maxY = Math.Max(maxY, v[k * 2 + 1]); }
            for (int j = Math.Max(0, (int)minY); j <= Math.Min(H - 1, maxY); j++)
                for (int i = Math.Max(0, (int)minX); i <= Math.Min(W - 1, maxX); i++)
                {
                    int hit = 0;
                    for (int s = 0; s < 4; s++) if (Inside(v, n, i + .25f + .5f * (s & 1), j + .25f + .5f * (s >> 1))) hit++;
                    if (hit > 0) Set(i, j, c, hit / 4f);
                }
        }
        static bool Inside(float[] v, int n, float x, float y)
        {
            bool r = false;
            for (int a = 0, b = n - 1; a < n; b = a++)
            {
                float ay = v[a * 2 + 1], by = v[b * 2 + 1];
                if (ay > y != by > y && x < (v[b * 2] - v[a * 2]) * (y - ay) / (by - ay) + v[a * 2]) r = !r;
            }
            return r;
        }
        public void Line(float x1, float y1, float x2, float y2, float t, Col c)
        {
            float dx = x2 - x1, dy = y2 - y1, l2 = dx * dx + dy * dy, r = t / 2;
            for (int j = (int)(Math.Min(y1, y2) - r) - 1; j <= Math.Max(y1, y2) + r + 1; j++)
                for (int i = (int)(Math.Min(x1, x2) - r) - 1; i <= Math.Max(x1, x2) + r + 1; i++)
                {
                    float px = i + .5f - x1, py = j + .5f - y1;
                    float k = l2 > 0 ? Math.Max(0, Math.Min(1, (px * dx + py * dy) / l2)) : 0;
                    float ex = px - k * dx, ey = py - k * dy;
                    Set(i, j, c, Math.Max(0, Math.Min(1, r - (float)Math.Sqrt(ex * ex + ey * ey) + .5f)));
                }
        }
        /// <summary>М'яке світло: додає яскравість радіально.</summary>
        public void Glow(float cx, float cy, float rx, float ry, Col c, float power)
        {
            for (int j = Math.Max(0, (int)(cy - ry)); j < Math.Min(H, cy + ry); j++)
                for (int i = Math.Max(0, (int)(cx - rx)); i < Math.Min(W, cx + rx); i++)
                {
                    float dx = (i - cx) / rx, dy = (j - cy) / ry, d = 1 - (dx * dx + dy * dy);
                    if (d <= 0) continue;
                    d = d * d * power; int k = (j * W + i) * 4;
                    P[k] += (c.R * .25f + P[k] * c.R * 2) * d; P[k + 1] += (c.G * .25f + P[k + 1] * c.G * 2) * d; P[k + 2] += (c.B * .25f + P[k + 2] * c.B * 2) * d;
                }
        }
        public void Multiply(Col c)
        {
            for (int k = 0; k < P.Length; k += 4) { P[k] *= c.R; P[k + 1] *= c.G; P[k + 2] *= c.B; }
        }
        public void Grain(int seed, float amount)
        {
            var r = new Random(seed);
            for (int k = 0; k < P.Length; k += 4) { float n = ((float)r.NextDouble() - .5f) * amount; P[k] += n; P[k + 1] += n; P[k + 2] += n; }
        }
        public void Vignette(float s)
        {
            for (int j = 0; j < H; j++) for (int i = 0; i < W; i++)
                {
                    float dx = i / (float)W * 2 - 1, dy = j / (float)H * 2 - 1, k = Math.Max(0, 1 - s * (dx * dx + dy * dy) / 2); int q = (j * W + i) * 4;
                    P[q] *= k; P[q + 1] *= k; P[q + 2] *= k;
                }
        }
        /// <summary>Накласти інше полотно з масштабуванням і затемненням.</summary>
        public void Blit(Canvas s, float x, float y, float w, float h, float bright = 1f)
        {
            for (int j = Math.Max(0, (int)y); j < Math.Min(H, y + h); j++)
                for (int i = Math.Max(0, (int)x); i < Math.Min(W, x + w); i++)
                {
                    int u = (int)((i - x) / w * s.W), v = (int)((j - y) / h * s.H);
                    if (u < 0 || v < 0 || u >= s.W || v >= s.H) continue;
                    int k = (v * s.W + u) * 4;
                    if (s.P[k + 3] > 0.02f) Set(i, j, new Col(s.P[k] * bright, s.P[k + 1] * bright, s.P[k + 2] * bright, s.P[k + 3]));
                }
        }
    }
}
