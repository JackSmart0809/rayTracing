namespace RayTracer;

public class Sphere : IHittable
{
    public Point3 Center { get; }
    public double Radius { get; }

    public Sphere(Point3 center, double radius)
    {
        Center = center;
        Radius = radius;
    }

    public bool Hit(Ray r, double tMin, double tMax, out HitRecord rec)
    {
        Vec3 oc = Center - r.Origin;
        double a = r.Direction.LengthSquared;
        double h = Vec3.Dot(r.Direction, oc);
        double c = oc.LengthSquared - Radius * Radius;
        
        double discriminant = h * h - a * c;

        if (discriminant < 0)
        {
            rec = default;
            return false;
        }
        
        double sqrtDiscriminant = Math.Sqrt(discriminant);
        
        
        // Find the nearest root that lies in the acceptable range.
        
        double root = (h - sqrtDiscriminant) / a;
        if (root < tMin || root >= tMax)
        {
            root = (h + sqrtDiscriminant) / a;
            if (root < tMin || root >= tMax)
            {
                rec = default;
                return false;
            }
        }
        
        Vec3 outwardNormal = (r.At(root) - Center) / Radius;  
        rec = HitRecord.Create(r, root, outwardNormal);
        
        return true;
            
    }
        
        
}
