namespace RayTracer;

public static class ThreeSpheres
{
    public static HittableList world()
    {
        var ground = new Lambertian(new Color(0.8, 0.8, 0.0));
        var center = new Lambertian(new Color(0.1, 0.2, 0.5));
        var left = new Dielectric(1.5);
        var bubble = new Dielectric(1.0 / 1.33);
        var right  = new Metal(new Color(0.8, 0.6, 0.2),0.9);
        
        var world = new HittableList();
        world.Add(new Sphere(new Point3( 0, -100.5, -1.0), 100, ground));
        world.Add(new Sphere(new Point3( 0, 0, -1.2), 0.5, center));
        world.Add(new Sphere(new Point3(-1, 0, -1.0), 0.5, left));
        world.Add(new Sphere(new Point3(-1, 0, -1.0), 0.4, bubble));
        world.Add(new Sphere(new Point3( 1, 0, -1.0), 0.5, right));

        return world;
    }
}