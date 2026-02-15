using SFML.System;

class Raycaster
{
    private Map _map;
    private Vector2u _screenSize;
    private HitData?[,] _valueBuffer;

    private float _renderDistance;

    public Raycaster(Vector2u screenSize, Map map, float renderDistance)
    {
        _map = map;
        _screenSize = screenSize;
        _valueBuffer = new HitData?[screenSize.X, screenSize.Y];
        _renderDistance = renderDistance;
    }
    public HitData? CastRay(Ray ray)
    {
        Vector3f mapPosition = new Vector3f(
            MathF.Floor(ray.Origin.X),
            MathF.Floor(ray.Origin.Y),
            MathF.Floor(ray.Origin.Z)
        );

        Vector3f deltaDistance = new Vector3f(
            ray.Direction.X != 0 ? MathF.Abs(1 / ray.Direction.X) : float.PositiveInfinity,
            ray.Direction.Y != 0 ? MathF.Abs(1 / ray.Direction.Y) : float.PositiveInfinity,
            ray.Direction.Z != 0 ? MathF.Abs(1 / ray.Direction.Z) : float.PositiveInfinity
        );

        Vector3f step = new Vector3f(0, 0, 0);
        Vector3f sideDistance = new Vector3f(0, 0, 0);
        SideEnum side = SideEnum.X;

        if (ray.Direction.X < 0)
        {
            step.X = -1;
            sideDistance.X = (ray.Origin.X- mapPosition.X) * deltaDistance.X;
        }
        else
        {
            step.X = 1;
            sideDistance.X = (mapPosition.X - ray.Origin.X + 1) * deltaDistance.X;
        }

        if (ray.Direction.Y < 0)
        {
            step.Y = -1;
            sideDistance.Y = (ray.Origin.Y- mapPosition.Y) * deltaDistance.Y;
        }
        else
        {
            step.Y = 1;
            sideDistance.Y = (mapPosition.Y - ray.Origin.Y + 1) * deltaDistance.Y;
        }

        if (ray.Direction.Z < 0)
        {
            step.Z = -1;
            sideDistance.Z = (ray.Origin.Z- mapPosition.Z) * deltaDistance.Z;
        }
        else
        {
            step.Z = 1;
            sideDistance.Z = (mapPosition.Z - ray.Origin.Z + 1) * deltaDistance.Z;
        }

        float distance = 0;

        while (true)
        {
            float minSideDistance = MathF.Min(MathF.Min(sideDistance.X, sideDistance.Y), sideDistance.Z);

            if(minSideDistance == sideDistance.X)
            {
                distance = sideDistance.X;
                sideDistance.X += deltaDistance.X;
                mapPosition.X += step.X;
                side = SideEnum.X;
            }
            else if(minSideDistance == sideDistance.Y)
            {
                distance = sideDistance.Y;
                sideDistance.Y += deltaDistance.Y;
                mapPosition.Y += step.Y;
                side = SideEnum.Y;
            }
            else
            {
                distance = sideDistance.Z;
                sideDistance.Z += deltaDistance.Z;
                mapPosition.Z += step.Z;
                side = SideEnum.Z;
            }

            if(distance > _renderDistance)
                return null;

            Tile tile = _map.GetTile(mapPosition);
            if (tile.HasWall)
            {
                Vector3f rayPosition = ray.Origin + ray.Direction * distance;  
                return new HitData(rayPosition, distance, side, tile.TextureId);
            }
        }
    }

    public HitData?[,] Raycasting(Camera camera)
    {
        Parallel.For(0, _screenSize.X, x =>
        {
            for(uint y = 0; y < _screenSize.Y; y++)
            {   
                _valueBuffer[x, y] = CastRay(camera.ScreenPosToRay(new Vector2u((uint)x, y)));
            }
        });

        return _valueBuffer;
    }  
}