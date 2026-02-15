using SFML.System;

class Map
{
    private Tile[,,] _map;
    private Tile _defaultTile = new Tile(false);
    private Random _random = new Random();

    private int _sizeX;
    private int _sizeY;
    private int _sizeZ;

    public Tile GetTile(Vector3f position)
    {
        int mapPosX = (int)position.X;
        int mapPosY = (int)position.Y;
        int mapPosZ = (int)position.Z;
        
        if(mapPosX < 0 || mapPosX >= _sizeX || mapPosY < 0 || mapPosY >= _sizeY || mapPosZ < 0 || mapPosZ >= _sizeZ)
            return _defaultTile;

        return _map[mapPosX, mapPosY, mapPosZ];
    }
    private Tile GetGeneratedTile(int x, int y, int z)
    {
        Tile tile = _defaultTile; 

        double chance = _random.NextDouble();

        if(chance < 0.1)
        {
            tile = new Tile(true, true, 6);
        }

        if(y == 0 || y == _sizeY - 1)
            tile = new Tile(true, true, 4);

        if(x == 0 || x == _sizeX - 1)
            tile = new Tile(true, true, 1);

        if(z == 0 || z == _sizeZ - 1)
            tile = new Tile(true, true, 0); 

        return tile;
    }
    private void GenerateMap()
    {
        for(int x = 0; x < _sizeX; x++)
        {
            for(int y = 0; y < _sizeY; y++)
            {
                for(int z = 0; z < _sizeZ; z++)
                {
                    _map[x, y, z] = GetGeneratedTile(x, y, z);
                }
            }
        }
    }
    public Map(int mapSizeX, int mapSizeY, int mapSizeZ)
    {
        _sizeX = mapSizeX;
        _sizeY = mapSizeY;
        _sizeZ = mapSizeZ;
        _map = new Tile[mapSizeX, mapSizeY, mapSizeZ];

        GenerateMap();
    }
}
struct Tile
{
    public bool HasWall;
    public bool HasCollision;
    public int TextureId;

    public Tile(bool hasWall, bool hasCollision = false, int textureId = 0)
    {
        HasWall = hasWall;
        HasCollision = hasCollision;
        TextureId = textureId;
    }
}
