namespace RayTracer;

public readonly record struct Vec3(double X, double Y, double Z)
{
    public double LengthSquared => X * X + Y * Y + Z * Z;
    public double Length => Math.Sqrt(LengthSquared);
    
    public static Vec3 operator -(Vec3 a) => new Vec3(-a.X, -a.Y, -a.Z);
    public static Vec3 operator +(Vec3 a, Vec3 b) => new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vec3 operator -(Vec3 a, Vec3 b) => new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vec3 operator *(Vec3 a, Vec3 b) => new Vec3(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
    public static Vec3 operator *(double t, Vec3 a) => new Vec3(t * a.X, t * a.Y, t * a.Z);
    public static Vec3 operator *(Vec3 a, double t) => t * a;
    public static Vec3 operator /(Vec3 a, double t) => (1 / t) * a;
    
    public static double Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    
    public static Vec3 Cross(Vec3 u, Vec3 v) => new(
        u.Y * v.Z - u.Z * v.Y,
        u.Z * v.X - u.X * v.Z,
        u.X * v.Y - u.Y * v.X);

    public static Vec3 UnitVector(Vec3 v) => v / v.Length;

    public override string ToString() => $"{X} {Y} {Z}";
    
    public static Vec3 RandomVector() =>
        new(Random.Shared.NextDouble(), Random.Shared.NextDouble(), Random.Shared.NextDouble());

    public static Vec3 RandomVector(double min, double max) =>
        new(RandomRange(min, max), RandomRange(min, max), RandomRange(min, max));

    private static double RandomRange(double min, double max) =>
        min + (max - min) * Random.Shared.NextDouble();
    
    public static Vec3 RandomUnitVector()
    {
        while (true)
        {
            Vec3 p = RandomVector(-1, 1);
            double lengthSquared = p.LengthSquared;

            if (lengthSquared > 1e-160 && lengthSquared <= 1)
            {
                return p / Math.Sqrt(lengthSquared);
            }
        }
    }

    public static Vec3 RandomInUnitDisk()
    {
        while (true)
        {
            Vec3 p = new(RandomRange(-1, 1), RandomRange(-1, 1), 0);
            if (p.LengthSquared <= 1)
            {
                return p;
            }
        }
    }
    
    public static Vec3 Reflect(Vec3 v, Vec3 n) => v - 2 * Dot(v, n) * n;
    
    public static Vec3 Refract(Vec3 uv, Vec3 n, double ratio)
    {
        double cosTheta = Math.Min(Dot(-uv, n), 1.0);
        Vec3 rOutPerp = ratio * (uv + cosTheta * n);
        Vec3 rOutParallel = -Math.Sqrt(Math.Abs(1.0 - rOutPerp.LengthSquared)) * n;
        return rOutPerp + rOutParallel;
    }
    
    public bool NearZero()
    {
        const double s = 1e-8;
        return (Math.Abs(X) < s) && (Math.Abs(Y) < s) && (Math.Abs(Z) < s);
    }
    
    public static Vec3 randomOnHemisphere(Vec3 normal)
    {
        Vec3 onUnitSphere = RandomUnitVector();
        if (Dot(onUnitSphere, normal) > 0.0)
            return onUnitSphere;
        else
            return -onUnitSphere;
    }
}