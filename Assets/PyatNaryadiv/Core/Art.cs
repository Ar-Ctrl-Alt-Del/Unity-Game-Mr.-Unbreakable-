using System;
using System.Collections.Generic;

namespace PyatNaryadiv
{
    /// <summary>Малюнки: персонажі, кабінет, кімнати. Усе вигадане, без зовнішніх файлів.</summary>
    public static class Art
    {
        public const int W = 640, H = 360;
        static readonly Dictionary<int, Canvas> figures = new Dictionary<int, Canvas>();
        static Col C(int hex, float a = 1f) { return Col.Hex(hex, a); }

        /// <summary>Персонаж на повний зріст. med — ніч 1..5: щоночі в полковника більше медалей і ширший живіт.</summary>
        public static Canvas Figure(Who w, int med = 1)
        {
            int key = (int)w * 10 + (w == Who.Colonel ? med : 0);
            lock (figures)
            {
                Canvas c;
                if (figures.TryGetValue(key, out c)) return c;
                c = w == Who.Colonel ? DrawColonel(med) : w == Who.Quartermaster ? DrawQuarter() : DrawDrum();
                figures[key] = c; return c;
            }
        }

        // ---------- персонажі ----------
        /// <summary>Полковник Незламський: Рембо у власних мріях. Товстий, лисий, з іграшковим автоматом. 240x340.</summary>
        static Canvas DrawColonel(int med)
        {
            var c = new Canvas(240, 340); Col u = C(0x4d5a32), d = C(0x333d20), gold = C(0xe2b33c), skin = C(0xd8a07a), boot = C(0x15130f);
            float bx = 86 + med * 2.5f, by = 84 + med;                                              // живіт росте щоночі
            c.Rect(70, 262, 40, 50, d); c.Rect(130, 262, 40, 50, d);                               // короткі ноги
            c.Rect(60, 298, 54, 28, boot); c.Rect(126, 298, 54, 28, boot);
            c.Ellipse(80, 328, 30, 9, boot); c.Ellipse(160, 328, 30, 9, boot);
            c.Line(46, 150, 24, 210, 32, d); c.Line(194, 150, 212, 196, 32, d);                    // пухкі руки
            c.Ellipse(24, 222, 15, 15, skin);
            c.Poly(u, 36, 128, 88, 110, 152, 110, 204, 128, 208, 176, 32, 176);                    // плечі
            c.Ellipse(120, 196, bx + 4, by + 4, d); c.Ellipse(120, 194, bx, by, u);                // живіт
            c.Ellipse(98, 170, bx * .45f, by * .4f, C(0x5f6d42, .55f));
            // медалі: чим далі ніч, тим густіше, аж до пупа
            int[] rib = { 0xb03a2e, 0x2e6bb0, 0xd9c14a, 0x3f8f54, 0xffffff };
            int rows = 1 + med * 2;
            for (int row = 0; row < rows; row++)
                for (float x = 40; x < 200; x += 15)
                {
                    float y = 130 + row * 15, dx = (x + 4 - 120) / (bx - 8), dy = (y + 8 - 194) / (by - 8);
                    if (y < 176 ? x < 50 || x > 182 : dx * dx + dy * dy > 1) continue;
                    if (Math.Abs(x + 4 - 120) < 9) continue;                                        // гудзики не чіпаємо
                    int k = (int)(x / 15) + row * 3;
                    c.Rect(x, y, 9, 5, C(rib[k % 5])); c.Rect(x, y, 9, 1.5f, C(rib[(k + 2) % 5]));
                    c.Ellipse(x + 4.5f, y + 9.5f, 4.5f, 4.5f, k % 4 == 0 ? C(0xc0c4c8) : gold); c.Ellipse(x + 3.5f, y + 8.5f, 1.4f, 1.4f, C(0xfff0b0));
                }
            for (int i = 0; i < 5; i++)                                                            // гудзики ледве тримаються
            {
                float y = 128 + i * 30, x = 120;
                c.Line(x - 16, y - 7, x - 4, y, 1.6f, d); c.Line(x + 4, y, x + 16, y - 7, 1.6f, d);
                c.Ellipse(x, y, 5, 5, gold); c.Ellipse(x - 1, y - 1, 1.6f, 1.6f, C(0xfff0b0));
            }
            c.Poly(C(0x2a1c10), 40, 262, 200, 262, 194, 276, 46, 276); c.Rect(108, 258, 24, 20, gold); c.Rect(114, 263, 12, 10, C(0x2a1c10));
            // кулеметна стрічка навскіс, як у Рембо
            c.Line(56, 120, 192, 262, 15, C(0x4a3520));
            for (int k = 0; k < 13; k++) { float t = k / 12f, x = 56 + 136 * t, y = 120 + 142 * t; c.Line(x - 6, y + 6, x + 6, y - 6, 5, gold); c.Ellipse(x + 6, y - 6, 2.6f, 2.6f, C(0xb98a22)); }
            c.Rect(14, 122, 50, 11, gold); c.Rect(176, 122, 50, 11, gold);                         // погони
            for (int i = 0; i < 3; i++) { c.Ellipse(25 + i * 13, 127, 3, 3, C(0x8e2b1f)); c.Ellipse(188 + i * 13, 127, 3, 3, C(0x8e2b1f)); }
            // іграшковий автомат у правій руці
            c.Rect(176, 186, 62, 16, C(0xff8a1c)); c.Rect(226, 190, 14, 8, C(0x4ad04a)); c.Rect(188, 200, 12, 20, C(0xd86a10));
            c.Rect(204, 200, 10, 16, C(0xff8a1c)); c.Ellipse(196, 192, 3, 3, C(0xffd24a));
            c.Ellipse(212, 206, 16, 15, skin);
            c.Blit(DrawColonelFace(), 38, -20, 164, 164);
            return c;
        }

