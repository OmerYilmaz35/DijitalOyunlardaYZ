using System;

namespace Hafta2_AkilliKule
{
    /// <summary>
    /// 2. Hafta Laboratuvar: Yarı örtük (semi-implicit) Euler kullanan Agent sınıfı
    /// ve sabit ivmeli hareket (Simple Soccer top) fonksiyonları.
    /// </summary>
    public class Agent
    {
        public Vector2D Position;
        public Vector2D Velocity;
        public Vector2D Heading;
        public double Mass = 1.0;
        public double MaxSpeed = 10.0;
        public double MaxForce = 20.0;

        public void Update(Vector2D kuvvet, double dt)
        {
            Vector2D sinirliKuvvet = kuvvet.Truncate(MaxForce);
            Vector2D ivme = sinirliKuvvet * (1.0 / Mass);
            Velocity = Velocity + ivme * dt;
            Velocity = Velocity.Truncate(MaxSpeed);
            Position = Position + Velocity * dt;
            if (Velocity.LengthSq() > 1e-8)
                Heading = Velocity.Normalized();
        }
    }

    public static class Kinematics
    {
        public static double FuturePosition(double u, double a, double t)
        {
            return u * t + 0.5 * a * t * t;
        }

        public static double TimeToCoverDistance(double u, double a, double mesafe)
        {
            // v^2 = u^2 + 2*a*x
            double vSq = u * u + 2.0 * a * mesafe;
            if (vSq < 0.0) return -1.0; // Ulaşamaz

            double v = Math.Sqrt(vSq);
            if (Math.Abs(a) < 1e-9)
                return u > 1e-9 ? mesafe / u : -1.0;

            double t = (v - u) / a;
            return t >= 0.0 ? t : -1.0;
        }
    }
}
