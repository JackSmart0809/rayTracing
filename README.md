# Ray Tracer

A ray tracer written from scratch in C#, with no graphics libraries. Every pixel is worked out by firing rays into the scene and following them as they bounce.

![The camera circling a scene of around 480 balls](orbit.gif)

I built it by working through [Ray Tracing in One Weekend](https://raytracing.github.io/books/RayTracingInOneWeekend.html), translating the C++ into C# as I went. 
As i went through i saw some additions I could make such as the orbiting camera for a video, and adding multithreading to speed it up as 120 frames would have taken days of processing otherwise.

## The final render

![Glass, matte and metal balls surrounded by hundreds of smaller ones](renders/cover.png)

| | Still | Orbit |
|---|---|---|
| **Size** | 1920 × 1080 | 800 × 450 |
| **Samples per pixel** | 500 | 200 |
| **Frames** | 1 | 120 |
| **Time** | 18 minutes | 2 hours |

All rendering done on 2023 MacBook Air M2

## What it does

- **Three materials:** matte, metal with adjustable fuzz, and glass that both bends and reflects light
- **A movable camera with adjustable field of view**
- **Diffuse Material**, so light bounces in random directions and the scene is lit by the sky
- **Depth of field**, so things out of focus blur like they would through a real lens
- **Antialiasing and gamma correction**

### What i added to the project
- **Multi-threading**, with rows of the image shared across every CPU core
- **Mulitple Scenes**, so you can pick which one to render
- **Orbiting camera**, so you can make a video of the scene
- **Extra modularity**, so you can add your own materials and scenes easily

## Running it

You need Dotnet 10

``` bash
git clone https://github.com/JackSmart0809/rayTracing.git
cd rayTracing
mkdir -p orbitFrames
dotnet run -c Release
```

Use `-c Release`. A debug build can be around 10 times slower.

`Program.cs` picks the scene. It's set to the orbit, which takes hours, so for a quick first picture change it to:

```csharp
TestWorld.Scene();
```

Single pictures are saved as `image.ppm`, and orbit frames go in `orbitFrames/`. To turn them into something easier to open, use [ffmpeg](https://ffmpeg.org):

```
ffmpeg -i image.ppm image.png
ffmpeg -framerate 24 -i orbitFrames/image_%d.ppm -vf "split[a][b];[a]palettegen[p];[b][p]paletteuse" -loop 0 orbit.gif
```

## How it works

1. The camera fires rays through each pixel, each one nudged by a random amount.
2. Each ray is checked against every ball to find the closest hit.
3. The material it hits decides where the ray goes next and how much of each colour survives.
4. That repeats until the ray reaches the sky, gets absorbed, or hits the 50 bounce limit.
5. All the samples for a pixel are averaged, gamma corrected and saved.

| File | Job |
|---|---|
| `Vec3.cs` | Vector maths, used for points, directions and colours |
| `Ray.cs` | A starting point and a direction |
| `Sphere.cs` | Works out where a ray hits a ball |
| `HittableList.cs` | Holds the scene and finds the closest hit |
| `Camera.cs` | Fires the rays and builds the image |
| `materials/` | Matte, metal and glass |
| `worldFiles/` | The scenes |

## What's next

- A bounding volume hierarchy, so a ray can skip balls it was never going to hit
- More materials,
- Being able to import 3D models, so you can render more than just balls
- Objects that give off light
- Saving straight to PNG

## Progress Through the project

## How it got there
## How it got there

| Surface normals | The bug |
|:---:|:---:|
| <img src="renders/sphereOnFloor.png" width="400" alt="A ball shaded in rainbow colours on green ground"> | <img src="renders/bug.png" width="400" alt="The same scene, almost completely black"> |
| Coloured by which way each surface faces | I fired 10 rays per pixel, then divided by 100 |

| Diffuse light | Depth of field |
|:---:|:---:|
| <img src="renders/70Reflectance.png" width="400" alt="A matte grey ball with a soft shadow"> | <img src="renders/DefocusBlur.png" width="400" alt="A sharp blue ball with a blurred horizon"> |
| Light bounces in random directions, which gives real shadows | The ball is in focus and the horizon isn't |
## Credit

Based on [_Ray Tracing in One Weekend_](https://raytracing.github.io) by Peter Shirley, Trevor David Black and Steve Hollasch.