        /// <summary>Обличчя 320x320: кругле, з подвійним підборіддям, лисина сяє. У скримері кашкет злітає.</summary>
        public static Canvas DrawColonelFace(bool scream = false)
        {
            var c = new Canvas(320, 320); Col s = C(0xdca47c), sd = C(0xa86e4c), hair = C(0x8a7a6a), red = C(0xc0281e);
            float j = scream ? 26 : 0;
            c.Ellipse(160, 290 + j * .5f, 104, 34, sd); c.Ellipse(160, 286 + j * .5f, 98, 30, s);      // друге підборіддя
            c.Ellipse(160, 172, 134, 136 + j * .2f, sd); c.Ellipse(160, 168, 128, 131 + j * .2f, s); // голова-куля
            c.Ellipse(30, 180, 16, 25, sd); c.Ellipse(290, 180, 16, 25, sd); c.Ellipse(32, 180, 9, 16, C(0xc98a63));
            c.Line(70, 268, 250, 268, 3, sd);
            // лисина: блищить
            c.Ellipse(78, 112, 14, 26, C(0xffffff, .38f)); c.Ellipse(250, 118, 9, 18, C(0xffffff, .25f));
            if (scream) { c.Ellipse(124, 62, 46, 18, C(0xffffff, .5f)); c.Ellipse(118, 58, 20, 7, C(0xffffff, .7f)); }
            c.Poly(hair, 34, 168, 52, 140, 60, 180, 40, 196); c.Poly(hair, 286, 168, 268, 140, 260, 180, 280, 196);   // залишки волосся над вухами
            // пов'язка Рембо
            c.Rect(36, 128, 248, 16, red); c.Rect(36, 128, 248, 3, C(0xe05040));
            c.Poly(red, 280, 132, 318, 150, 312, 164, 278, 142); c.Poly(C(0x9e1f16), 282, 140, 316, 176, 304, 184, 278, 146);
            c.Ellipse(80, 216, 30, 22, C(0xe08870, .7f)); c.Ellipse(240, 216, 30, 22, C(0xe08870, .7f));    // щоки-помідори
            foreach (int x in new[] { 112, 208 })
            {
                float h = scream ? 22 : 9;
                c.Ellipse(x, 178, scream ? 24 : 17, h + 3, C(0x2a1510)); c.Ellipse(x, 178, scream ? 21 : 14, h, C(0xf3ead2));
                c.Ellipse(x, 179, scream ? 7 : 5.5f, scream ? 7 : 5.5f, C(0x1a0a06)); c.Ellipse(x - 2, 176, 1.8f, 1.8f, C(0xffffff));
                if (scream) for (int k = 0; k < 6; k++) { double a = k * 1.05 + .4; c.Line(x + 10 * (float)Math.Cos(a), 178 + 10 * (float)Math.Sin(a), x + 19 * (float)Math.Cos(a + .15), 178 + 18 * (float)Math.Sin(a + .15), 1.4f, C(0xc23a2c)); }
                c.Ellipse(x, 192, 16, 5, C(0xc88a66, .8f));                                          // мішки під очима
            }
            c.Poly(C(0x5a4a3a), 78, 152, 146, 160, 146, 170, 80, 162); c.Poly(C(0x5a4a3a), 242, 152, 174, 160, 174, 170, 240, 162);
            c.Ellipse(160, 212, 24, 19, sd); c.Ellipse(160, 210, 21, 16, C(0xe8a080)); c.Ellipse(153, 205, 6, 4, C(0xfad0b8));
            if (scream)
            {
                c.Ellipse(160, 262, 56, 40 + j * .3f, C(0x200505)); c.Ellipse(160, 284, 32, 14, C(0xa8343a));
                for (int i = 0; i < 7; i++) c.Rect(116 + i * 12.6f, 226 + Math.Abs(i - 3) * 3, 11, 15, i == 2 ? C(0xe2b33c) : C(0xf2ead0));
            }
            else { c.Ellipse(160, 256, 26, 6, C(0x5a2a20)); c.Ellipse(160, 254, 22, 3, s); }
            // вуса-щітка
            c.Poly(C(0x4a3626), 160, 224, 118, 228, 96, 244, 112, 248, 140, 240, 160, 236, 180, 240, 208, 248, 224, 244, 202, 228);
            var r = new Random(4); for (int i = 0; i < 70; i++) c.Ellipse(70 + r.Next(180), 236 + r.Next(50), .9f, .9f, C(0x7a5a46, .6f)); // щетина
            c.Poly(C(0xbfe4ff, .85f), 262, 96, 270, 116, 262, 122, 254, 116); c.Ellipse(262, 116, 8, 8, C(0xbfe4ff, .85f));    // піт
            // кашкет (у скримері злітає з лисини)
            float cy = scream ? -66 : 0, cx = scream ? 18 : 0;
            c.Poly(C(0x2f381d), 6 + cx, 50 + cy, 60 + cx, 12 + cy, 160 + cx, -4 + cy, 260 + cx, 12 + cy, 314 + cx, 50 + cy, 250 + cx, 90 + cy, 70 + cx, 90 + cy);
            c.Poly(C(0x56643a), 14 + cx, 46 + cy, 64 + cx, 12 + cy, 160 + cx, 0 + cy, 256 + cx, 12 + cy, 306 + cx, 46 + cy, 246 + cx, 80 + cy, 74 + cx, 80 + cy);
            c.Rect(72 + cx, 76 + cy, 176, 26, C(0x7d2018)); c.Line(74 + cx, 100 + cy, 246 + cx, 100 + cy, 4, C(0xe2b33c));
            c.Ellipse(160 + cx, 70 + cy, 22, 22, C(0xb98a22)); c.Ellipse(160 + cx, 70 + cy, 17, 17, C(0xe8c154)); c.Rect(149 + cx, 67 + cy, 22, 6, C(0x7a5410)); c.Rect(157 + cx, 58 + cy, 6, 24, C(0x7a5410));
            c.Poly(C(0x0d0d0d), 70 + cx, 102 + cy, 250 + cx, 102 + cy, 240 + cx, 126 + cy, 160 + cx, 134 + cy, 80 + cx, 126 + cy);
            c.Line(96 + cx, 112 + cy, 190 + cx, 117 + cy, 3, C(0x55575a));
            return c;
        }

