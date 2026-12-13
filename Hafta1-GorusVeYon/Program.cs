using System;

namespace Hafta1_GorusVeYon
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=====================================================================");
            Console.WriteLine("  HAFTA 1 - LABORATUVAR DOĞRULAMA (Slayt 25)");
            Console.WriteLine("=====================================================================");
            RunLabChecks();

            Console.WriteLine();
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  HAFTA 1 - ÖDEV: GÖRÜŞ KONİSİ (IsInFov) VE YÖN TESTİ (SideOf)");
            Console.WriteLine("=====================================================================");
            RunHomeworkTests();
        }

        static void RunLabChecks()
        {
            // 1. A(2,1) ile B(8,9) arası mesafe
            Vector2D a = new Vector2D(2, 1);
            Vector2D b = new Vector2D(8, 9);
            Console.WriteLine($"1) A(2,1) -> B(8,9) mesafe: {(b - a).Length():F2} (Beklenen: 10.00)");

            // 2. v = (6,8) büyüklüğü ve birim vektörü
            Vector2D v = new Vector2D(6, 8);
            Console.WriteLine($"2) v=(6,8) büyüklük: {v.Length():F2}, birim: {v.Normalized()} (Beklenen: 10.00, (0.60, 0.80))");

            // 3. Ajan (0,0), ileri (1,0), hedef (2,2) -> açı
            Vector2D fwd = new Vector2D(1, 0);
            Vector2D dir = new Vector2D(2, 2).Normalized();
            double angleDeg = Math.Acos(fwd.Dot(dir)) * 180.0 / Math.PI;
            Console.WriteLine($"3) Ajan (0,0), ileri (1,0), hedef (2,2) açı: {angleDeg:F2}° (Beklenen: 45.00°)");

            // 4. İleri (0,1), hedefe yön (-3,1): sağda mı solda mı?
            int side = VisionAndDirection.SideOf(new Vector2D(0, 0), new Vector2D(0, 1), new Vector2D(-3, 1));
            Console.WriteLine($"4) İleri (0,1), hedef (-3,1): {VisionAndDirection.SideLabel(side)} (Beklenen: Sol (+1))");

            // 5. Kule 20 birim/s, 60° açı -> v.x, v.y
            double rad60 = 60.0 * Math.PI / 180.0;
            Vector2D bulletVel = new Vector2D(20.0 * Math.Cos(rad60), 20.0 * Math.Sin(rad60));
            Console.WriteLine($"5) Kule 20 birim/s @ 60°: {bulletVel} (Beklenen: (10.00, 17.32))");
        }

        static void RunHomeworkTests()
        {
            Vector2D agent = new Vector2D(0, 0);
            Vector2D heading = new Vector2D(0, 1); // +Y yönüne bakıyor
            double fov = 90.0;                     // Yarım açı = 45°
            double range = 10.0;

            var tests = new (string Ad, Vector2D Agent, Vector2D Heading, Vector2D Target, double Fov, double Range, bool BeklenenFov, int BeklenenYon)[]
            {
                ("1. Koninin tam ortasında (ileri)",      agent, heading, new Vector2D(0, 5),     fov, range, true,  0),
                ("2. Koninin içinde, sağda (slayt P1)",   agent, heading, new Vector2D(1, 3),     fov, range, true, -1),
                ("3. Koninin dışında, sağda (slayt P2)",  agent, heading, new Vector2D(4, 1),     fov, range, false,-1),
                ("4. Sınır açısı - tam sol kenar (45°)",  agent, heading, new Vector2D(-5, 5),    fov, range, true,  1),
                ("5. Sınır açısı - tam sağ kenar (45°)",  agent, heading, new Vector2D(5, 5),     fov, range, true, -1),
                ("6. Sınır açısının hemen dışı (45.6°)",  agent, heading, new Vector2D(-5.1, 5),  fov, range, false, 1),
                ("7. Tam menzil sınırı (d = 10)",         agent, heading, new Vector2D(0, 10),    fov, range, true,  0),
                ("8. Menzil dışı (d = 10.1)",             agent, heading, new Vector2D(0, 10.1),  fov, range, false, 0),
                ("9. Ajanın arkasında (180°)",            agent, heading, new Vector2D(0, -4),    fov, range, false, 0),
                ("10. Farklı konum/yön (ajan (2,2), +X)", new Vector2D(2, 2), new Vector2D(1, 0), new Vector2D(5, 4), 90.0, 10.0, true, 1),
            };

            int passed = 0;
            Console.WriteLine($"{"Test",-42} | {"IsInFov",-8} | {"SideOf",-18} | {"Durum"}");
            Console.WriteLine(new string('-', 84));

            foreach (var t in tests)
            {
                bool fovResult = VisionAndDirection.IsInFov(t.Agent, t.Heading, t.Target, t.Fov, t.Range);
                int sideResult = VisionAndDirection.SideOf(t.Agent, t.Heading, t.Target);
                bool ok = (fovResult == t.BeklenenFov) && (sideResult == t.BeklenenYon);
                if (ok) passed++;

                Console.WriteLine($"{t.Ad,-42} | {fovResult,-8} | {VisionAndDirection.SideLabel(sideResult),-18} | {(ok ? "GEÇTİ" : "KALDI")}");
            }

            Console.WriteLine(new string('-', 84));
            Console.WriteLine($"Toplam: {passed}/{tests.Length} test başarılı.");
        }
    }
}
