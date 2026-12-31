namespace RayTracer;

public class TestWorld
{
    public static HittableList world()
    {
        HittableList world = new HittableList();

        world.Add(new Sphere(new Point3(0, 0, -1), 0.5));
        world.Add(new Sphere(new Point3(0, -100.5, -1), 100));

        return world;
    }
}