        static Canvas DrawQuarter()
        {
            var c = new Canvas(200, 340); Col u = C(0x6a6238), d = C(0x484222);
            c.Rect(64, 262, 30, 52, d); c.Rect(106, 262, 30, 52, d); c.Ellipse(74, 322, 25, 11, C(0x2b2018)); c.Ellipse(126, 322, 25, 11, C(0x2b2018));
            c.Line(36, 160, 12, 220, 24, d); c.Line(164, 160, 188, 220, 24, d);
            c.Ellipse(100, 206, 78, 78, d); c.Ellipse(100, 204, 74, 74, u);
            c.Rect(30, 222, 140, 11, C(0x2a1c10)); c.Rect(90, 219, 20, 17, C(0xbfa64a));
            c.Line(100, 136, 100, 220, 2, d); for (int i = 0; i < 3; i++) c.Ellipse(100, 152 + i * 22, 4, 4, C(0xd8c067));
            c.Ellipse(12, 232, 14, 14, C(0xd9a07c)); c.Ellipse(188, 232, 14, 14, C(0xd9a07c));
            for (int s = 0; s < 2; s++) { float x = s == 0 ? -2 : 172; c.Rect(x, 206, 30, 34, C(0xa9b0b3)); c.Rect(x, 213, 30, 18, C(0xb0452d)); c.Ellipse(x + 15, 206, 15, 4, C(0xd9dfe1)); } // бляшанки
            for (int i = 0; i < 6; i++) { double a = i * .5; c.Ellipse(150 + 10 * (float)Math.Cos(a * 2), 244 + i * 5, 3, 3, C(0xcfc8b0)); }  // ключі
            c.Blit(DrawQuarterFace(), 36, 10, 128, 128);
            return c;
        }
        public static Canvas DrawQuarterFace(bool scream = false)
        {
            var c = new Canvas(320, 320); Col s = C(0xe0a583), sd = C(0xae7152);
            c.Ellipse(160, 194, 122, scream ? 122 : 104, sd); c.Ellipse(160, 190, 116, scream ? 118 : 99, s);
            c.Ellipse(82, 216, 26, 20, C(0xcf7a62)); c.Ellipse(238, 216, 26, 20, C(0xcf7a62));
            foreach (int x in new[] { 116, 204 })
            {
                c.Ellipse(x, 160, scream ? 30 : 20, scream ? 30 : 17, C(0x3a2018)); c.Ellipse(x, 160, scream ? 27 : 17, scream ? 27 : 14, C(0xf6f0dc));
                c.Ellipse(x + (scream ? 0 : 4), 162, 7, 7, C(0x0a0806)); c.Line(x - 20, 128, x + 20, scream ? 118 : 132, 7, C(0x5d4128));
            }
            c.Ellipse(160, 196, 24, 20, C(0xc9684f)); c.Ellipse(153, 190, 7, 5, C(0xeeb39a));
            if (scream)
            {
                c.Ellipse(160, 256, 72, 44, C(0x1c0606)); c.Ellipse(160, 280, 40, 18, C(0xb0434a));
                for (int i = 0; i < 6; i++) c.Rect(108 + i * 18, 219 + Math.Abs(i * 2 - 5) * 1.5f, i == 2 ? 0 : 15, 16, C(0xf0e6c4));
            }
            else { c.Ellipse(160, 244, 40, 10, C(0x5a2a20)); c.Rect(146, 237, 13, 8, C(0xf0e6c4)); }
            c.Poly(C(0x484222), 52, 108, 78, 40, 236, 28, 270, 104, 160, 86); c.Poly(C(0x6a6238), 60, 100, 84, 44, 232, 33, 262, 97, 160, 78); // пілотка набакир
            c.Ellipse(168, 62, 11, 11, C(0xe2b33c));
            return c;
        }

