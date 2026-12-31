namespace RayTracer;

public readonly record struct HitRecord(Point3 P, Vec3 Normal, IMaterial Material, double T, bool FrontFace)
{
    public static HitRecord Create(Ray r, double t, Vec3 outwardNormal, IMaterial mat)
    {
        bool frontFace = Vec3.Dot(r.Direction, outwardNormal) < 0;
        Vec3 normal = frontFace ? outwardNormal : -outwardNormal;
        return new HitRecord(r.At(t), normal, mat, t, frontFace);
    }
}
public interface IHittable
{
    bool Hit(Ray r, Interval rayT, out HitRecord rec);
}