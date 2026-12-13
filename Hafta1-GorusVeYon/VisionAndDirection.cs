using System;

namespace Hafta1_GorusVeYon
{
    /// <summary>
    /// 1. Hafta Ödevi: Karekök ve acos kullanmadan görüş konisi (IsInFov)
    /// ve çapraz çarpım ile yön testi (SideOf).
    /// </summary>
    public static class VisionAndDirection
    {
        private const double Epsilon = 1e-9;

        /// <summary>
        /// Hedefin ajanın menzilinde ve görüş konisinde olup olmadığını döndürür.
        /// Karekök (Math.Sqrt) ve ters kosinüs (Math.Acos) kullanılmaz.
        /// </summary>
        public static bool IsInFov(Vector2D agent, Vector2D heading, Vector2D target, double fovDeg, double range)
        {
            if (range < 0.0 || fovDeg <= 0.0)
                return false;

            double headingLenSq = heading.LengthSq();
            if (headingLenSq < Epsilon * Epsilon)
                return false;

            Vector2D toTarget = target - agent;
            double distSq = toTarget.LengthSq();

            // 1. Menzil kontrolü (karekök olmadan: d^2 <= range^2)
            if (distSq > range * range + Epsilon)
                return false;

            // Hedef tam ajanın üstündeyse görünür kabul edilir
            if (distSq < Epsilon * Epsilon)
                return true;

            // 360 derece ve üzeri görüş açısında menzildeki her hedef görülür
            if (fovDeg >= 360.0)
                return true;

            // 2. Açı kontrolü (acos ve sqrt olmadan: nokta çarpımın karesi ile cos^2 karşılaştırması)
            double dot = heading.Dot(toTarget);
            double halfAngleRad = (fovDeg * 0.5) * Math.PI / 180.0;
            double cosHalf = Math.Cos(halfAngleRad);
            double rhs = cosHalf * cosHalf * headingLenSq * distSq;

            if (cosHalf >= 0.0)
            {
                // fovDeg <= 180: hedef önde olmalı (dot >= 0) ve dot^2 >= cos^2 * |h|^2 * |t|^2
                if (dot < -Epsilon)
                    return false;
                return dot * dot + Epsilon >= rhs;
            }
            else
            {
                // fovDeg > 180: öndeki tüm hedefler görülür; arkadakiler için açı sınırı kontrol edilir
                if (dot >= -Epsilon)
                    return true;
                return dot * dot <= rhs + Epsilon;
            }
        }

        /// <summary>
        /// Hedefin ajanın bakış yönüne göre solunda (+1), sağında (-1)
        /// veya aynı doğrultuda (0) olduğunu döndürür.
        /// 2B çapraz çarpım: a.X * b.Y - a.Y * b.X
        /// </summary>
        public static int SideOf(Vector2D agent, Vector2D heading, Vector2D target)
        {
            Vector2D toTarget = target - agent;
            double cross = heading.Cross(toTarget);

            if (cross > Epsilon) return 1;   // Sol
            if (cross < -Epsilon) return -1; // Sağ
            return 0;                        // Aynı doğrultu
        }

        public static string SideLabel(int side)
        {
            if (side > 0) return "Sol (+1)";
            if (side < 0) return "Sağ (-1)";
            return "Aynı doğrultu (0)";
        }
    }
}