        static Canvas DrawDrum()
        {
            var c = new Canvas(200, 340);
            c.Line(70, 250, 56, 318, 16, C(0x22201c)); c.Line(130, 250, 144, 318, 16, C(0x22201c));
            c.Ellipse(48, 324, 24, 11, C(0x0e0d0b)); c.Ellipse(152, 324, 24, 11, C(0x0e0d0b));
            c.Line(24, 180, 8, 120, 9, C(0xb98a5a)); c.Line(176, 180, 192, 120, 9, C(0xb98a5a)); c.Ellipse(8, 112, 14, 14, C(0xe9e2cf)); c.Ellipse(192, 112, 14, 14, C(0xe9e2cf)); // калатала
            c.Blit(DrawDrumFace(), 12, 88, 176, 176);
            return c;
        }
        public static Canvas DrawDrumFace(bool scream = false)
        {
            var c = new Canvas(320, 320);
            c.Ellipse(160, 160, 156, 156, C(0x5b120e)); c.Ellipse(160, 160, 148, 148, C(0xa92a20));
            for (int i = 0; i < 16; i++) { double a = i * Math.PI / 8; c.Line(160 + 128 * (float)Math.Cos(a), 160 + 128 * (float)Math.Sin(a), 160 + 150 * (float)Math.Cos(a + .12), 160 + 150 * (float)Math.Sin(a + .12), 4, C(0xe2b33c)); }
            c.Ellipse(160, 160, 128, 128, C(0x3a2c1c)); c.Ellipse(160, 160, 123, 123, C(0xe6dcc0)); c.Ellipse(140, 130, 70, 60, C(0xf4ecd4, .5f));
            c.Line(64, 218, 92, 196, 2, C(0x8c7d5c)); c.Line(92, 196, 86, 180, 2, C(0x8c7d5c)); c.Line(250, 120, 230, 100, 2, C(0x8c7d5c));
            foreach (int x in new[] { 112, 208 })
            {
                c.Ellipse(x, 128, 27, scream ? 32 : 24, C(0x130b08)); c.Ellipse(x, 130, scream ? 8 : 6, scream ? 8 : 6, C(0xff5a2a));
                c.Line(x - 30, x < 160 ? 88 : 106, x + 30, x < 160 ? 106 : 88, 9, C(0x2a1a10));
            }
            float h = scream ? 54 : 24, y = scream ? 218 : 206;
            c.Ellipse(160, y, 86, h, C(0x180706));
            for (int i = 0; i < 9; i++)
            {
                float x = 88 + i * 18, k = (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow((x - 160) / 86.0, 2))) * h;
                c.Poly(C(0xf7efd5), x - 8, y - k, x + 8, y - k, x, y - k + h * .55f); c.Poly(C(0xe6dab8), x - 8, y + k, x + 8, y + k, x, y + k - h * .5f);
            }
            return c;
        }

        /// <summary>Сержант Відбій: довге сонне обличчя, нічний ковпак поверх пілотки, свисток.</summary>
        public static Canvas DrawSergeantFace(bool scream = false)
        {
            var c = new Canvas(320, 320); Col s = C(0xcfa98a), sd = C(0x9a7258);
            float j = scream ? 40 : 0;
            c.Poly(sd, 92, 110, 228, 110, 236, 230, 206, 300 + j * .5f, 114, 300 + j * .5f, 84, 230);
            c.Poly(s, 98, 108, 222, 108, 228, 228, 200, 292 + j * .5f, 120, 292 + j * .5f, 92, 228);
            c.Ellipse(86, 186, 11, 22, sd); c.Ellipse(234, 186, 11, 22, sd);
            foreach (int x in new[] { 130, 190 })
            {
                c.Ellipse(x, 168, 20, 15, C(0x7a5a6a, .55f));                                   // синці від недосипу
                float h = scream ? 18 : 4;
                c.Ellipse(x, 162, 16, h + 2, C(0x2a1510)); c.Ellipse(x, 162, 14, h, C(0xf0e8d0));
                if (scream) { c.Ellipse(x, 163, 6, 6, C(0x0a0606)); c.Ellipse(x - 2, 160, 1.6f, 1.6f, C(0xffffff)); }
                c.Line(x - 18, scream ? 132 : 148, x + 18, scream ? 136 : 146, 5, C(0x4a3a2a));
            }
            c.Poly(sd, 152, 168, 168, 168, 176, 222, 144, 222); c.Poly(C(0xdcb898), 155, 170, 165, 170, 170, 218, 150, 218);
            if (scream)
            {
                c.Ellipse(160, 264, 38, 50, C(0x1c0606)); c.Ellipse(160, 290, 22, 14, C(0xa8343a));
                c.Rect(140, 222, 40, 12, C(0xf0e6c4));
                // свисток вилітає з рота
                c.Rect(222, 230, 70, 26, C(0xc8ccd0)); c.Ellipse(290, 243, 22, 22, C(0xb0b4b8)); c.Rect(222, 238, 70, 4, C(0xffffff, .6f));
                for (int k = 0; k < 4; k++) c.Line(300 + k * 2, 214 - k * 12, 318, 200 - k * 16, 3, C(0xfff0a0));
            }
            else
            {
                c.Line(140, 250, 180, 250, 5, C(0x5a2a20));
                c.Rect(170, 240, 56, 18, C(0xc8ccd0)); c.Ellipse(226, 249, 15, 15, C(0xb0b4b8)); c.Rect(170, 244, 56, 3, C(0xffffff, .6f));
                c.Line(226, 262, 240, 310, 2, C(0xd0c070));                                      // ланцюжок
            }
            var r = new Random(9); for (int i = 0; i < 50; i++) c.Ellipse(110 + r.Next(100), 236 + r.Next(50), .9f, .9f, C(0x6a5040, .6f));
            // пілотка й смугастий нічний ковпак поверх неї
            c.Poly(C(0x484222), 84, 112, 100, 70, 220, 70, 236, 112);
            for (int i = 0; i < 6; i++)
            {
                float y0 = 74 - i * 16, y1 = y0 - 16, x0 = 100 + i * 9, x1 = 220 - i * 6, sx = i * 8;
                c.Poly(C(i % 2 == 0 ? 0xe8e0d0 : 0x3a5a8a), x0 + sx * .3f, y0, x1 + sx, y0, x1 - 6 + sx * 1.3f, y1, x0 + 9 + sx * .5f, y1);
            }
            c.Poly(C(0xe8e0d0), 170, -20, 230, -18, 290, 40, 280, 52, 210, 8);
            c.Ellipse(286, 52, 16, 16, C(0xffffff));                                              // помпон
            return c;
        }

