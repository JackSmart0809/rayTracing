namespace RayTracer;

public readonly record struct HitRecord(Point3 P, Vec3 Normal, double T, bool FrontFace)
{
    public static HitRecord Create(Ray r, double t, Vec3 outwardNormal)
    {
        bool frontFace = Vec3.Dot(r.Direction, outwardNormal) < 0;
        Vec3 normal = frontFace ? outwardNormal : -outwardNormal;
        return new HitRecord(r.At(t), normal, t, frontFace);
    }
}
public interface IHittable
{
    bool Hit(Ray r, double tMin, double tMax, out HitRecord rec);
}