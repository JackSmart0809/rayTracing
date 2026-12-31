namespace RayTracer;

public class HittableList : IHittable
{
    private readonly List<IHittable> objects = new();
    
    public void Add(IHittable obj) => objects.Add(obj);
    
    public bool Hit(Ray r, double tMin, double tMax, out HitRecord rec)
    {
        rec = default;
        bool hitAnything = false;
        double closestSoFar = tMax;

        foreach (var obj in objects)
        {
            if (obj.Hit(r, tMin, closestSoFar, out var tempRec))
            {
                hitAnything = true;
                closestSoFar = tempRec.T;
                rec = tempRec;
            }
        }
        
        return hitAnything;
    }
}