        // ---------- скримери ----------
        public static Canvas Scare(Who w)
        {
            var c = new Canvas(W, H); c.Rect(0, 0, W, H, C(0x120303));
            for (int i = 0; i < 26; i++) { double a = i * Math.PI / 13; c.Poly(C(0x4a0a08), 320, 180, 320 + 480 * (float)Math.Cos(a), 180 + 480 * (float)Math.Sin(a), 320 + 480 * (float)Math.Cos(a + .1), 180 + 480 * (float)Math.Sin(a + .1)); }
            var f = w == Who.Colonel ? DrawColonelFace(true) : w == Who.Quartermaster ? DrawQuarterFace(true) : w == Who.Sergeant ? DrawSergeantFace(true) : DrawDrumFace(true);
            c.Blit(f, 135, -6, 370, 370); c.Glow(320, 260, 300, 240, C(0xff7040), .35f); c.Vignette(.75f); c.Grain(5, .07f);
            return c;
        }

        // ---------- кабінет чергового ----------
        public static Canvas Office(bool lightL, bool lightR, bool doorL, bool doorR, Who atL, Who atR, bool dark, int med)
        {
            var c = new Canvas(W, H);
            c.Grad(0, 0, W, 200, C(0x6f7562), C(0x7c826a)); c.Grad(0, 170, W, 95, C(0x3f5a46), C(0x2c4233)); c.Rect(0, 168, W, 3, C(0x22322a));  // стіна, панель
            c.Grad(0, 262, W, 98, C(0x57442f), C(0x33271b));
            for (int i = -8; i <= 8; i++) c.Line(320 + i * 34, 262, 320 + i * 92, 360, 1.5f, C(0x2a1f15));
            DoorWay(c, 34, lightL, doorL, atL, med); DoorWay(c, W - 34 - 118, lightR, doorR, atR, med);
            // дошка оголошень
            c.Rect(214, 48, 212, 92, C(0x4c3420)); c.Rect(219, 53, 202, 82, C(0x8a6a44));
            c.Rect(226, 60, 78, 66, C(0xe6dcc0)); c.Blit(DrawColonelFace(), 240, 60, 50, 50); c.Rect(232, 113, 66, 3, C(0x8e2b1f)); c.Rect(238, 119, 54, 2, C(0x555555)); // портрет
            c.Rect(314, 60, 98, 66, C(0xb03a2e)); c.Rect(318, 64, 90, 58, C(0xe9dcb8));                                                                                         // плакат
            c.Ellipse(265, 60, 2.5f, 2.5f, C(0xcc2222)); c.Ellipse(363, 62, 2.5f, 2.5f, C(0xcc2222));
            // гучномовець
            c.Rect(306, 14, 28, 22, C(0x2b2d2a)); c.Ellipse(320, 25, 9, 9, C(0x55584f)); c.Ellipse(320, 25, 4, 4, C(0x151613));
            // стіл
            c.Poly(C(0x6a4a2c), 150, 252, 490, 252, 560, 318, 80, 318); c.Rect(80, 318, 480, 42, C(0x3f2b19)); c.Line(80, 318, 560, 318, 3, C(0x8a643e));
            // монітор
            c.Rect(262, 180, 116, 84, C(0x2c2f2b)); c.Rect(270, 187, 100, 66, C(0x10261a)); for (int i = 0; i < 16; i++) c.Rect(270, 187 + i * 4, 100, 1, C(0x1f4a31)); c.Ellipse(368, 258, 2, 2, C(0x5cff7a)); c.Rect(292, 264, 56, 7, C(0x232521));
            // телефон, чай, стос статутів, вентилятор
            c.Rect(176, 272, 52, 22, C(0x8e1f19)); c.Ellipse(202, 281, 10, 8, C(0xd8ccb0)); c.Ellipse(202, 281, 4, 3, C(0x8e1f19)); c.Line(170, 268, 234, 268, 10, C(0x6e1511));
            c.Rect(420, 258, 22, 30, C(0xc8d0c4)); c.Ellipse(431, 258, 11, 4, C(0x7a3b16)); c.Line(444, 266, 444, 280, 4, C(0xc8d0c4));
            for (int i = 0; i < 4; i++) c.Rect(460 + (i % 2) * 4, 284 - i * 9, 56, 8, C(new[] { 0x7d2018, 0x2f4a6b, 0x7d2018, 0x4d5a32 }[i]));
            // лампа
            c.Glow(320, 190, 330, 220, C(0xffd98a), .55f); c.Vignette(.95f);
            if (lightL) c.Glow(93, 175, 130, 170, C(0xfff0c0), .5f);
            if (lightR) c.Glow(W - 93, 175, 130, 170, C(0xfff0c0), .5f);
            c.Multiply(new Col(.86f, .84f, .8f)); c.Grain(1, .05f);
            if (dark)
            {
                c.Multiply(new Col(.05f, .06f, .09f));
                foreach (int x in new[] { 84, 104 }) { c.Glow(x, 128, 18, 18, C(0xff3020), 1.5f); c.Ellipse(x, 128, 4, 4, C(0xff6a50)); }  // очі в темряві
            }
            return c;
        }

