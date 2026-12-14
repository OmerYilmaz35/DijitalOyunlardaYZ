using System;

namespace Hafta2_AkilliKule
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            RunLabVerification();
            Console.WriteLine();
            RunTurretScenarios();
            Console.WriteLine();
            RunBallisticScenarios();
            Console.WriteLine();
            RunBonus3DBallistic();
        }

        static void RunLabVerification()
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  HAFTA 2 - LABORATUVAR DOĞRULAMA (Slayt 21)");
            Console.WriteLine("=====================================================================");

            // 1. Truncate testi
            Vector2D v = new Vector2D(6, 8);
            Console.WriteLine($"1) (6,8).Truncate(5) = {v.Truncate(5)} (Beklenen: (3.00, 4.00))");

            // 2. Euler hata tablosu: m=2, F=(10,0), durgun, 1 sn sonunda gerçek = 2.50 m
            Console.WriteLine("2) Euler Hata Tablosu (m=2 kg, F=(10,0) N, T=1 s, Gerçek=2.50 m):");
            foreach (double dt in new[] { 0.5, 0.1, 0.02 })
            {
                Agent agent = new Agent { Mass = 2.0, MaxSpeed = 100.0, MaxForce = 100.0 };
                int steps = (int)Math.Round(1.0 / dt);
                for (int i = 0; i < steps; i++)
                    agent.Update(new Vector2D(10, 0), dt);
                double hata = agent.Position.X - 2.50;
                Console.WriteLine($"   dt = {dt:0.00} s -> konum = {agent.Position.X:F2} m | hata = +{hata:F2} m");
            }

            // 3. Top fonksiyonları: u=10 m/s, a=-2 m/s^2
            Console.WriteLine("3) Top Fonksiyonları (u=10 m/s, a=-2 m/s²):");
            Console.WriteLine($"   3 sn sonra konum (FuturePosition): {Kinematics.FuturePosition(10, -2, 3):F2} m (Beklenen: 21.00 m)");
            Console.WriteLine($"   16 m için süre (TimeToCoverDistance): {Kinematics.TimeToCoverDistance(10, -2, 16):F2} s (Beklenen: 2.00 s)");
            Console.WriteLine($"   30 m için süre (TimeToCoverDistance): {Kinematics.TimeToCoverDistance(10, -2, 30):F2} (Beklenen: -1.00)");
        }

        static void RunTurretScenarios()
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  HAFTA 2 ÖDEV - KESTİRİM SENARYOLARI (Yaklaşık vs Kesin)");
            Console.WriteLine("=====================================================================");

            Vector2D kule = new Vector2D(0, 0);
            double s = 15.0; // mermi sürati (m/s)

            var scenarios = new (string Ad, Vector2D Hedef, Vector2D Hiz, double MermiSurati)[]
            {
                ("1. Yandan geçen (Slayt A)",  new Vector2D(10, 0), new Vector2D(0, 3),   s),
                ("2. Uzaklaşan (Slayt B)",     new Vector2D(10, 0), new Vector2D(5, 0),   s),
                ("3. Yaklaşan",                new Vector2D(20, 0), new Vector2D(-5, 0),  s),
                ("4. Duran hedef",             new Vector2D(12, 5), new Vector2D(0, 0),   s),
                ("5. Mermiden hızlı kaçan",    new Vector2D(10, 0), new Vector2D(18, 0),  s),
                ("6. Çapraz hızlı hedef",      new Vector2D(8, -6), new Vector2D(6, 8),   s),
            };

            Console.WriteLine($"{"Senaryo",-27} | {"Yaklaşık Nişan (t)",-23} | {"Kesin Nişan (t)",-23} | {"Yaklaşık Iska"}");
            Console.WriteLine(new string('-', 96));

            foreach (var sc in scenarios)
            {
                SmartTurret.NisanAlYaklasik(kule, sc.Hedef, sc.Hiz, sc.MermiSurati, out Vector2D yakNisan, out double yakT);
                bool vururMu = SmartTurret.NisanAl(kule, sc.Hedef, sc.Hiz, sc.MermiSurati, out Vector2D kesNisan, out double kesT);

                string yakStr = $"{yakNisan} ({yakT:F2}s)";
                string kesStr = vururMu ? $"{kesNisan} ({kesT:F2}s)" : "YETİŞEMEZ (false)";

                string iskaStr;
                if (!vururMu)
                {
                    iskaStr = "Yaklaşık yine de ateş eder!";
                }
                else
                {
                    // Yaklaşık nişan noktasına ateş edilirse mermi oraya vardığında hedef nerede olur?
                    double ucusT = Vector2D.Distance(kule, yakNisan) / sc.MermiSurati;
                    Vector2D hedefinGercekYeri = sc.Hedef + sc.Hiz * ucusT;
                    double iska = Vector2D.Distance(yakNisan, hedefinGercekYeri);
                    iskaStr = $"{iska:F2} m";
                }

                Console.WriteLine($"{sc.Ad,-27} | {yakStr,-23} | {kesStr,-23} | {iskaStr}");
            }
        }

        static void RunBallisticScenarios()
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  HAFTA 2 ÖDEV - BALİSTİK ATIŞ AÇILARI (v = 20 m/s)");
            Console.WriteLine("=====================================================================");

            double v = 20.0;
            var ballisticTests = new (string Ad, double X, double Y)[]
            {
                ("Aynı yükseklik (x=30, y=0)",   30.0, 0.0),
                ("Tepede hedef (x=30, y=5)",     30.0, 5.0),
                ("Aşağıda hedef (x=30, y=-5)",   30.0, -5.0),
                ("Menzil dışı (x=45, y=0)",      45.0, 0.0),
            };

            foreach (var bt in ballisticTests)
            {
                bool ok = SmartTurret.AtisAcisi(v, bt.X, bt.Y, out double alcak, out double yuksek);
                if (ok)
                    Console.WriteLine($"- {bt.Ad,-28}: Alçak = {alcak:F2}°, Yüksek = {yuksek:F2}°");
                else
                    Console.WriteLine($"- {bt.Ad,-28}: MENZİL DIŞI (false)");
            }
        }

        static void RunBonus3DBallistic()
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  EK GÖREV (3B): Vector3D İLE FIRLATMA HIZI VEKTÖRÜ");
            Console.WriteLine("=====================================================================");

            Vector3D namlu = new Vector3D(0, 1, 0);
            Vector3D hedef = new Vector3D(18, 6, 24); // yatay mesafe = 30 m, y farkı = +5 m
            double v = 20.0;

            if (SmartTurret.FirlatmaHizi3D(namlu, hedef, v, false, out Vector3D vAlcak, out double yaw, out double pitchA, out double tA))
                Console.WriteLine($"Alçak atış  -> Yaw: {yaw:F1}°, Pitch: {pitchA:F2}°, Hız: {vAlcak}, |v|={vAlcak.Length():F2} m/s, Uçuş: {tA:F2} s");

            if (SmartTurret.FirlatmaHizi3D(namlu, hedef, v, true, out Vector3D vYuksek, out _, out double pitchY, out double tY))
                Console.WriteLine($"Yüksek atış -> Yaw: {yaw:F1}°, Pitch: {pitchY:F2}°, Hız: {vYuksek}, |v|={vYuksek.Length():F2} m/s, Uçuş: {tY:F2} s");
        }
    }
}
