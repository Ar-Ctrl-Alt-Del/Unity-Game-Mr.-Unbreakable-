using System;

namespace PyatNaryadiv
{
    /// <summary>Малюнки: персонажі, кабінет, кімнати. Усе вигадане, без зовнішніх файлів.</summary>
    public static class Art
    {
        public const int W = 640, H = 360;
        static Canvas colonel, quarter, drum;
        static Col C(int hex, float a = 1f) { return Col.Hex(hex, a); }

        public static Canvas Figure(Who w)
        {
            if (w == Who.Colonel) return colonel ?? (colonel = DrawColonel());
            if (w == Who.Quartermaster) return quarter ?? (quarter = DrawQuarter());
            return drum ?? (drum = DrawDrum());
        }

        // ---------- персонажі (200x340) ----------
        static Canvas DrawColonel()
        {
            var c = new Canvas(200, 340); Col u = C(0x4d5a32), d = C(0x333d20), gold = C(0xe2b33c);
            c.Rect(68, 235, 28, 85, d); c.Rect(104, 235, 28, 85, d);                              // штани
            c.Rect(62, 290, 36, 38, C(0x15130f)); c.Rect(102, 290, 36, 38, C(0x15130f));          // чоботи
            c.Ellipse(74, 328, 24, 9, C(0x15130f)); c.Ellipse(126, 328, 24, 9, C(0x15130f));
            c.Line(68, 298, 68, 318, 3, C(0x55503f)); c.Line(108, 298, 108, 318, 3, C(0x55503f));
            c.Line(30, 150, 18, 215, 24, d); c.Line(170, 150, 182, 215, 24, d);                   // руки
            c.Ellipse(18, 228, 14, 15, C(0xc98a63)); c.Ellipse(182, 228, 14, 15, C(0xc98a63));
            c.Poly(u, 14, 132, 60, 118, 140, 118, 186, 132, 146, 248, 54, 248);                   // торс-трапеція
            c.Rect(56, 226, 88, 12, C(0x2a1c10)); c.Rect(91, 224, 18, 16, gold);
            c.Line(100, 122, 100, 224, 2, d);
            c.Rect(12, 124, 46, 11, gold); c.Rect(142, 124, 46, 11, gold);                        // погони
            for (int i = 0; i < 3; i++) { c.Ellipse(22 + i * 13, 129, 3, 3, C(0x8e2b1f)); c.Ellipse(154 + i * 13, 129, 3, 3, C(0x8e2b1f)); }
            int[] rib = { 0xb03a2e, 0x2e6bb0, 0xd9c14a, 0x3f8f54 };
            for (int row = 0; row < 5; row++) for (int i = 0; i < 4 - row / 3; i++)               // забагато медалей
                {
                    float x = 107 + i * 13 - row * 1.5f, y = 142 + row * 16;
                    c.Rect(x, y, 9, 6, C(rib[(i + row) % 4])); c.Ellipse(x + 4.5f, y + 10, 4.5f, 4.5f, gold); c.Ellipse(x + 3.5f, y + 9, 1.5f, 1.5f, C(0xfff0b0));
                }
            for (int i = 0; i < 3; i++) { c.Rect(64 + i * 11, 148, 8, 6, C(rib[i])); c.Ellipse(68 + i * 11, 158, 4.5f, 4.5f, gold); }
            c.Rect(80, 104, 40, 20, C(0xa96f4c));                                                  // шия
            var f = DrawColonelFace(); c.Blit(f, 38, -6, 124, 124);
            return c;
        }