        static void DoorWay(Canvas c, float x, bool light, bool closed, Who who, int med)
        {
            c.Rect(x - 8, 62, 134, 222, C(0x2b2a24)); c.Rect(x, 70, 118, 214, C(0x050605));
            if (closed)
            {
                c.Grad(x, 70, 118, 214, C(0x6e7672), C(0x474d4a));
                for (int i = 0; i < 5; i++) { c.Rect(x, 108 + i * 40, 118, 3, C(0x343937)); for (int k = 0; k < 5; k++) c.Ellipse(x + 11 + k * 24, 102 + i * 40, 2, 2, C(0x9aa29e)); }
                for (int i = 0; i < 8; i++) c.Poly(i % 2 == 0 ? C(0xd8a92c) : C(0x1a1a18), x + i * 14.75f, 258, x + (i + 1) * 14.75f, 258, x + (i + 1) * 14.75f, 276, x + i * 14.75f, 276);
                return;
            }
            if (!light) return;
            c.Grad(x, 70, 118, 160, C(0x5a6350), C(0x3b4a3c)); c.Grad(x, 230, 118, 54, C(0x4e4130), C(0x2c241a)); c.Rect(x, 170, 118, 2, C(0x26332a));
            if (who == Who.None) return;
            var f = Figure(who, med); float fw = 214f * f.W / f.H;                 // товстий полковник ледве влазить у проріз
            var t = new Canvas(118, 214); t.Blit(f, (118 - fw) / 2, 4, fw, 214, 1f); c.Blit(t, x, 70, 118, 214);
        }

