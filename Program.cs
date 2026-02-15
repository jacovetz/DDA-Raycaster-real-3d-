using SFML.Graphics;
using SFML.Window;
using SFML.System;

class Program
{
    static void Main()
    {
        Vector2u windowSize = new Vector2u(900, 900);
        Vector2u screenSize = new Vector2u(200, 200);
        
        Vector2f scale = new Vector2f(
            (float) windowSize.X / screenSize.X,
            (float) windowSize.Y / screenSize.Y
        );

        string screenCaption = "Raycaster 3D";
        float renderDistance = 30f;

        RenderWindow window = new RenderWindow(new VideoMode(windowSize), screenCaption);
        window.SetFramerateLimit(60);
        window.Closed += (sender, e) => window.Close();

        ImageAtlas imageAtlas = new ImageAtlas([
            new Image("textures/brick.png"),
            new Image("textures/cloud.png"),
            new Image("textures/gold.png"),
            new Image("textures/lapis.png"),
            new Image("textures/leaves.png"),
            new Image("textures/log.png"),
            new Image("textures/planks.png")
        ]);

        Map map = new Map(30, 30, 30);

        Camera camera = new Camera(new Vector3f(0, 0, 0), screenSize);
        BoxCollider playerCollider = new BoxCollider(new Vector3f(0.4f, 1.5f, 0.4f));
        RigidbodyObject playerRb = new RigidbodyObject(playerCollider, map, new Vector3f(15.5f, 15, 15.5f));
        PlayerController playerController = new PlayerController(camera, playerRb, 0.08f, 0.005f, 0.22f);

        Renderer renderer = new Renderer(screenSize, scale, imageAtlas, renderDistance);

        Raycaster raycaster = new Raycaster(screenSize, map, renderDistance);

        while (window.IsOpen)
        {
            window.DispatchEvents();

            renderer.Render(raycaster.Raycasting(camera), window);

            playerRb.Update();

            camera.Position = playerRb.Position + new Vector3f(0, 0.75f, 0);
            playerController.ReadInput(window);


            window.Display();
        }
    }
}