        /// <summary>Обличчя 320x320: підборіддя-цеглина, кашкет-аеродром, вуса з власним званням.</summary>
        public static Canvas DrawColonelFace(bool scream = false)
        {
            var c = new Canvas(320, 320); Col s = C(0xd0936b), sd = C(0x9c6243), hair = C(0x3b2a1c);
            float j = scream ? 34 : 0;
            c.Poly(sd, 78, 130, 242, 130, 250, 236 + j * .5f, 214, 292 + j * .7f, 106, 292 + j * .7f, 70, 236 + j * .5f);
            c.Poly(s, 86, 128, 234, 128, 240, 234 + j * .5f, 206, 284 + j * .7f, 114, 284 + j * .7f, 80, 234 + j * .5f);
            c.Ellipse(72, 184, 13, 22, sd); c.Ellipse(248, 184, 13, 22, sd);
            c.Line(160, 262 + j * .7f, 160, 282 + j * .7f, 4, sd);                                 // ямка на підборідді
            c.Line(206, 150, 222, 206, 3, C(0x7c3b2b)); for (int i = 0; i < 4; i++) c.Line(202 + i * 5, 162 + i * 12, 216 + i * 4, 158 + i * 12, 2, C(0x7c3b2b)); // шрам
            foreach (int x in new[] { 122, 198 })
            {
                c.Ellipse(x, 168, 25, scream ? 24 : 16, C(0x2a1510)); c.Ellipse(x, 168, 22, scream ? 21 : 13, C(0xf3ead2));
                float r = scream ? 6 : 8; c.Ellipse(x, 169, r + 3, r + 3, C(0xb3281c)); c.Ellipse(x, 169, r, r, C(0x080404)); c.Ellipse(x - 3, 166, 2.2f, 2.2f, C(0xffffff));
                if (scream) for (int k = 0; k < 6; k++) { double a = k * 1.05 + .4; c.Line(x + 12 * (float)Math.Cos(a), 168 + 12 * (float)Math.Sin(a), x + 20 * (float)Math.Cos(a + .15), 168 + 19 * (float)Math.Sin(a + .15), 1.4f, C(0xc23a2c)); }
            }
            c.Poly(hair, 90, 136, 152, 154, 150, 166, 90, 148); c.Poly(hair, 230, 136, 168, 154, 170, 166, 230, 148); // брови
            c.Poly(sd, 152, 168, 168, 168, 182, 208, 138, 208); c.Poly(C(0xdca37b), 155, 168, 165, 168, 172, 204, 148, 204);
            if (scream)
            {
                c.Ellipse(160, 254, 52, 42, C(0x200505)); c.Ellipse(160, 278, 30, 16, C(0xa8343a));
                for (int i = 0; i < 7; i++) { c.Rect(117 + i * 12.6f, 222 + Math.Abs(i - 3) * 3, 11, 17, i == 5 ? C(0xe2b33c) : C(0xf2ead0)); }
                for (int i = 0; i < 5; i++) c.Rect(129 + i * 12.6f, 280 - Math.Abs(i - 2) * 2, 11, 12, C(0xe6dcbb));
            }
            else c.Line(132, 246, 188, 246, 6, C(0x5a2a20));
            // вуса
            c.Poly(hair, 160, 204, 108, 212, 52, 238, 30, 218, 34, 248, 78, 258, 128, 240, 160, 230, 192, 240, 242, 258, 286, 248, 290, 218, 268, 238, 212, 212);
            for (int i = 0; i < 9; i++) { c.Line(152 - i * 11, 212 + i * 3, 146 - i * 11, 230 + i * 2.6f, 1.6f, C(0x6b4d33)); c.Line(168 + i * 11, 212 + i * 3, 174 + i * 11, 230 + i * 2.6f, 1.6f, C(0x6b4d33)); }
            // кашкет
            c.Poly(C(0x2f381d), 6, 62, 60, 22, 160, 6, 260, 22, 314, 62, 250, 104, 70, 104);
            c.Poly(C(0x56643a), 14, 58, 64, 22, 160, 9, 256, 22, 306, 58, 246, 92, 74, 92);
            c.Rect(72, 88, 176, 28, C(0x7d2018)); c.Line(74, 114, 246, 114, 4, C(0xe2b33c));
            c.Ellipse(160, 82, 24, 24, C(0xb98a22)); c.Ellipse(160, 82, 19, 19, C(0xe8c154)); c.Rect(148, 78, 24, 6, C(0x7a5410)); c.Rect(157, 68, 6, 28, C(0x7a5410));
            c.Poly(C(0x0d0d0d), 70, 116, 250, 116, 238, 142, 160, 152, 82, 142); c.Line(96, 126, 190, 132, 3, C(0x55575a));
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

        // ---------- скримери ----------
        public static Canvas Scare(Who w)
        {
            var c = new Canvas(W, H); c.Rect(0, 0, W, H, C(0x120303));
            for (int i = 0; i < 26; i++) { double a = i * Math.PI / 13; c.Poly(C(0x4a0a08), 320, 180, 320 + 480 * (float)Math.Cos(a), 180 + 480 * (float)Math.Sin(a), 320 + 480 * (float)Math.Cos(a + .1), 180 + 480 * (float)Math.Sin(a + .1)); }
            var f = w == Who.Colonel ? DrawColonelFace(true) : w == Who.Quartermaster ? DrawQuarterFace(true) : DrawDrumFace(true);
            c.Blit(f, 135, -6, 370, 370); c.Glow(320, 260, 300, 240, C(0xff7040), .35f); c.Vignette(.75f); c.Grain(5, .07f);
            return c;
        }

        // ---------- кабінет чергового ----------
        public static Canvas Office(bool lightL, bool lightR, bool doorL, bool doorR, Who atL, Who atR, bool dark)
        {
            var c = new Canvas(W, H);
            c.Grad(0, 0, W, 200, C(0x6f7562), C(0x7c826a)); c.Grad(0, 170, W, 95, C(0x3f5a46), C(0x2c4233)); c.Rect(0, 168, W, 3, C(0x22322a));  // стіна, панель
            c.Grad(0, 262, W, 98, C(0x57442f), C(0x33271b));
            for (int i = -8; i <= 8; i++) c.Line(320 + i * 34, 262, 320 + i * 92, 360, 1.5f, C(0x2a1f15));
            DoorWay(c, 34, lightL, doorL, atL); DoorWay(c, W - 34 - 118, lightR, doorR, atR);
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

        static void DoorWay(Canvas c, float x, bool light, bool closed, Who who)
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
            var t = new Canvas(118, 214); t.Blit(Figure(who), -4, 4, 126, 214, 1f); c.Blit(t, x, 70, 118, 214);
        }

        // ---------- камери ----------
        public static Canvas Room(int room, bool colonelHere, bool quarterHere, int drumStage)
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
                else // клуб
                {
                    c.Rect(60, 30, 520, 180, C(0x1c0f0c)); for (int i = 0; i < 10; i++) { c.Rect(60 + i * 12, 30, 7, 190, C(0x8e1f19)); c.Rect(67 + i * 12, 30, 5, 190, C(0x5f120e)); c.Rect(461 + i * 12, 30, 7, 190, C(0x8e1f19)); c.Rect(468 + i * 12, 30, 5, 190, C(0x5f120e)); }
                    c.Rect(40, 204, 560, 36, C(0x5f4428)); c.Line(40, 205, 600, 205, 4, C(0x9a7146)); c.Glow(320, 120, 180, 160, C(0xffe0a0), .6f);
                    if (drumStage == 0) c.Blit(Figure(Who.Drum), 284, 84, 72, 122, .45f);
                    else if (drumStage == 1) c.Blit(Figure(Who.Drum), 262, 40, 108, 184, .75f);
                    else if (drumStage == 2) c.Blit(Figure(Who.Drum), 226, 24, 176, 300, .95f);
                }
            }
            if (colonelHere) { float fx = hall ? 250 : room == NightSim.Parade ? 210 : 236, h = hall ? 290 : 250; c.Blit(Figure(Who.Colonel), fx, H - h - 8, h * .59f, h, .85f); }
            if (quarterHere) { float h = hall ? 270 : 230; c.Blit(Figure(Who.Quartermaster), colonelHere ? 400 : 340, H - h - 6, h * .59f, h, .85f); }
            c.Multiply(new Col(.5f, .68f, .56f)); c.Vignette(1.05f); c.Grain(room + 10, .09f);
            for (int y = 0; y < H; y += 3) for (int x = 0; x < W; x++) { int k = (y * W + x) * 4; c.P[k] *= .82f; c.P[k + 1] *= .82f; c.P[k + 2] *= .82f; }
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