        // ---------- камери ----------
        public static Canvas Room(int room, bool colonelHere, bool quarterHere, int drumStage, int med)
        {
            var c = new Canvas(W, H); bool hall = room == NightSim.HallLeft || room == NightSim.HallRight;
            if (room == NightSim.Parade)
            {
                c.Grad(0, 0, W, 190, C(0x0c1424), C(0x2a3850)); var r = new Random(3); for (int i = 0; i < 60; i++) c.Ellipse(r.Next(W), r.Next(120), 1, 1, C(0xd8e0ff, .7f));
                c.Ellipse(520, 54, 22, 22, C(0xe8e2c4)); c.Ellipse(511, 49, 19, 19, C(0x141d30));
                c.Rect(40, 92, 560, 104, C(0x242a2e)); for (int i = 0; i < 12; i++) for (int k = 0; k < 2; k++) c.Rect(60 + i * 45, 106 + k * 40, 24, 26, i == 7 && k == 1 ? C(0xe9c768) : C(0x11161b));
                c.Grad(0, 194, W, 166, C(0x3c403f), C(0x55595a)); for (int i = -6; i <= 6; i++) c.Line(320 + i * 40, 196, 320 + i * 130, 360, 2, C(0x9aa09a, .5f)); c.Line(0, 250, W, 250, 2, C(0x9aa09a, .4f));
                c.Line(120, 70, 120, 270, 5, C(0x8c9090)); c.Rect(96, 262, 48, 14, C(0x6c7070));
            }
            else if (hall)
            {
                c.Rect(0, 0, W, H, C(0x1a1f1a)); bool m = room == NightSim.HallRight; float vx = m ? 280 : 360;
                c.Poly(C(0x70765f), 0, 0, vx - 70, 100, vx - 70, 236, 0, 360); c.Poly(C(0x70765f), W, 0, vx + 70, 100, vx + 70, 236, W, 360);
                c.Poly(C(0x3b5341), 0, 190, vx - 70, 172, vx - 70, 236, 0, 360); c.Poly(C(0x3b5341), W, 190, vx + 70, 172, vx + 70, 236, W, 360);
                c.Poly(C(0x8c9080), 0, 0, W, 0, vx + 70, 100, vx - 70, 100); c.Rect(vx - 70, 100, 140, 136, C(0x262c27)); c.Rect(vx - 28, 136, 56, 100, C(0x0a0c0a));
                c.Poly(C(0x5c4a36), 0, 360, vx - 70, 236, vx + 70, 236, W, 360); c.Poly(C(0x7d2018), vx - 130, 360, vx - 24, 236, vx + 24, 236, vx + 130, 360);
                c.Poly(C(0xf4f0cf), vx - 90, 30, vx + 90, 30, vx + 30, 80, vx - 30, 80);
                for (int i = 0; i < 3; i++) { float x = 40 + i * 78; float h = 130 - i * 28; float y = 60 + i * 22; c.Poly(C(0x4a3420), x, y, x + 40, y + 8, x + 40, y + h, x, y + h + 12); c.Poly(C(0x4a3420), W - x, y, W - x - 40, y + 8, W - x - 40, y + h, W - x, y + h + 12); }
            }
            else
            {
                c.Grad(0, 0, W, 232, C(0x6d725e), C(0x7f846e)); c.Rect(0, 150, W, 84, C(0x40594a)); c.Grad(0, 232, W, 128, C(0x54422f), C(0x7a6044));
                for (int i = -7; i <= 7; i++) c.Line(320 + i * 46, 234, 320 + i * 110, 360, 1.5f, C(0x3a2c1e));
                if (room == NightSim.Classroom)
                {
                    c.Rect(150, 54, 340, 110, C(0x7a5a36)); c.Rect(157, 61, 326, 96, C(0x1d3a2c));
                    c.Line(180, 130, 250, 90, 2, C(0xd8e0d8)); c.Line(250, 90, 320, 130, 2, C(0xd8e0d8)); c.Ellipse(360, 108, 24, 24, C(0xd8e0d8)); c.Ellipse(360, 108, 22, 22, C(0x1d3a2c)); c.Line(400, 130, 460, 80, 2, C(0xd8e0d8));
                    for (int r = 0; r < 2; r++) for (int i = 0; i < 4; i++) { float x = 40 + i * 150 - r * 14, y = 250 + r * 52; c.Rect(x, y, 112 + r * 14, 10, C(0x9a7146)); c.Rect(x + 6, y + 10, 7, 36, C(0x3a3a38)); c.Rect(x + 98 + r * 12, y + 10, 7, 36, C(0x3a3a38)); }
                }
                else if (room == NightSim.Storage)
                {
                    for (int s = 0; s < 2; s++) { float x = s == 0 ? 20 : 400; for (int k = 0; k < 4; k++) { float y = 80 + k * 50; for (int i = 0; i < 6; i++) { if ((i * 7 + k * 3 + s) % 5 == 0) continue; if (k % 2 == 0) { c.Rect(x + 8 + i * 35, y - 26, 24, 26, C(0xa4abae)); c.Rect(x + 8 + i * 35, y - 20, 24, 13, C(0xb0452d)); } else c.Rect(x + 6 + i * 35, y - 20, 30, 20, C(i % 2 == 0 ? 0x7a6a44 : 0x596238)); } c.Rect(x, y, 220, 6, C(0x4b3622)); } c.Rect(x - 3, 40, 6, 260, C(0x3c2a1a)); c.Rect(x + 217, 40, 6, 260, C(0x3c2a1a)); }
                    for (int i = 0; i < 3; i++) c.Rect(276 + i * 14, 268 - i * 24, 82 - i * 22, 24, C(i == 1 ? 0x6b5a38 : 0x5a4a2c));
                }
                else if (room == NightSim.Museum)
                {
                    for (int i = 0; i < 5; i++) { float x = 48 + i * 112; c.Rect(x, 40, 92, 100, C(0xc09a3c)); c.Rect(x + 5, 45, 82, 90, C(0x30281c)); c.Blit(DrawColonelFace(), x + 8, 50, 76, 76); } // усі портрети — його
                    for (int i = 0; i < 2; i++) { float x = 60 + i * 340; c.Rect(x, 226, 180, 70, C(0x4b3622)); c.Rect(x + 6, 206, 168, 24, C(0x9fc0c4, .45f)); for (int k = 0; k < 6; k++) c.Ellipse(x + 24 + k * 26, 220, 7, 7, C(0xe2b33c)); }
                }
                else if (room == NightSim.Toilet)
                {
                    c.Rect(0, 0, W, 240, C(0xc9d2cc)); for (int y = 0; y < 240; y += 22) c.Rect(0, y, W, 2, C(0x9aa6a0)); for (int x = 0; x < W; x += 22) c.Rect(x, 0, 2, 240, C(0x9aa6a0));
                    c.Rect(0, 236, W, 124, C(0x6e7570)); for (int i = 0; i < 12; i++) c.Line(i * 60, 236, i * 60 - 40, 360, 2, C(0x575d59));
                    for (int i = 0; i < 3; i++) { float x = 40 + i * 130; c.Rect(x, 70, 112, 210, C(0x6a8070)); c.Rect(x + 6, 76, 100, 198, C(0x7d9484)); c.Ellipse(x + 92, 176, 4, 4, C(0xc0c4c0)); }
                    c.Rect(430, 70, 150, 92, C(0x8a9a9a)); c.Rect(436, 76, 138, 80, C(0x2a3a3e)); c.Line(450, 140, 560, 90, 2, C(0x6a8a8e));  // тріснуте дзеркало
                    c.Rect(450, 176, 110, 26, C(0xe8ece8)); c.Rect(498, 202, 14, 56, C(0xd0d4d0)); c.Rect(500, 168, 8, 10, C(0xa0a4a0));
                    c.Rect(560, 262, 40, 42, C(0x3a5a8a)); c.Line(592, 222, 576, 268, 3, C(0xc8ccd0)); for (int k = 0; k < 4; k++) c.Line(588 + k * 3, 214, 590 + k * 3, 226, 1.5f, C(0xc8ccd0)); // відро й виделка
                }
                else if (room == NightSim.Canteen)
                {
                    c.Rect(60, 60, 520, 96, C(0x5a4a36)); c.Rect(200, 72, 240, 70, C(0x1a1410)); c.Glow(320, 108, 140, 60, C(0xffd890), .5f);
                    for (int i = 0; i < 3; i++) { float x = 228 + i * 70; c.Rect(x, 112, 54, 34, C(0x9aa0a4)); c.Ellipse(x + 27, 112, 27, 6, C(0xb8bcc0)); c.Ellipse(x + 27, 112, 22, 4, C(0x8a6a3a)); } // каструлі з гречкою
                    c.Rect(60, 152, 520, 14, C(0x8c8f90));
                    for (int r = 0; r < 2; r++) { float y = 238 + r * 56, x = 40 - r * 20; c.Rect(x, y, 560 + r * 40, 14, C(0xa88050)); c.Rect(x + 10, y + 14, 8, 34, C(0x3a3a38)); c.Rect(x + 540 + r * 40, y + 14, 8, 34, C(0x3a3a38)); for (int k = 0; k < 6; k++) { c.Ellipse(x + 50 + k * 92, y - 2, 14, 4, C(0xd8d8d0)); c.Ellipse(x + 50 + k * 92, y - 3, 9, 2.4f, C(0x8a6a3a)); } }
                }
                else if (room == NightSim.Armory)
                {
                    c.Rect(40, 40, 560, 170, C(0x3c3a30));
                    for (int i = 0; i < 9; i++) { float x = 66 + i * 58; c.Line(x, 64, x, 188, 6, C(0x1c1c1a)); c.Poly(C(0x5a3a1e), x - 4, 160, x + 6, 160, x + 16, 196, x - 2, 196); c.Line(x + 3, 104, x + 14, 112, 5, C(0x1c1c1a)); c.Rect(x - 4, 116, 10, 26, C(0x2a2a26)); }
                    c.Rect(40, 200, 560, 10, C(0x2a2218)); for (int i = 0; i < 12; i++) c.Rect(40, 40 + i * 14, 560, 1, C(0x2a2820, .5f));
                    for (int i = 0; i < 3; i++) { float x = 140 + i * 130, y = 280 - (i == 1 ? 34 : 0); c.Rect(x, y, 110, 44, C(0x3f5530)); c.Rect(x, y + 16, 110, 8, C(0xd8b02c)); c.Rect(x + 4, y + 4, 102, 2, C(0x5a7444)); }
                    for (int i = 0; i < 6; i++) c.Rect(36 + i * 112, 30, 6, 190, C(0x6a6c66));                                                                                 // ґрати
                }
                else // клуб
                {
                    c.Rect(60, 30, 520, 180, C(0x1c0f0c)); for (int i = 0; i < 10; i++) { c.Rect(60 + i * 12, 30, 7, 190, C(0x8e1f19)); c.Rect(67 + i * 12, 30, 5, 190, C(0x5f120e)); c.Rect(461 + i * 12, 30, 7, 190, C(0x8e1f19)); c.Rect(468 + i * 12, 30, 5, 190, C(0x5f120e)); }
                    c.Rect(40, 204, 560, 36, C(0x5f4428)); c.Line(40, 205, 600, 205, 4, C(0x9a7146)); c.Glow(320, 120, 180, 160, C(0xffe0a0), .6f);
                    if (drumStage == 0) c.Blit(Figure(Who.Drum), 284, 84, 72, 122, .45f);
                    else if (drumStage == 1) c.Blit(Figure(Who.Drum), 262, 40, 108, 184, .75f);
                    else if (drumStage == 2) c.Blit(Figure(Who.Drum), 226, 24, 176, 300, .95f);
                }
            }
            if (colonelHere) { var f = Figure(Who.Colonel, med); float h = hall ? 290 : 250, w = h * f.W / f.H, fx = (quarterHere ? 270 : 320) - w / 2 + (room * 37 % 120 - 60); c.Blit(f, fx, H - h - 8, w, h, .85f); }
            if (quarterHere) { var f = Figure(Who.Quartermaster); float h = hall ? 270 : 230, w = h * f.W / f.H; c.Blit(f, colonelHere ? 400 : 330 - w / 2 + (room * 53 % 100 - 50), H - h - 6, w, h, .85f); }
            c.Multiply(new Col(.5f, .68f, .56f)); c.Vignette(1.05f); c.Grain(room + 10, .09f);
            for (int y = 0; y < H; y += 3) for (int x = 0; x < W; x++) { int k = (y * W + x) * 4; c.P[k] *= .82f; c.P[k + 1] *= .82f; c.P[k + 2] *= .82f; }
            return c;
        }

