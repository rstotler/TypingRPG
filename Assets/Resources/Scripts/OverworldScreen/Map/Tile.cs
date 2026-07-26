using UnityEngine;

public class Tile
{
    public string groundType = "";
    public string background1Type = "";
    public string background2Type = "";
    public string foreground1Type = "";
    public string foreground2Type = "";
    public string foreground3Type = "";

    public int houseIdBackground2 = -1;
    public int houseIdForeground1 = -1;
    public int houseIdForeground2 = -1;
    public int houseIdForeground3 = -1;

    public Vector2Int coordinates;

    public bool canPass;
    public string isDoor = "";
    public NPC currentNPC = null;

    public string teleportToMapLevel = "";
    public Vector2Int teleportToMapLevelCoordinates = new Vector2Int(-1, -1);

    public Tile(Vector2Int coordinates)
    {
        this.coordinates = coordinates;
    }

    public bool IsHouseTile()
    {
        if((background2Type.Length >= 6 && background2Type.Substring(0, 6).Equals("House-"))
        || (foreground1Type.Length >= 6 && foreground1Type.Substring(0, 6).Equals("House-"))
        || (foreground2Type.Length >= 6 && foreground2Type.Substring(0, 6).Equals("House-"))
        || (foreground3Type.Length >= 6 && foreground3Type.Substring(0, 6).Equals("House-")))
            return true;

        return false;
    }
}
