using SFML.System;

public enum SideEnum{X, Y, Z}

struct HitData
{
    public Vector3f HitPosition;
    public float Distance;
    public SideEnum Side;
    public int TextureId;

    public HitData(Vector3f hitPosition, float distance, SideEnum side, int textureId)
    {
        (HitPosition, Distance, Side, TextureId) = (hitPosition, distance, side, textureId);
    }
}
