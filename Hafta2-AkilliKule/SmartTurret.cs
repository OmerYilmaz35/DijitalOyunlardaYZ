using System;

namespace Hafta2_AkilliKule
{
    /// <summary>
    /// 2. Hafta Ödevi: Akıllı Kule — Kesin/Yaklaşık Kestirim, 2B Balistik Açı ve 3B Fırlatma Hızı.
    /// </summary>
    public static class SmartTurret
    {
        public const double Gravity = 9.81;
        private const double Eps = 1e-9;

        /// <summary>
        /// Yaklaşık kestirim (Buckland Pursuit): t ≈ |P| / (s + |V|).
        /// </summary>
        public static void NisanAlYaklasik(
            Vector2D kule, Vector2D hedef, Vector2D hedefHiz, double mermiSurati,
            out Vector2D nisan, out double sure)
        {
            Vector2D p = hedef - kule;
            double payda = mermiSurati + hedefHiz.Length();
            sure = payda > Eps ? p.Length() / payda : 0.0;
            nisan = hedef + hedefHiz * sure;
        }

        /// <summary>
        /// Kesin kestirim: |P + V*t| = s*t denkleminden en küçük pozitif kök.
        /// Yetişemiyorsa false döndürür.
        /// </summary>
        public static bool NisanAl(
            Vector2D kule, Vector2D hedef, Vector2D hedefHiz, double mermiSurati,
            out Vector2D nisan, out double sure)
        {
            nisan = hedef;
            sure = 0.0;

            if (mermiSurati <= Eps)
                return false;

            Vector2D p = hedef - kule;
            double c = p.Dot(p); // P·P
            if (c < Eps * Eps)
            {
                nisan = hedef;
                sure = 0.0;
                return true;
            }

            double a = hedefHiz.Dot(hedefHiz) - mermiSurati * mermiSurati; // V·V - s^2
            double b = 2.0 * p.Dot(hedefHiz);                               // 2(P·V)

            double t = -1.0;

            if (Math.Abs(a) < Eps)
            {
                // Doğrusal denklem: b*t + c = 0
                if (Math.Abs(b) < Eps)
                    return false;
                double tLin = -c / b;
                if (tLin >= 0.0) t = tLin;
            }
            else
            {
                double disc = b * b - 4.0 * a * c;
                if (disc < -Eps)
                    return false;

                double sqrtDisc = Math.Sqrt(Math.Max(0.0, disc));
                double t1 = (-b - sqrtDisc) / (2.0 * a);
                double t2 = (-b + sqrtDisc) / (2.0 * a);

                if (t1 >= 0.0 && t2 >= 0.0)
                    t = Math.Min(t1, t2);
                else if (t1 >= 0.0)
                    t = t1;
                else if (t2 >= 0.0)
                    t = t2;
            }

            if (t < 0.0)
                return false;

            sure = t;
            nisan = hedef + hedefHiz * t;
            return true;
        }

        /// <summary>
        /// 2B Balistik atış açıları (derece cinsinden).
        /// tan(theta) = (v^2 ± sqrt(v^4 - g(g*x^2 + 2*y*v^2))) / (g*x)
        /// Menzil dışındaysa false döndürür.
        /// </summary>
        public static bool AtisAcisi(double v, double x, double y, out double alcak, out double yuksek)
        {
            alcak = 0.0;
            yuksek = 0.0;

            if (v <= Eps || x <= Eps)
                return false;

            double v2 = v * v;
            double v4 = v2 * v2;
            double disc = v4 - Gravity * (Gravity * x * x + 2.0 * y * v2);

            if (disc < 0.0)
                return false;

            double sqrtDisc = Math.Sqrt(disc);
            double denom = Gravity * x;

            double tanLow = (v2 - sqrtDisc) / denom;
            double tanHigh = (v2 + sqrtDisc) / denom;

            alcak = Math.Atan(tanLow) * 180.0 / Math.PI;
            yuksek = Math.Atan(tanHigh) * 180.0 / Math.PI;
            return true;
        }

        /// <summary>
        /// Ek görev (3B): Namlu ve hedef 3B konumlarına göre fırlatma hızı vektörü (Vector3D).
        /// </summary>
        public static bool FirlatmaHizi3D(
            Vector3D namlu, Vector3D hedef, double v, bool yuksekAtis,
            out Vector3D firlatmaHizi, out double yawDeg, out double pitchDeg, out double ucusSuresi)
        {
            firlatmaHizi = new Vector3D(0, 0, 0);
            yawDeg = 0.0;
            pitchDeg = 0.0;
            ucusSuresi = 0.0;

            Vector3D d = hedef - namlu;
            double x = Math.Sqrt(d.X * d.X + d.Z * d.Z);
            double y = d.Y;

            if (!AtisAcisi(v, x, y, out double alcak, out double yuksek))
                return false;

            pitchDeg = yuksekAtis ? yuksek : alcak;
            yawDeg = Math.Atan2(d.X, d.Z) * 180.0 / Math.PI;

            double pitchRad = pitchDeg * Math.PI / 180.0;
            Vector3D birimYatay = new Vector3D(d.X / x, 0.0, d.Z / x);

            firlatmaHizi = (birimYatay * Math.Cos(pitchRad) + new Vector3D(0, 1, 0) * Math.Sin(pitchRad)) * v;
            ucusSuresi = x / (v * Math.Cos(pitchRad));
            return true;
        }
    }
}
