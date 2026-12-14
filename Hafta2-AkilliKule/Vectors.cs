using System;

namespace Hafta2_AkilliKule
{
    /// <summary>
    /// 2. Hafta: Genişletilmiş 2B vektör yapısı (Truncate, Distance, DistanceSq).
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

        public Vector2D Truncate(double max)
        {
            double lenSq = LengthSq();
            if (lenSq > max * max && lenSq > 1e-12)
                return this * (max / Math.Sqrt(lenSq));
            return this;
        }

        public static double Distance(Vector2D a, Vector2D b) => (b - a).Length();
        public static double DistanceSq(Vector2D a, Vector2D b) => (b - a).LengthSq();

        public static Vector2D operator +(Vector2D a, Vector2D b) => new Vector2D(a.X + b.X, a.Y + b.Y);
        public static Vector2D operator -(Vector2D a, Vector2D b) => new Vector2D(a.X - b.X, a.Y - b.Y);
        public static Vector2D operator *(Vector2D a, double k) => new Vector2D(a.X * k, a.Y * k);
        public static Vector2D operator *(double k, Vector2D a) => new Vector2D(a.X * k, a.Y * k);

        public override string ToString() => $"({X:F2}, {Y:F2})";
    }

    /// <summary>
    /// Ek görev (3B): 3B balistik fırlatma hızı vektörü için Vector3D yapısı.
    /// Unity sol el koordinat sistemiyle uyumlu (X sağ, Y yukarı, Z ileri).
    /// </summary>
    public struct Vector3D
    {
        public double X;
        public double Y;
        public double Z;

        public Vector3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double Length() => Math.Sqrt(X * X + Y * Y + Z * Z);

        public Vector3D Normalized()
        {
            double l = Length();
            return l > 1e-9 ? this * (1.0 / l) : this;
        }

        public static Vector3D operator +(Vector3D a, Vector3D b) => new Vector3D(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vector3D operator -(Vector3D a, Vector3D b) => new Vector3D(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vector3D operator *(Vector3D a, double k) => new Vector3D(a.X * k, a.Y * k, a.Z * k);

        public override string ToString() => $"({X:F2}, {Y:F2}, {Z:F2})";
    }
}
