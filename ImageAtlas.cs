using SFML.Graphics;

class ImageAtlas
{
    private Image[] _images;

    public ImageAtlas(Image[] images)
    {
        _images = images;
    }
    public Image GetTexture(int textureId)
    {
        if(textureId < 0 || textureId >= _images.Length)
            return _images[0];

        return _images[textureId];
    }
}