        /// <summary>Лінії між кімнатами на мапі камер (2x, прозоре тло).</summary>
        public static Canvas MapLines(float[] xs, float[] ys, float ox, float oy, float w, float h)
        {
            var c = new Canvas((int)(w * 2), (int)(h * 2)); Col ln = new Col(1, 1, 1, .6f);
            for (int a = 0; a < NightSim.RoomCount; a++)
                foreach (int b in NightSim.Links[a]) if (b > a) c.Line((xs[a] - ox) * 2, (ys[a] - oy) * 2, (xs[b] - ox) * 2, (ys[b] - oy) * 2, 5, ln);
            int o = NightSim.RoomCount;
            c.Line((xs[NightSim.HallLeft] - ox) * 2, (ys[NightSim.HallLeft] - oy) * 2, (xs[o] - ox) * 2, (ys[o] - oy) * 2, 5, ln);
            c.Line((xs[NightSim.HallRight] - ox) * 2, (ys[NightSim.HallRight] - oy) * 2, (xs[o] - ox) * 2, (ys[o] - oy) * 2, 5, ln);
            return c;
        }

        public static Canvas Static(int seed)
        {
            var c = new Canvas(320, 180); var r = new Random(seed);
            for (int y = 0; y < 180; y++) { float band = (float)Math.Sin(y * .08 + seed * 2) * .12f; for (int x = 0; x < 320; x++) { float v = (float)r.NextDouble() * .8f + band; c.Set(x, y, new Col(v, v, v)); } }
            return c;
        }

        public static Canvas Menu()
        {
            var c = new Canvas(W, H); c.Grad(0, 0, W, H, C(0x0a0c0a), C(0x191712));
            c.Glow(470, 190, 260, 260, C(0xb04020), .5f); c.Blit(DrawColonelFace(), 320, 20, 330, 330, .62f);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int k = (y * W + x) * 4; float s = Math.Min(1, Math.Max(0, (x - 330) / 190f)); c.P[k] *= .12f + .88f * s; c.P[k + 1] *= .1f + .8f * s; c.P[k + 2] *= .1f + .75f * s; }
            c.Vignette(.9f); c.Grain(8, .06f); return c;
        }
        public static Canvas Morning()
        {
            var c = new Canvas(W, H); c.Grad(0, 0, W, 230, C(0x3b4c78), C(0xf2a65a)); c.Glow(320, 220, 260, 170, C(0xffd27a), .8f); c.Ellipse(320, 220, 46, 46, C(0xffe9b0));
            c.Grad(0, 220, W, 140, C(0x3a3630), C(0x211e1a)); c.Rect(60, 150, 180, 74, C(0x2a2730)); c.Rect(400, 130, 200, 94, C(0x2a2730));
            for (int i = 0; i < 6; i++) c.Rect(416 + i * 30, 148, 16, 20, C(0xf2c878)); c.Vignette(.7f); c.Grain(2, .04f); return c;
        }
    }
}
