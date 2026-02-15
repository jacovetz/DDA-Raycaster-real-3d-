using SFML.Graphics;
using SFML.System;

class Renderer
{
    private Texture _renderTexture;
    private Sprite _renderSprite;
    private byte[] _textureData;
    private uint _pixelDataSize;

    private ImageAtlas _imageAtlas;

    private float _renderDistance;

    public Renderer(Vector2u screenSize, Vector2f scale, ImageAtlas imageAtlas, float renderDistance)
    {
        _pixelDataSize = 4;

        _renderTexture = new Texture(screenSize);
        _renderSprite = new Sprite(_renderTexture);
        _textureData = new byte[screenSize.X * screenSize.Y * _pixelDataSize];
        _imageAtlas = imageAtlas;
        _renderDistance = renderDistance;

        _renderSprite.Scale = scale;
    }
    private Vector2u GetTextureShift(Vector3f position, SideEnum side, Vector2u textureSize)
    {
        Vector3f fracPosition = new Vector3f(
            position.X - MathF.Floor(position.X),
            position.Y - MathF.Floor(position.Y),
            position.Z - MathF.Floor(position.Z)  
        );
            
        Vector2u textureShift = new Vector2u(0, 0);

        switch (side)
        {
            case SideEnum.X:
                textureShift = new Vector2u(
                    (uint)(fracPosition.Z * textureSize.X),
                     (uint)(fracPosition.Y * textureSize.Y)
                );
                break;
            case SideEnum.Y:
                textureShift = new Vector2u(
                    (uint)(fracPosition.X * textureSize.X),
                    (uint)(fracPosition.Z * textureSize.Y)
                );
                break;
            case SideEnum.Z:
                textureShift = new Vector2u(
                    (uint)(fracPosition.X * textureSize.X),
                    (uint)(fracPosition.Y * textureSize.Y)
                );
                break;
        }
        return textureSize - textureShift - new Vector2u(1, 1);
    }
    private Color GetColor(HitData? hitDataNullable)
    {
        Color voidColor = new Color(0, 0, 0);
        Color color = voidColor;

        if(hitDataNullable != null)
        {
            HitData hitData = (HitData) hitDataNullable;

            Image image = _imageAtlas.GetTexture(hitData.TextureId);

            Vector2u textureShift = GetTextureShift(hitData.HitPosition, hitData.Side, image.Size);
            
            color = image.GetPixel(textureShift);

            float bright = hitData.Distance / _renderDistance;

            color = new Color(
                (byte)(color.R + (voidColor.R - color.R) * bright),
                (byte)(color.G + (voidColor.G - color.G) * bright),
                (byte)(color.B + (voidColor.B - color.B) * bright)
            );

            
        }
        return color;
    }
    public void Render(HitData?[,] hitsData, RenderWindow window)
    {
        uint width = (uint) hitsData.GetLength(0);
        uint height = (uint) hitsData.GetLength(1);

        for (uint x = 0; x < width; x++)
        {
            for (uint y = 0; y < height; y++)
            {
                Color pixelColor = GetColor(hitsData[x, y]);
                
                uint index = (y * width + x) * _pixelDataSize;

                _textureData[index + 0] = pixelColor.R;
                _textureData[index + 1] = pixelColor.G;
                _textureData[index + 2] = pixelColor.B;
                _textureData[index + 3] = 255;
            }
        }

        _renderTexture.Update(_textureData);
        window.Draw(_renderSprite);
    }
}