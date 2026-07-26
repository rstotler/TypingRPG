using UnityEngine;

public class TilemapController : MonoBehaviour
{
    public static TilemapController Instance;

    public static GameObject TILEMAP_GROUND_1;
    public static GameObject TILEMAP_GROUND_2;
    public static GameObject TILEMAP_BACKGROUND_1;
    public static GameObject TILEMAP_BACKGROUND_2;
    public static GameObject TILEMAP_FOREGROUND_1;
    public static GameObject TILEMAP_FOREGROUND_2;
    public static GameObject TILEMAP_FOREGROUND_3;
    public static GameObject TILEMAP_MINIMAP;
    public static GameObject OVERWORLD_SCREEN_PLAYER_SPRITE;
    public static GameObject OVERWORLD_SCREEN_NPCS;
    public static GameObject OVERWORLD_SCREEN_OBJECTS;

    void Awake()
    {
        Instance = this;

        TILEMAP_GROUND_1 = transform.Find("Grid").Find("Ground 1").gameObject;
        TILEMAP_GROUND_2 = transform.Find("Grid").Find("Ground 2").gameObject;
        TILEMAP_BACKGROUND_1 = transform.Find("Grid").Find("Background 1").gameObject;
        TILEMAP_BACKGROUND_2 = transform.Find("Grid").Find("Background 2").gameObject;
        TILEMAP_FOREGROUND_1 = transform.Find("Grid").Find("Foreground 1").gameObject;
        TILEMAP_FOREGROUND_2 = transform.Find("Grid").Find("Foreground 2").gameObject;
        TILEMAP_FOREGROUND_3 = transform.Find("Grid").Find("Foreground 3").gameObject;
        TILEMAP_MINIMAP = transform.Find("Grid").Find("Minimap").gameObject;
        OVERWORLD_SCREEN_PLAYER_SPRITE = transform.Find("Grid").Find("Player Sprite").gameObject;
        OVERWORLD_SCREEN_NPCS = transform.Find("Grid").Find("NPCs").gameObject;
        OVERWORLD_SCREEN_OBJECTS = transform.Find("Grid").Find("Objects").gameObject;
    }
}
