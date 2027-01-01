namespace RayTracer;

public static class TestWorld
{
    public static void Scene()
    {
        var ground = new Lambertian(new Color(0.8, 0.8, 0.0));
        var ball = new Lambertian(new Color(0.1, 0.2, 0.5));

        var world = new HittableList();
        world.Add(new Sphere(new Point3(0, 0, -1.2), 0.5, ball));
        world.Add(new Sphere(new Point3(0, -100.5, -1), 100, ground));

        var cam = new Camera
        {
            aspectRatio = 16.0 / 9.0,
            imageWidth = 400,
            samplesPerPixel = 50,
            maxDepth = 50,
            vFov = 60,
            LookFrom = new Point3(-2, 2, 1),
            LookAt = new Point3(0, 0, -1),
            Up = new Vec3(0, 1, 0),
            defocusAngle = 10.0,
            focusDistance = 3.4
        };
     
        cam.Render(world);
    }
}