using SFML.System;

struct Ray
{
    public Vector3f Origin;
    public Vector3f Direction;

    public Ray(Vector3f origin, Vector3f direction)
    {
        Origin = origin;
        Direction = direction;
    }
}