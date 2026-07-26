using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class GameLogic : MonoBehaviour
{
    public static GameObject OVERWORLD_LOGIC;
    public static GameObject BATTLE_LOGIC;

    public static Player player;

    string startScreen = "Overworld";

    void Awake()
    {
        OVERWORLD_LOGIC = transform.Find("Overworld").gameObject;
        BATTLE_LOGIC = transform.Find("Battle").gameObject;

        // Load Initial Game Data //
        Map.CreateOverworldMapData("Overworld", new Vector2Int(20, 20));
        Map.CreateTownMapData("Debug Town", new Vector2Int(3, 3)); // Town Size Multipled By 32! (Due To Template-Style Generation)
        Map.CreateInteriorMapData("Debug Shop", new Vector2Int(9, 8)); // ??
        
        OverworldLogic.centerCellPosition = TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.localPosition;

        player = new Player();
        player.mapLevel = "Debug Town";
        player.currentCoordinates = new Vector2Int(3, 3);
        if(OverworldLogic.mapData[player.mapLevel].isOverworld)
            player.previousOverworldCoordinates = new Vector2Int(player.currentCoordinates.x, player.currentCoordinates.y);
    }

    void Start()
    {
        UI.SCREEN_EFFECT_RECT.GetComponent<Image>().material.SetFloat("_Progress", 1.0f); // Reset Screen Transition Progress (Just-In-Case)

        ActivateGameScreen(""); // Toggle All Screens Off
        ActivateGameScreen(startScreen);

        // Load Start Game Data //
        OverworldUI.LoadTilemap(OverworldLogic.mapData[player.mapLevel]);
        OverworldLogic.CenterMapOnPlayer();

        if(startScreen.Equals("Battle")) {
            TilemapController.Instance.gameObject.SetActive(false);
            BattleLogic.StartBattleData();
        }

        // Disable Minimap & Masks (Debug) //
        if(true) {
            TilemapController.TILEMAP_GROUND_1.gameObject.GetComponent<TilemapRenderer>().maskInteraction = SpriteMaskInteraction.None;
            TilemapController.TILEMAP_GROUND_2.gameObject.GetComponent<TilemapRenderer>().maskInteraction = SpriteMaskInteraction.None;
            TilemapController.TILEMAP_BACKGROUND_1.gameObject.GetComponent<TilemapRenderer>().maskInteraction = SpriteMaskInteraction.None;
            TilemapController.TILEMAP_BACKGROUND_2.gameObject.GetComponent<TilemapRenderer>().maskInteraction = SpriteMaskInteraction.None;
            TilemapController.TILEMAP_FOREGROUND_1.gameObject.GetComponent<TilemapRenderer>().maskInteraction = SpriteMaskInteraction.None;
            TilemapController.TILEMAP_FOREGROUND_2.gameObject.GetComponent<TilemapRenderer>().maskInteraction = SpriteMaskInteraction.None;
            TilemapController.TILEMAP_FOREGROUND_3.gameObject.GetComponent<TilemapRenderer>().maskInteraction = SpriteMaskInteraction.None;
            TilemapController.TILEMAP_MINIMAP.gameObject.SetActive(false);
        }
    }

    void ActivateGameScreen(string targetScreen)
    {
        if(targetScreen.Equals("Overworld")) {
            UI.OVERWORLD_UI.SetActive(true);
            OVERWORLD_LOGIC.SetActive(true);

            OverworldInput.InitiateGradientControllers("Overworld");
        } else {
            UI.OVERWORLD_UI.SetActive(false);
            OVERWORLD_LOGIC.SetActive(false);
        }

        if(targetScreen.Equals("Battle")) {
            UI.BATTLE_UI.SetActive(true);
            BATTLE_LOGIC.SetActive(true);
        } else {
            UI.BATTLE_UI.SetActive(false);
            BATTLE_LOGIC.SetActive(false);
        }
    }

    public static void InitiateBattle()
    {
        UI.OVERWORLD_UI.SetActive(false);
        UI.BATTLE_UI.SetActive(true);
        TilemapController.Instance.gameObject.SetActive(false);

        OVERWORLD_LOGIC.SetActive(false);
        BATTLE_LOGIC.SetActive(true);

        BattleLogic.StartBattleData();
    }

    public static void ReturnToOverworldFromBattle()
    {
        OverworldInput.currentInput = "";
        OverworldInput.currentMenuInputLevel = "Overworld";
        OverworldInput.targetInputMoveDirections.Clear();

        UI.BATTLE_UI.SetActive(false);
        UI.OVERWORLD_UI.SetActive(true);
        TilemapController.Instance.gameObject.SetActive(true);

        BATTLE_LOGIC.SetActive(false);
        OVERWORLD_LOGIC.SetActive(true);

        OverworldInput.InitiateGradientControllers("Overworld");
    }
}
