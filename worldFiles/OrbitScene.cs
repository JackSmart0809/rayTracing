namespace RayTracer;

public class OrbitScene
{
    
    public static void Scene()
    {
        build(out HittableList world, out Camera cam);
        Render(world, cam, 120, new Vec3(13, 2, 3));
    }
    
    
    public static void Render(HittableList world, Camera cam, int totalFrames, Vec3 StartingcameraPosition)
    {
        for( int frame = 0; frame < totalFrames; frame++)
        {
            double angle = 2 * Math.PI * frame / totalFrames;
            double x = StartingcameraPosition.X * Math.Cos(angle) - StartingcameraPosition.Z * Math.Sin(angle);
            double z = StartingcameraPosition.X * Math.Sin(angle) + StartingcameraPosition.Z * Math.Cos(angle);
            Vec3 cameraPosition = new(x, StartingcameraPosition.Y, z);
            cam.LookFrom = cameraPosition;
            cam.Render(world, $"orbitFrames/image_{frame}.ppm");
        }
    }
        public static void build(out HittableList world, out Camera cam)
        {
             world = new HittableList();
        
            var ground = new Lambertian(new Color(0.5, 0.5, 0.5));
            world.Add(new Sphere(new Vec3(0,-1000,0), 1000, ground));
            
            for (int a = -11; a < 11; a++)
            {
                for (int b = -11; b < 11; b++)
                {
                    double chooseMat = Random.Shared.NextDouble();
                    Point3 center = new Vec3(a + 0.9 * Random.Shared.NextDouble(), 0.2, b + 0.9 * Random.Shared.NextDouble());

                    if ((center - new Vec3(4, 0.2, 0)).Length > 0.9)
                    {
                        IMaterial sphereMaterial;

                        if (chooseMat < 0.8)
                        {
                            // diffuse
                            var albedo = ColorWriter.RandomColor(0, 1) * ColorWriter.RandomColor(0, 1);
                            sphereMaterial = new Lambertian(albedo);
                            world.Add(new Sphere(center, 0.2, sphereMaterial));
                        }
                        else if (chooseMat < 0.95)
                        {
                            // metal
                            var albedo = ColorWriter.RandomColor(0.5, 1);
                            var fuzz = Random.Shared.NextDouble() * 0.5;
                            sphereMaterial = new Metal(albedo, fuzz);
                            world.Add(new Sphere(center, 0.2, sphereMaterial));
                        }
                        else
                        {
                            // glass
                            sphereMaterial = new Dielectric(1.5);
                            world.Add(new Sphere(center, 0.2, sphereMaterial));
                        }
                    }
                }
            }
            
            // center Balls
            
            IMaterial material1 = new Dielectric(1.5);
            world.Add(new Sphere(new Point3(0, 1, 0), 1, material1));
            
            IMaterial material2 = new Lambertian(new Color(0.4, 0.2, 0.1));
            world.Add(new Sphere(new Point3(-4, 1, 0), 1, material2));
            
            IMaterial material3 = new Metal(new Color(0.7, 0.6, 0.5), 0.0);
            world.Add(new Sphere(new Point3(4, 1, 0), 1, material3));

            cam = new Camera
            {
                aspectRatio = 16.0 / 9.0,
                imageWidth = 800,
                samplesPerPixel = 200,
                maxDepth = 50,
                vFov = 20,
                LookFrom = new Point3(13, 2, 3),
                LookAt = new Point3(0, 0, 0),
                Up = new Vec3(0, 1, 0),
                
                defocusAngle = 0.6,
                focusDistance = 10
            };
        }
}