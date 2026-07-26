using UnityEngine;

public class TilemapObjectInitData
{
    public string imageName;
    public string imagePath;
    public Color color;

    public TilemapObjectInitData(string imageName, string imagePath, Color color)
    {
        this.imageName = imageName;
        this.imagePath = imagePath;
        this.color = color;
    }
}
