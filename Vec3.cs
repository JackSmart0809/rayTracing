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
}