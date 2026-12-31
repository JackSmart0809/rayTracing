namespace RayTracer;

public static class TwoSphere
{
    public static HittableList world()
    {
        HittableList world = new HittableList();
        
        var ground = new Lambertian(new Color(0.8, 0.8, 0.0));
        var ball = new Lambertian(new Color(0.1, 0.2, 0.5));

        world.Add(new Sphere(new Point3(0, 0, -1), 0.5, ball));


        world.Add(new Sphere(new Point3(0, 0, -1), 0.5, ball));
        world.Add(new Sphere(new Point3(0.8, 0, -1), 0.1, ball));
        world.Add(new Sphere(new Point3(0, -100.5, -1), 100, ground));

        return world;
    }
}