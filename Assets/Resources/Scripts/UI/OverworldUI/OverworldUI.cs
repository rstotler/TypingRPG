using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class OverworldUI : MonoBehaviour
{
    public static GameObject UTILITY_SCREEN_TEXT_OBJECTS;
    public static GameObject EQUIPPED_RUNES;

    public static Vector2 OVERWORLD_AREA_MENU_SIZE;
    public static Vector2 OVERWORLD_AREA_MENU_LOCATION;
    public static Vector2 OVERWORLD_UTILITY_MENU_SIZE;
    public static Vector2 OVERWORLD_TERTIARY_ITEMS_MENU_SIZE;
    public static Vector2 OVERWORLD_TERTIARY_ITEMS_MENU_LOCATION;
    public static Vector2 OVERWORLD_TERTIARY_EQUIP_SIZE;

    void Awake()
    {
        UTILITY_SCREEN_TEXT_OBJECTS = transform.Find("Overworld Utility Menu").Find("Menu Text").gameObject;
        EQUIPPED_RUNES = transform.Find("Overworld Area Menu").Find("Equipped Runes").gameObject;

        OVERWORLD_UTILITY_MENU_SIZE = new Vector2(350.0f, 433.0f);
        OVERWORLD_AREA_MENU_SIZE = new Vector2(1000.0f, 1000.0f);
        OVERWORLD_AREA_MENU_LOCATION = new Vector2((Screen.width / 2.0f) - (OVERWORLD_AREA_MENU_SIZE.x / 2.0f) - (OVERWORLD_UTILITY_MENU_SIZE.x / 2.0f), 40.0f);
        OVERWORLD_TERTIARY_ITEMS_MENU_SIZE = new Vector2(1000.0f, 250.0f);
        OVERWORLD_TERTIARY_ITEMS_MENU_LOCATION = new Vector2((Screen.width / 2.0f) - (OVERWORLD_AREA_MENU_SIZE.x / 2.0f) - (OVERWORLD_UTILITY_MENU_SIZE.x / 2.0f), 50.0f);
        OVERWORLD_TERTIARY_EQUIP_SIZE = new Vector2(1000.0f, 444.0f);
    }

    public static void LoadTilemap(Map mapData)
    {
        // Load Player Position //
        Vector2 playerPos = OverworldLogic.centerCellPosition + GameLogic.player.currentCoordinates;
        TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.localPosition = new Vector3(playerPos.x, playerPos.y, 0);

        // Load Tile Image Dictionaries //
        Dictionary<string, TileBase> groundTiles = new Dictionary<string, TileBase>();
        Dictionary<string, TileBase> houseTiles = new Dictionary<string, TileBase>();

        // Get Overworld Images //
        if(mapData.isOverworld) {
            groundTiles.Add("Grass", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Overworld/Overworld_222"));
            groundTiles.Add("Tree1", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Overworld/Overworld_131"));
            groundTiles.Add("Tree2", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Overworld/Overworld_132"));
            groundTiles.Add("Mountain", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Overworld/Overworld_149"));
            groundTiles.Add("Town", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Overworld/Overworld_142"));
        }

        // Get Town Images //
        else if(mapData.isTown) {
            groundTiles.Add("Grass-1", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Grass_1"));
            groundTiles.Add("Grass-2", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Grass_2"));
            groundTiles.Add("Grass-3", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Grass_3"));

            houseTiles.Add("Walkway-1", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Walkway_1"));
            houseTiles.Add("Walkway-2", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Walkway_2"));

            houseTiles.Add("House-Wall-Bottom-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Middle"));
            houseTiles.Add("House-Wall-Bottom-Middle-Basic", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Middle_Basic"));
            houseTiles.Add("House-Wall-Bottom-Middle-Single", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Middle_Single"));
            houseTiles.Add("House-Wall-Bottom-Side", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Side"));
            houseTiles.Add("House-Wall-Bottom-Side-Single", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Side_Single"));
            houseTiles.Add("House-Wall-Bottom-Side-Single-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Side_Single_Left"));
            houseTiles.Add("House-Wall-Bottom-Side-Single-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Side_Single_Right"));
            houseTiles.Add("House-Wall-Bottom-Side-Basic-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Side_Basic_Left"));
            houseTiles.Add("House-Wall-Bottom-Side-Basic-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Bottom_Side_Basic_Right"));
            houseTiles.Add("House-Wall-Top-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Middle"));
            houseTiles.Add("House-Wall-Top-Middle-Seamless", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Middle_Seamless"));
            houseTiles.Add("House-Wall-Top-Middle-Damage-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Middle_Damage_Left"));
            houseTiles.Add("House-Wall-Top-Middle-Damage-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Middle_Damage_Right"));
            houseTiles.Add("House-Wall-Top-Side", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Side"));
            houseTiles.Add("House-Wall-Top-Side-Single-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Side_Single_Left"));
            houseTiles.Add("House-Wall-Top-Side-Single-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Side_Single_Right"));
            houseTiles.Add("House-Wall-Top-Side-Single-Left-Seamless", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Side_Single_Left_Seamless"));
            houseTiles.Add("House-Wall-Top-Side-Single-Right-Seamless", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Side_Single_Right_Seamless"));
            houseTiles.Add("House-Wall-Top-Side-Seamless", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Top_Side_Seamless"));
            
            houseTiles.Add("House-Wall-Angle-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Angle_Left"));
            houseTiles.Add("House-Wall-Angle-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Angle_Right"));
            houseTiles.Add("House-Wall-Angle-Left-Decorative", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Angle_Left_Decorative"));
            houseTiles.Add("House-Wall-Angle-Right-Decorative", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Wall_Angle_Right_Decorative"));
            
            houseTiles.Add("House-Roof-Bottom-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Bottom_Middle"));
            houseTiles.Add("House-Roof-Bottom-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Bottom_Left"));
            houseTiles.Add("House-Roof-Bottom-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Bottom_Right"));
            houseTiles.Add("House-Roof-Middle-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Middle_Middle"));
            houseTiles.Add("House-Roof-Middle-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Middle_Left"));
            houseTiles.Add("House-Roof-Middle-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Middle_Right"));
            houseTiles.Add("House-Roof-Top-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Top_Middle"));
            houseTiles.Add("House-Roof-Top-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Top_Left"));
            houseTiles.Add("House-Roof-Top-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Top_Right"));
            
            houseTiles.Add("House-Roof-Angle-Bottom-Left-NoWall", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Bottom_Left_NoWall"));
            houseTiles.Add("House-Roof-Angle-Bottom-Right-NoWall", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Bottom_Right_NoWall"));
            houseTiles.Add("House-Roof-Angle-Bottom-Left-Wall", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Bottom_Left_Wall"));
            houseTiles.Add("House-Roof-Angle-Bottom-Left-Roof", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Bottom_Left_Roof"));
            houseTiles.Add("House-Roof-Angle-Bottom-Right-Wall", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Bottom_Right_Wall"));
            houseTiles.Add("House-Roof-Angle-Bottom-Right-Roof", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Bottom_Right_Roof"));
            houseTiles.Add("House-Roof-Angle-Middle-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Middle_Left"));
            houseTiles.Add("House-Roof-Angle-Middle-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Middle_Right"));
            houseTiles.Add("House-Roof-Angle-Top-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Top_Left"));
            houseTiles.Add("House-Roof-Angle-Top-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Roof_Angle_Top_Right"));
            houseTiles.Add("House-Section-Roof-Angle-Top-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Section_Roof_Angle_Top_Left"));
            houseTiles.Add("House-Section-Roof-Angle-Top-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Section_Roof_Angle_Top_Right"));
            houseTiles.Add("House-Outer-Section-Roof-Angle-Middle-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Outer_Section_Roof_Angle_Middle_Left"));
            houseTiles.Add("House-Outer-Section-Roof-Angle-Middle-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Outer_Section_Roof_Angle_Middle_Right"));
            houseTiles.Add("House-Inner-Section-Roof-Angle-Middle-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Inner_Section_Roof_Angle_Middle_Left"));
            houseTiles.Add("House-Inner-Section-Roof-Angle-Middle-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Inner_Section_Roof_Angle_Middle_Right"));
            houseTiles.Add("House-Section-Roof-Angle-Bottom-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Section_Roof_Angle_Bottom_Left"));
            houseTiles.Add("House-Section-Roof-Angle-Bottom-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Section_Roof_Angle_Bottom_Right"));

            houseTiles.Add("House-Door-Top-Left-Closed", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Door_Top_Left_Closed"));
            houseTiles.Add("House-Door-Bottom-Left-Closed", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Door_Bottom_Left_Closed"));
            houseTiles.Add("House-Door-Top-Left-Open", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Door_Top_Left_Open"));
            houseTiles.Add("House-Door-Bottom-Left-Open", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Door_Bottom_Left_Open"));
            houseTiles.Add("House-Door-Top-Right-Closed", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Door_Top_Right_Closed"));
            houseTiles.Add("House-Door-Bottom-Right-Closed", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Door_Bottom_Right_Closed"));
            houseTiles.Add("House-Door-Top-Right-Open", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Door_Top_Right_Open"));
            houseTiles.Add("House-Door-Bottom-Right-Open", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Door_Bottom_Right_Open"));

            houseTiles.Add("House-Window-Single", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Single"));
            houseTiles.Add("House-Window-Single-Wide-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Single_Wide_Left"));
            houseTiles.Add("House-Window-Single-Wide-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Single_Wide_Right"));
            houseTiles.Add("House-Window-Single-TripleWide-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Single_TripleWide_Left"));
            houseTiles.Add("House-Window-Single-TripleWide-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Single_TripleWide_Right"));
            houseTiles.Add("House-Window-Single-TripleWide-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Single_TripleWide_Middle"));
            houseTiles.Add("House-Window-Double-Bottom", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_Bottom"));
            houseTiles.Add("House-Window-Double-Wide-Bottom-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_Wide_Bottom_Left"));
            houseTiles.Add("House-Window-Double-Wide-Bottom-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_Wide_Bottom_Right"));
            houseTiles.Add("House-Window-Double-TripleWide-Bottom-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_TripleWide_Bottom_Left"));
            houseTiles.Add("House-Window-Double-TripleWide-Bottom-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_TripleWide_Bottom_Right"));
            houseTiles.Add("House-Window-Double-TripleWide-Bottom-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_TripleWide_Bottom_Middle"));
            houseTiles.Add("House-Window-Double-Top", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_Top"));
            houseTiles.Add("House-Window-Double-Wide-Top-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_Wide_Top_Left"));
            houseTiles.Add("House-Window-Double-Wide-Top-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_Wide_Top_Right"));
            houseTiles.Add("House-Window-Double-TripleWide-Top-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_TripleWide_Top_Left"));
            houseTiles.Add("House-Window-Double-TripleWide-Top-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_TripleWide_Top_Right"));
            houseTiles.Add("House-Window-Double-TripleWide-Top-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Double_TripleWide_Top_Middle"));
            houseTiles.Add("House-Window-Triple-Bottom", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Bottom"));
            houseTiles.Add("House-Window-Triple-Wide-Bottom-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Wide_Bottom_Left"));
            houseTiles.Add("House-Window-Triple-Wide-Bottom-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Wide_Bottom_Right"));
            houseTiles.Add("House-Window-Triple-TripleWide-Bottom-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Bottom_Left"));
            houseTiles.Add("House-Window-Triple-TripleWide-Bottom-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Bottom_Right"));
            houseTiles.Add("House-Window-Triple-TripleWide-Bottom-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Bottom_Middle"));
            houseTiles.Add("House-Window-Triple-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Middle"));
            houseTiles.Add("House-Window-Triple-Wide-Middle-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Wide_Middle_Left"));
            houseTiles.Add("House-Window-Triple-Wide-Middle-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Wide_Middle_Right"));
            houseTiles.Add("House-Window-Triple-TripleWide-Middle-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Middle_Left"));
            houseTiles.Add("House-Window-Triple-TripleWide-Middle-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Middle_Right"));
            houseTiles.Add("House-Window-Triple-TripleWide-Middle-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Middle_Middle"));
            houseTiles.Add("House-Window-Triple-Top", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Top"));
            houseTiles.Add("House-Window-Triple-Wide-Top-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Wide_Top_Left"));
            houseTiles.Add("House-Window-Triple-Wide-Top-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_Wide_Top_Right"));
            houseTiles.Add("House-Window-Triple-TripleWide-Top-Left", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Top_Left"));
            houseTiles.Add("House-Window-Triple-TripleWide-Top-Right", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Top_Right"));
            houseTiles.Add("House-Window-Triple-TripleWide-Top-Middle", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Accessories/Window_Triple_TripleWide_Top_Middle"));

            houseTiles.Add("House-Grass-Front-1", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Grass_Front_1"));
            houseTiles.Add("House-Grass-Front-2", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/House/Grass_Front_2"));

            houseTiles.Add("Tree-1-Top", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/TownObjects/Tree-1_Top"));
            houseTiles.Add("Tree-1-Bottom", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/TownObjects/Tree-1_Bottom"));

            houseTiles.Add("Solid-1", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Solid-1"));
            houseTiles.Add("Solid-2", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Solid-2"));
            houseTiles.Add("Solid-3", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Solid-3"));
        }

        // Get Interior Images //
        else if(mapData.isInside) {
            groundTiles.Add("Grass-1", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Grass_1"));
            groundTiles.Add("Grass-2", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Grass_2"));
            groundTiles.Add("Grass-3", Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Grass_3"));
        }

        // Draw Tilemap //
        TilemapController.TILEMAP_GROUND_1.GetComponent<Tilemap>().ClearAllTiles();
        TilemapController.TILEMAP_GROUND_2.GetComponent<Tilemap>().ClearAllTiles();
        TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().ClearAllTiles();
        TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().ClearAllTiles();
        TilemapController.TILEMAP_FOREGROUND_1.GetComponent<Tilemap>().ClearAllTiles();
        TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().ClearAllTiles();
        TilemapController.TILEMAP_MINIMAP.GetComponent<Tilemap>().ClearAllTiles();

        TileBase pathRuleTile = Resources.Load<TileBase>("Images/UI/Tilesets/RuleTiles/Path RuleTile");
        TileBase grassRuleTile = Resources.Load<TileBase>("Images/UI/Tilesets/RuleTiles/Grass RuleTile");
        List<Vector3Int> edgePathTiles = new List<Vector3Int>();
        List<Vector2Int> houseGrassFrontTileList = new List<Vector2Int>();
        List<Vector2Int> houseWindowTileList = new List<Vector2Int>();

        // Draw Map //
        for(int x = 0; x < mapData.mapTiles.Count; x++) {
            for(int y = 0; y < mapData.mapTiles[0].Count; y++) {
                string groundType = mapData.mapTiles[x][y].groundType;
                if(groundTiles.ContainsKey(mapData.mapTiles[x][y].groundType) || mapData.mapTiles[x][y].groundType.Equals("Path") || (!mapData.isOverworld && groundType.Equals("Grass"))) {
                    if(!mapData.isOverworld && groundType.Equals("Grass")) {
                        int randomNum = 1;
                        if(Random.Range(0, 7) == 0) randomNum = Random.Range(2, 4);
                        groundType = "Grass-" + randomNum;
                    }

                    if(groundType.Equals("Path")) {
                        TilemapController.TILEMAP_GROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(x, y, 0), grassRuleTile);
                        TilemapController.TILEMAP_GROUND_2.GetComponent<Tilemap>().SetTile(new Vector3Int(x, y, 0), pathRuleTile);
                    }
                    else if(groundTiles.ContainsKey(groundType))
                        TilemapController.TILEMAP_GROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(x, y, 0), groundTiles[groundType]);
                }
                if(houseTiles.ContainsKey(mapData.mapTiles[x][y].background1Type))
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(x, y, 0), houseTiles[mapData.mapTiles[x][y].background1Type]);
                if(houseTiles.ContainsKey(mapData.mapTiles[x][y].background2Type))
                    TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetTile(new Vector3Int(x, y, 0), houseTiles[mapData.mapTiles[x][y].background2Type]);
                if(houseTiles.ContainsKey(mapData.mapTiles[x][y].foreground1Type))
                    TilemapController.TILEMAP_FOREGROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(x, y, 0), houseTiles[mapData.mapTiles[x][y].foreground1Type]);
                if(houseTiles.ContainsKey(mapData.mapTiles[x][y].foreground2Type))
                    TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().SetTile(new Vector3Int(x, y, 0), houseTiles[mapData.mapTiles[x][y].foreground2Type]);
                if(houseTiles.ContainsKey(mapData.mapTiles[x][y].foreground3Type))
                    TilemapController.TILEMAP_FOREGROUND_3.GetComponent<Tilemap>().SetTile(new Vector3Int(x, y, 0), houseTiles[mapData.mapTiles[x][y].foreground3Type]);

                if(mapData.mapTiles[x][y].background2Type.Length >= 18 && mapData.mapTiles[x][y].background2Type.Substring(0, 18).Equals("House-Grass-Front-"))
                    houseGrassFrontTileList.Add(new Vector2Int(x, y));
                if(mapData.mapTiles[x][y].background2Type.Length >= 13 && mapData.mapTiles[x][y].background2Type.Substring(0, 13).Equals("House-Window-"))
                    houseWindowTileList.Add(new Vector2Int(x, y));
                if(mapData.mapTiles[x][y].foreground2Type.Length >= 13 && mapData.mapTiles[x][y].foreground2Type.Substring(0, 13).Equals("House-Window-"))
                    houseWindowTileList.Add(new Vector2Int(x, y));

                MinimapController.SetTile(mapData.mapTiles[x][y]);

                if((x == 0 || x == mapData.mapTiles.Count - 1 || y == 0 || y == mapData.mapTiles[0].Count - 1)
                && groundType.Equals("Path"))
                    edgePathTiles.Add(new Vector3Int(x, y, 0));
            }
        }
        TilemapController.TILEMAP_GROUND_2.GetComponent<Tilemap>().RefreshAllTiles();

        // Fix Town Exit Paths //
        List<Vector2Int> exitPathTileList = new List<Vector2Int>();
        for(int i = 0; i < edgePathTiles.Count; i++) {
            string groundTileName = TilemapController.TILEMAP_GROUND_2.GetComponent<Tilemap>().GetSprite(edgePathTiles[i]).name;
            string background1TileName = "";
            if(TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().GetSprite(edgePathTiles[i]) != null)
                background1TileName = TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().GetSprite(edgePathTiles[i]).name;

            if((edgePathTiles[i].x == 0 || edgePathTiles[i].x == mapData.mapTiles.Count - 1) && background1TileName.Equals("")) {
                if(groundTileName.Equals("Path_Corner_TopLeft") || groundTileName.Equals("Path_Corner_TopRight")) {
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(edgePathTiles[i].x, edgePathTiles[i].y, 0), Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Path_Side_Bottom"));
                    exitPathTileList.Add(new Vector2Int(edgePathTiles[i].x, edgePathTiles[i].y));
                }
                else if(groundTileName.Equals("Path_Corner_BottomLeft") || groundTileName.Equals("Path_Corner_BottomRight")) {
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(edgePathTiles[i].x, edgePathTiles[i].y, 0), Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Path_Side_Top"));
                    exitPathTileList.Add(new Vector2Int(edgePathTiles[i].x, edgePathTiles[i].y));
                }
                    
                else if(groundTileName.Equals("Path_Side_Right") || groundTileName.Equals("Path_Side_Left")) {
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(edgePathTiles[i].x, edgePathTiles[i].y, 0), Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Path_Middle"));
                    exitPathTileList.Add(new Vector2Int(edgePathTiles[i].x, edgePathTiles[i].y));
                }
            }
            else if((edgePathTiles[i].y == 0 || edgePathTiles[i].y == mapData.mapTiles[0].Count - 1) && background1TileName.Equals("")) {
                if(groundTileName.Equals("Path_Corner_BottomLeft") || groundTileName.Equals("Path_Corner_TopLeft")) {
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(edgePathTiles[i].x, edgePathTiles[i].y, 0), Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Path_Side_Right"));
                    exitPathTileList.Add(new Vector2Int(edgePathTiles[i].x, edgePathTiles[i].y));
                }
                    
                else if(groundTileName.Equals("Path_Corner_BottomRight") || groundTileName.Equals("Path_Corner_TopRight")) {
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(edgePathTiles[i].x, edgePathTiles[i].y, 0), Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Path_Side_Left"));
                    exitPathTileList.Add(new Vector2Int(edgePathTiles[i].x, edgePathTiles[i].y));
                }
                    
                else if(groundTileName.Equals("Path_Side_Top") || groundTileName.Equals("Path_Side_Bottom")) {
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTile(new Vector3Int(edgePathTiles[i].x, edgePathTiles[i].y, 0), Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Path_Middle"));
                    exitPathTileList.Add(new Vector2Int(edgePathTiles[i].x, edgePathTiles[i].y));
                }
            }
        }

        // Load NPCs //
        foreach(Transform npcTransform in TilemapController.OVERWORLD_SCREEN_NPCS.transform)
            GameObject.Destroy(npcTransform.gameObject);
        OverworldLogic.npcList.Clear();

        // Load NPC Data //
        if(mapData.npcStartList != null) {
            for(int i = 0; i < mapData.npcStartList.Count; i++) {
                GameObject npcGameObject = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/OverworldScreen/NPC"));
                npcGameObject.transform.SetParent(TilemapController.OVERWORLD_SCREEN_NPCS.transform, false);
                Tile targetTile = mapData.mapTiles[mapData.npcStartList[i].initCoordinates.x][mapData.npcStartList[i].initCoordinates.y];
                npcGameObject.GetComponent<NPC>().Initialize(mapData.level, mapData.npcStartList[i], targetTile);

                npcGameObject.GetComponent<NPC>().shopData = mapData.npcStartList[i].shopData;
                if(mapData.npcStartList[i].dialogueData != null) {
                    npcGameObject.GetComponent<NPC>().LoadNPCDialogue(mapData.npcStartList[i].dialogueData);
                    
                    if(npcGameObject.GetComponent<NPC>().shopData != null
                    && !npcGameObject.GetComponent<NPC>().dialogueSequence.dialogueList.ContainsKey("Shop Closed")) {
                        npcGameObject.GetComponent<NPC>().dialogueSequence.dialogueList.Add("Shop Closed", new List<Dialogue>());
                        npcGameObject.GetComponent<NPC>().dialogueSequence.dialogueList["Shop Closed"].Add(new Dialogue("Thanks for shopping with us!", null));
                    }
                }
            }
        }

        // Load House Data //
        OverworldLogic.houseList.Clear();
        if(mapData.houseStartList != null)
            OverworldLogic.houseList = new List<HouseInitData>(mapData.houseStartList);

        // Load Object Data //
        OverworldLogic.objectList.Clear();
        if(mapData.objectStartList != null) {
            OverworldLogic.objectList = new List<TilemapObject>(mapData.objectStartList);

            // Load UI Image Objects //
            foreach(TilemapObject tilemapObject in OverworldLogic.objectList) {
                if(!tilemapObject.ObstacleExists(mapData) && tilemapObject.tilemapObjectInitDataList != null) {
                    GameObject objectGameObjectParent = new GameObject();
                    objectGameObjectParent.name = tilemapObject.type;
                    objectGameObjectParent.transform.SetParent(TilemapController.OVERWORLD_SCREEN_OBJECTS.transform, false);
                    objectGameObjectParent.transform.localPosition = new Vector3(-2.09f + tilemapObject.coordinates.x, 1.28f + tilemapObject.coordinates.y, 0.0f);

                    foreach(TilemapObjectInitData tilemapObjectInitData in tilemapObject.tilemapObjectInitDataList) {
                        GameObject imageGameObject = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/Image Object"));
                        UnityEngine.Tilemaps.Tile imageTile = Resources.Load<UnityEngine.Tilemaps.Tile>("Images/UI/Tilesets/Tiles/TownObjects/" + tilemapObjectInitData.imagePath);
                        imageGameObject.GetComponent<SpriteRenderer>().sprite = imageTile.sprite;
                        imageGameObject.transform.SetParent(objectGameObjectParent.transform, false);
                        imageGameObject.name = tilemapObjectInitData.imageName;
                        imageGameObject.transform.localPosition = new Vector3(0.0f, 0.0f, 0.0f);
                        imageGameObject.GetComponent<SpriteRenderer>().sortingOrder = 50 + (mapData.mapTiles[0].Count - tilemapObject.coordinates.y);
                        imageGameObject.GetComponent<SpriteRenderer>().color = tilemapObjectInitData.color;
                    }
                }
            }
        }

        // Color Tilemap //
        Vector2Int noiseOffset1 = new Vector2Int(Random.Range(1000, 10000), Random.Range(1000, 10000));
        Vector2Int noiseOffset2 = new Vector2Int(Random.Range(1000, 10000), Random.Range(1000, 10000));
        for(int x = 0; x < mapData.mapTiles.Count; x++) {
            for(int y = 0; y < mapData.mapTiles[0].Count; y++) {

                // Color Paths //
                float pathNoise = Mathf.PerlinNoise((x + noiseOffset2.x) * 0.05f, (y + noiseOffset2.y) * 0.05f);
                Color pathColor = Color.Lerp(mapData.pathMainColor, mapData.pathAccentColor, pathNoise);

                TilemapController.TILEMAP_GROUND_2.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                TilemapController.TILEMAP_GROUND_2.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), pathColor);
                
                if(exitPathTileList.Contains(new Vector2Int(x, y))) {
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), pathColor);
                }

                // Color Grass //
                float grassNoise = Mathf.PerlinNoise((x + noiseOffset1.x) * 0.05f, (y + noiseOffset1.y) * 0.05f);
                Color tileGrassColor = Color.Lerp(mapData.grassMainColor, mapData.grassAccentColor, grassNoise);

                TilemapController.TILEMAP_GROUND_1.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                TilemapController.TILEMAP_GROUND_1.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), tileGrassColor);

                if(houseGrassFrontTileList.Contains(new Vector2Int(x, y))) {
                    TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                    TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), tileGrassColor);
                }

                // Color Windows //
                if(houseWindowTileList.Contains(new Vector2Int(x, y))) {
                    string background2TileName = "";
                    string foreground2TileName = "";
                    if(TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)) != null) background2TileName = TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)).name;
                    if(TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)) != null) foreground2TileName = TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)).name;
                    
                    if(background2TileName.Length >= 7 && background2TileName.Substring(0, 7).Equals("Window_")) {
                        TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                        TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), Map.windowColor);
                    } else if(foreground2TileName.Length >= 7 && foreground2TileName.Substring(0, 7).Equals("Window_")) {
                        TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                        TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), Map.windowColor);
                    }
                }
            }
        }

        // Color House Roofs //
        foreach(HouseInitData houseInitData in OverworldLogic.houseList) {
            Vector2Int sizeMod = new Vector2Int(0, houseInitData.roofDepth);
            if(houseInitData.roofType.Equals("Angled")) sizeMod.y = houseInitData.size.x / 2;

            Vector2Int coordMod = new Vector2Int(0, 0);
            if(houseInitData.leftWingSize.x != -1 || houseInitData.backRoomSize.x != -1 || houseInitData.roofType.Equals("Flat")) { coordMod.x = -1; sizeMod.x += 1; }
            if(houseInitData.rightWingSize.x != -1 && houseInitData.leftWingSize.x == -1 && houseInitData.roofType.Equals("Angled")) sizeMod.x += 1;

            int yCoordinateDiff = houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y;
            int frontSectionHeight = (houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y) + houseInitData.backRoomSize.y + (houseInitData.size.x / 2) + 2 - 1;
            if(houseInitData.backRoomSize.x != -1) sizeMod.y += (houseInitData.backRoomCoordinates.y + houseInitData.backRoomSize.y) - (houseInitData.coordinates.y + (frontSectionHeight - (houseInitData.size.x / 2) - (yCoordinateDiff - 1)));

            noiseOffset1 = new Vector2Int(Random.Range(1000, 5000), Random.Range(1000, 10000));
            for(int x = houseInitData.GetCoordinates().x + coordMod.x; x < houseInitData.GetCoordinates().x + houseInitData.GetSize().x + sizeMod.x; x++) {
                for(int y = houseInitData.GetCoordinates().y + coordMod.y; y < houseInitData.GetCoordinates().y + houseInitData.GetSize().y + sizeMod.y; y++) {
                    if(x >= 0 && x < mapData.mapTiles.Count && y >= 0 && y < mapData.mapTiles[0].Count) {
                        string background2TileName = "";
                        string foreground1TileName = "";
                        string foreground2TileName = "";
                        string foreground3TileName = "";
                        if(TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)) != null) background2TileName = TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)).name;
                        if(TilemapController.TILEMAP_FOREGROUND_1.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)) != null) foreground1TileName = TilemapController.TILEMAP_FOREGROUND_1.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)).name;
                        if(TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)) != null) foreground2TileName = TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)).name;
                        if(TilemapController.TILEMAP_FOREGROUND_3.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)) != null) foreground3TileName = TilemapController.TILEMAP_FOREGROUND_3.GetComponent<Tilemap>().GetTile(new Vector3Int(x, y, 0)).name;

                        float noise = Mathf.PerlinNoise((x + noiseOffset1.x) * 0.20f, (y + noiseOffset1.y) * 0.20f);
                        Color roofColor = Color.Lerp(houseInitData.roofMainColor, houseInitData.roofAccentColor, noise);

                        if(!mapData.mapTiles[x][y].houseIdBackground2.Equals("") && mapData.mapTiles[x][y].houseIdBackground2 == houseInitData.id
                        && ((background2TileName.Length >= 5 && background2TileName.Substring(0, 5).Equals("Roof_")) || (background2TileName.Length >= 19 && (background2TileName.Substring(0, 19).Equals("Inner_Section_Roof_") || background2TileName.Substring(0, 19).Equals("Outer_Section_Roof_") || background2TileName.Substring(0, 19).Equals("Section_Roof_Angle_"))))
                        && !background2TileName.Equals("Roof_Angle_Bottom_Left_Wall") && !background2TileName.Equals("Roof_Angle_Bottom_Right_Wall")) {
                            TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                            TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), roofColor);
                        }
                        if(!mapData.mapTiles[x][y].houseIdForeground1.Equals("") && mapData.mapTiles[x][y].houseIdForeground1 == houseInitData.id
                        && ((foreground1TileName.Length >= 5 && foreground1TileName.Substring(0, 5).Equals("Roof_")) || (foreground1TileName.Length >= 19 && (foreground1TileName.Substring(0, 19).Equals("Inner_Section_Roof_") || foreground1TileName.Substring(0, 19).Equals("Outer_Section_Roof_") || foreground1TileName.Substring(0, 19).Equals("Section_Roof_Angle_"))))
                        && !foreground1TileName.Equals("Roof_Angle_Bottom_Left_Wall") && !foreground1TileName.Equals("Roof_Angle_Bottom_Right_Wall")) {
                            TilemapController.TILEMAP_FOREGROUND_1.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                            TilemapController.TILEMAP_FOREGROUND_1.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), roofColor);
                        }
                        if(!mapData.mapTiles[x][y].houseIdForeground2.Equals("") && mapData.mapTiles[x][y].houseIdForeground2 == houseInitData.id
                        && ((foreground2TileName.Length >= 5 && foreground2TileName.Substring(0, 5).Equals("Roof_")) || (foreground2TileName.Length >= 19 && (foreground2TileName.Substring(0, 19).Equals("Inner_Section_Roof_") || foreground2TileName.Substring(0, 19).Equals("Outer_Section_Roof_") || foreground2TileName.Substring(0, 19).Equals("Section_Roof_Angle_"))))
                        && !foreground2TileName.Equals("Roof_Angle_Bottom_Left_Wall") && !foreground2TileName.Equals("Roof_Angle_Bottom_Right_Wall")) {
                            TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                            TilemapController.TILEMAP_FOREGROUND_2.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), roofColor);
                        }
                        if(!mapData.mapTiles[x][y].houseIdForeground3.Equals("") && mapData.mapTiles[x][y].houseIdForeground3 == houseInitData.id
                        && ((foreground3TileName.Length >= 5 && foreground3TileName.Substring(0, 5).Equals("Roof_")) || (foreground3TileName.Length >= 19 && (foreground3TileName.Substring(0, 19).Equals("Inner_Section_Roof_") || foreground3TileName.Substring(0, 19).Equals("Outer_Section_Roof_") || foreground3TileName.Substring(0, 19).Equals("Section_Roof_Angle_"))))
                        && !foreground3TileName.Equals("Roof_Angle_Bottom_Left_Wall") && !foreground3TileName.Equals("Roof_Angle_Bottom_Right_Wall")) {
                            TilemapController.TILEMAP_FOREGROUND_3.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                            TilemapController.TILEMAP_FOREGROUND_3.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), roofColor);
                        }
                    }
                }
            }
        }
    
        // Color Objects //
        foreach(TilemapObject tilemapObject in OverworldLogic.objectList) {
            for(int y = tilemapObject.coordinates.y; y < tilemapObject.coordinates.y + tilemapObject.size.y; y++) {
                for(int x = tilemapObject.coordinates.x; x < tilemapObject.coordinates.x + tilemapObject.size.x; x++) {
                    Color targetColor = new Color(1.0f, 1.0f, 1.0f);

                    if(tilemapObject.type.Equals("Tree") && tilemapObject.colorList.ContainsKey("Tree Trunk")) targetColor = tilemapObject.colorList["Tree Trunk"];

                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetTileFlags(new Vector3Int(x, y, 0), TileFlags.None);
                    TilemapController.TILEMAP_BACKGROUND_1.GetComponent<Tilemap>().SetColor(new Vector3Int(x, y, 0), targetColor);
                }
            }
        }
    }

    public static void InitializeOverworldScreen()
    {
        if(OverworldLogic.currentActiveShop != null) {
            OverworldLogic.currentActiveShop = null;

            OverworldTertiaryMenu.Instance.gameObject.SetActive(false);
            OverworldAreaMenu.Instance.ResizeMenu(OVERWORLD_AREA_MENU_SIZE, OVERWORLD_AREA_MENU_LOCATION, false);
        }
    }

    public static void InitializeShopScreen(Shop targetShop)
    {
        OverworldLogic.currentActiveShop = targetShop;
        Shop.shopMenuLevel = "Buy Or Sell";

        MessageMenu.Instance.gameObject.SetActive(false);
        MessageSubmenu.Instance.gameObject.SetActive(false);
        TilemapController.Instance.gameObject.SetActive(false);

        OverworldAreaMenu.Instance.ResizeMenu(new Vector2(OVERWORLD_AREA_MENU_SIZE.x, OVERWORLD_AREA_MENU_SIZE.y - 290.0f), OVERWORLD_AREA_MENU_LOCATION, false);
    }

    public static void LoadShopScreen()
    {
        // Occurs After OverworldAreaMenu Resizes //

        OverworldTertiaryMenu.Instance.GetComponent<Menu>().SetBorderSize(MessageMenu.MESSAGE_SUBMENU_SIZE);

        Transform menuParent = OverworldTertiaryMenu.Instance.transform.parent;
        int previousIndex = OverworldTertiaryMenu.Instance.transform.GetSiblingIndex();
        OverworldTertiaryMenu.Instance.transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);
        OverworldTertiaryMenu.Instance.GetComponent<RectTransform>().anchoredPosition = new Vector2(OVERWORLD_AREA_MENU_LOCATION.x + OVERWORLD_AREA_MENU_SIZE.x - OverworldTertiaryMenu.Instance.currentSize.x, OVERWORLD_AREA_MENU_LOCATION.y + 290.0f - OverworldTertiaryMenu.Instance.currentSize.y - 10.0f);
        Vector2 menuLocation = OverworldTertiaryMenu.Instance.GetComponent<RectTransform>().anchoredPosition;
        OverworldTertiaryMenu.Instance.transform.SetParent(menuParent, true);
        OverworldTertiaryMenu.Instance.transform.SetSiblingIndex(previousIndex);

        OverworldTertiaryMenu.Instance.gameObject.SetActive(true);
        OverworldTertiaryMenu.TEXT_CONTAINER.SetActive(false);
        OverworldTertiaryMenu.Instance.ResizeMenu(new Vector2(MessageMenu.MESSAGE_SUBMENU_SIZE.x, 180.0f), menuLocation, false);
    }

    public static void InitializeShopBuyAndSellScreen()
    {
        // Occurs After Player Selects "Buy" Or "Sell" Option //

        OverworldTertiaryMenu.TEXT_CONTAINER.SetActive(false);

        Transform menuParent = OverworldTertiaryMenu.Instance.transform.parent;
        int previousIndex = OverworldTertiaryMenu.Instance.transform.GetSiblingIndex();
        OverworldTertiaryMenu.Instance.transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);
        Vector2 menuLocation = OverworldTertiaryMenu.Instance.GetComponent<RectTransform>().anchoredPosition;
        OverworldTertiaryMenu.Instance.transform.SetParent(menuParent, true);
        OverworldTertiaryMenu.Instance.transform.SetSiblingIndex(previousIndex);

        OverworldTertiaryMenu.Instance.ResizeMenu(new Vector2(MessageMenu.MESSAGE_SUBMENU_SIZE.x, 50.0f), menuLocation, false);
    }
}
