using System;

namespace Hafta1_GorusVeYon
{
    /// <summary>
    /// 1. Hafta: 2B vektör yapısı (Buckland Vector2D temel alınarak).
    /// </summary>
    public struct Vector2D
    {
        public double X;
        public double Y;

        public Vector2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double Length() => Math.Sqrt(X * X + Y * Y);
        public double LengthSq() => X * X + Y * Y;
        public double Dot(Vector2D v) => X * v.X + Y * v.Y;
        public double Cross(Vector2D v) => X * v.Y - Y * v.X;

        public Vector2D Normalized()
        {
            double l = Length();
            return l > 1e-9 ? this * (1.0 / l) : this;
        }

        public static Vector2D operator +(Vector2D a, Vector2D b) => new Vector2D(a.X + b.X, a.Y + b.Y);
        public static Vector2D operator -(Vector2D a, Vector2D b) => new Vector2D(a.X - b.X, a.Y - b.Y);
        public static Vector2D operator *(Vector2D a, double k) => new Vector2D(a.X * k, a.Y * k);
        public static Vector2D operator *(double k, Vector2D a) => new Vector2D(a.X * k, a.Y * k);

        public override string ToString() => $"({X:F2}, {Y:F2})";
    }
}
