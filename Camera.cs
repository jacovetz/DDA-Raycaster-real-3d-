using SFML.System;

class Camera
{
    public Vector3f Position;
    public float Pitch = 0;
    public float Yaw = 0;

    private Vector2u _screenSize;

    public Camera(Vector3f position, Vector2u screenSize)
    {
        Position = position;
        _screenSize = screenSize;
    }
    public Ray ScreenPosToRay(Vector2u position)
    {
        float aspect_ratio = _screenSize.X / _screenSize.Y;

        Vector2f uv = new Vector2f(
            (2f * position.X / _screenSize.X - 1f) * aspect_ratio,
            1f - 2f * position.Y / _screenSize.Y
        );
        Vector3f rayDir = new Vector3f(uv.X, uv.Y, 1);
        rayDir = rayDir.Normalized();
        
        float rotatedY = rayDir.Y * MathF.Cos(Pitch) - rayDir.Z * MathF.Sin(Pitch);
        float rotatedZ = rayDir.Y * MathF.Sin(Pitch) + rayDir.Z * MathF.Cos(Pitch);

        rayDir.Y = rotatedY;
        rayDir.Z = rotatedZ;

        float rotatedX = rayDir.X * MathF.Cos(Yaw) + rayDir.Z * MathF.Sin(Yaw);
        rotatedZ = -rayDir.X *  MathF.Sin(Yaw) + rayDir.Z *  MathF.Cos(Yaw);

        rayDir.X = rotatedX;
        rayDir.Z = rotatedZ;
        

        return new Ray(Position, rayDir);
    }
}