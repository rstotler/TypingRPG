using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class OverworldLogic : MonoBehaviour
{
    public static Dictionary<string, Map> mapData = new Dictionary<string, Map>();
    public static Vector2 centerCellPosition;
    static int encounterRate;

    static Vector2 movementStartPosition;

    public static List<NPC> npcList = new List<NPC>();
    public static List<HouseInitData> houseList = new List<HouseInitData>();
    public static List<TilemapObject> objectList = new List<TilemapObject>();
    public static DialogueSequence currentActiveDialogue = null;
    public static Shop currentActiveShop = null;

    public static bool startMenuLevelChange = false;
    public static string processOverworldEvent = "";

    void Update()
    {
        if(!Map.initLevel.Equals(""))
            UpdateChangePlayerMapLevel();
        else if(!processOverworldEvent.Equals(""))
            InitiateOverworldEvent();
        else if(!OverworldInput.processOverworldMenuInput.Equals(""))
            InitiateMenuLevelChange();
        else if(OverworldAreaMenu.Instance.justFinishedOpening || startMenuLevelChange)
            StartMenuLevelChange();

        else {
            if(GameLogic.player.targetMoveDirection == new Vector2Int(0, 0)
            && OverworldInput.targetInputMoveDirections.Count > 0)
                InitiateMovePlayer(OverworldInput.targetInputMoveDirections[0]);

            if(GameLogic.player.targetMoveDirection != new Vector2Int(0, 0))
                UpdateMovePlayer();

            else if(currentActiveDialogue != null && MessageMenu.Instance.resizeTimer == 1.0)
                currentActiveDialogue.Update();
        }
    }

    public static void InitiateMovePlayer(KeyCode targetDirection)
    {
        // Get Target Move Location //
        Vector2Int targetMoveLocation = GameLogic.player.currentCoordinates;
        Vector2Int targetMoveDirection = new Vector2Int(0, 0);
        string facingDirection = "";
        
        if(targetDirection.Equals(KeyCode.RightArrow)) {
            targetMoveLocation.x += 1;
            targetMoveDirection.x += 1;
            facingDirection = "Right";
        }
        else if(targetDirection.Equals(KeyCode.LeftArrow)) {
            targetMoveLocation.x -= 1;
            targetMoveDirection.x -= 1;
            facingDirection = "Left";
        }
        else if(targetDirection.Equals(KeyCode.UpArrow)) {
            targetMoveLocation.y += 1;
            targetMoveDirection.y += 1;
            facingDirection = "Up";
        }
        else if(targetDirection.Equals(KeyCode.DownArrow)) {
            targetMoveLocation.y -= 1;
            targetMoveDirection.y -= 1;
            facingDirection = "Down";
        }

        // Move Player //
        if(!((mapData[GameLogic.player.mapLevel].isOverworld || mapData[GameLogic.player.mapLevel].isInside) && (targetMoveLocation.x < 0 || targetMoveLocation.y < 0
        || targetMoveLocation.x >= mapData[GameLogic.player.mapLevel].mapSize.x || targetMoveLocation.y >= mapData[GameLogic.player.mapLevel].mapSize.y))

        && !(targetMoveLocation.x >= 0 && targetMoveLocation.y >= 0
        && targetMoveLocation.x < mapData[GameLogic.player.mapLevel].mapTiles.Count && targetMoveLocation.y < mapData[GameLogic.player.mapLevel].mapTiles[targetMoveLocation.x].Count
        && (!mapData[GameLogic.player.mapLevel].mapTiles[targetMoveLocation.x][targetMoveLocation.y].canPass || mapData[GameLogic.player.mapLevel].mapTiles[targetMoveLocation.x][targetMoveLocation.y].currentNPC != null))) {
            GameLogic.player.moveTimer = 0.0f;
            GameLogic.player.targetMoveDirection = targetMoveDirection;
            movementStartPosition = TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.localPosition;

            // Update Door Tiles (Open Door) //
            if(targetMoveLocation.x >= 0 && targetMoveLocation.x < mapData[GameLogic.player.mapLevel].mapTiles.Count
            && targetMoveLocation.y >= 0 && targetMoveLocation.y < mapData[GameLogic.player.mapLevel].mapTiles[targetMoveLocation.x].Count) {
                Tile targetTile = mapData[GameLogic.player.mapLevel].mapTiles[targetMoveLocation.x][targetMoveLocation.y];
            
                if(!targetTile.isDoor.Equals("")) {
                    TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetTile(new Vector3Int(targetTile.coordinates.x, targetTile.coordinates.y, 0), Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/" + targetTile.isDoor)); // Door Botttom
                    if(targetMoveLocation.x < mapData[GameLogic.player.mapLevel].mapTiles.Count
                    && targetMoveLocation.y + 1 < mapData[GameLogic.player.mapLevel].mapTiles[targetMoveLocation.x].Count) {
                        Tile targetTopTile = mapData[GameLogic.player.mapLevel].mapTiles[targetMoveLocation.x][targetMoveLocation.y + 1];
                        TilemapController.TILEMAP_BACKGROUND_2.GetComponent<Tilemap>().SetTile(new Vector3Int(targetTopTile.coordinates.x, targetTopTile.coordinates.y, 0), Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/" + targetTopTile.isDoor)); // Door Top
                    }
                }
            }
        }

        // Set Facing Direction //
        GameLogic.player.facingDirection = facingDirection;
        if(facingDirection.Equals("Left") && !TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.Find("Image").GetComponent<SpriteRenderer>().flipX)
            TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.Find("Image").GetComponent<SpriteRenderer>().flipX = true;
        else if(facingDirection.Equals("Right") && TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.Find("Image").GetComponent<SpriteRenderer>().flipX)
            TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.Find("Image").GetComponent<SpriteRenderer>().flipX = false;
    }

    void UpdateMovePlayer()
    {
        GameLogic.player.moveTimer += Time.deltaTime * GameLogic.player.moveSpeed;
        if(GameLogic.player.moveTimer >= 1.0) GameLogic.player.moveTimer = 1.0f;

        // Move Player Sprite //
        TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.localPosition = Vector2.Lerp(movementStartPosition, movementStartPosition + GameLogic.player.targetMoveDirection, GameLogic.player.moveTimer);

        // Finish Movement Animation //
        if(GameLogic.player.moveTimer == 1.0) {
            movementStartPosition = new Vector2(0, 0);

            // Move To Edge Of Town //
            Vector2 targetMoveCoordinates = GameLogic.player.currentCoordinates + GameLogic.player.targetMoveDirection;
            if(mapData[GameLogic.player.mapLevel].isTown
            && (targetMoveCoordinates.x < 0 || targetMoveCoordinates.x >= mapData[GameLogic.player.mapLevel].mapSize.x
            || targetMoveCoordinates.y < 0 || targetMoveCoordinates.y >= mapData[GameLogic.player.mapLevel].mapSize.y)) {
                GameLogic.player.targetMoveDirection = new Vector2Int(0, 0);
                InitiateChangePlayerMapLevel("Overworld", GameLogic.player.previousOverworldCoordinates);
            }

            else {
                GameLogic.player.currentCoordinates += GameLogic.player.targetMoveDirection;
                GameLogic.player.targetMoveDirection = new Vector2Int(0, 0);

                // Move To Different Map Level //
                Tile targetTile = mapData[GameLogic.player.mapLevel].mapTiles[GameLogic.player.currentCoordinates.x][GameLogic.player.currentCoordinates.y];
                if(!targetTile.teleportToMapLevel.Equals("")
                && mapData.ContainsKey(targetTile.teleportToMapLevel)) {
                    if(mapData[GameLogic.player.mapLevel].isInside)
                        InitiateChangePlayerMapLevel(targetTile.teleportToMapLevel, GameLogic.player.previousTownCoordinates);
                    else
                        InitiateChangePlayerMapLevel(targetTile.teleportToMapLevel, targetTile.teleportToMapLevelCoordinates);
                }

                // Normal Movement //
                else {
                    if(mapData[GameLogic.player.mapLevel].isOverworld) {
                        GameLogic.player.previousOverworldCoordinates = GameLogic.player.currentCoordinates;

                        if(!DebugUtilities.disableRandomEncounters) {
                            encounterRate = Random.Range(5, 10);
                            if(Random.Range(0, encounterRate) == 0)
                                processOverworldEvent = "Initiate Battle";
                        }
                    }

                    else if(mapData[GameLogic.player.mapLevel].isTown) {
                        GameLogic.player.previousTownCoordinates = GameLogic.player.currentCoordinates;
                    }
                }
            }
        }

        CenterMapOnPlayer();
    }

    static void InitiateChangePlayerMapLevel(string mapLevel, Vector2Int targetCoordinates)
    {
        Map.initLevel = mapLevel;
        Map.playerInitCoordinates = targetCoordinates;
        Map.initPhase = 0;

        OverworldInput.targetInputMoveDirections.Clear();

        UI.Instance.RandomizeScreenTransition();
        UI.SCREEN_EFFECT_RECT.GetComponent<FX_ScreenWipe>().CloseScreen();
    }

    void UpdateChangePlayerMapLevel()
    {
        if(Map.initPhase == 0 && UI.SCREEN_EFFECT_RECT.GetComponent<Image>().material.GetFloat("_Progress") <= 0.0) {
            Map.initPhase = 1;
            Map.initPauseTimer = Map.initPauseTimerDefault;

            GameLogic.player.mapLevel = Map.initLevel;
            GameLogic.player.currentCoordinates = Map.playerInitCoordinates;

            OverworldUI.LoadTilemap(mapData[GameLogic.player.mapLevel]);
            CenterMapOnPlayer();
        }
        else if(Map.initPhase == 1 && Map.initPauseTimer > 0.0) {
            Map.initPauseTimer -= Time.deltaTime;
            if(Map.initPauseTimer <= 0.0) {
                Map.initPhase = 2;
                UI.SCREEN_EFFECT_RECT.GetComponent<FX_ScreenWipe>().OpenScreen();
            }
        }
        else if(Map.initPhase == 2 && UI.SCREEN_EFFECT_RECT.GetComponent<Image>().material.GetFloat("_Progress") >= 1.0) {
            Map.initPhase = -1;
            Map.initLevel = "";
        }
    }

    public static void CenterMapOnPlayer()
    {
        if(mapData[GameLogic.player.mapLevel].isOverworld) TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.Find("Image").localPosition = new Vector3(0.50f, 0.50f, 0.0f);
        else TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.Find("Image").localPosition = new Vector3(0.50f, 1.0f, 0.0f);

        Vector3 gridScale = TilemapController.Instance.transform.Find("Grid").localScale;

        Vector3 cameraPosition = new Vector3(0.0f, 0.0f, -10.0f);
        cameraPosition.x = (TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.localPosition.x - centerCellPosition.x) * gridScale.x;
        cameraPosition.y = (TilemapController.OVERWORLD_SCREEN_PLAYER_SPRITE.transform.localPosition.y - centerCellPosition.y) * gridScale.y;
        
        // Do Not Let Camera Scroll Past Map Edge //
        if(true) {
            if(mapData[GameLogic.player.mapLevel].mapSize.x < 11)
                cameraPosition.x = (((mapData[GameLogic.player.mapLevel].mapSize.x + 1) / 2) - 1) * gridScale.x;
            else if(cameraPosition.x < 5 * gridScale.x)
                cameraPosition.x = 5 * gridScale.x;
            else if(cameraPosition.x >= (mapData[GameLogic.player.mapLevel].mapSize.x - 6) * gridScale.x)
                cameraPosition.x = (mapData[GameLogic.player.mapLevel].mapSize.x - 6) * gridScale.x;
        
            if(mapData[GameLogic.player.mapLevel].mapSize.y < 11)
                cameraPosition.y = (((mapData[GameLogic.player.mapLevel].mapSize.y + 1) / 2) - 1) * gridScale.y;
            else if(cameraPosition.y < 5 * gridScale.y)
                cameraPosition.y = 5 * gridScale.y;
            else if(cameraPosition.y >= (mapData[GameLogic.player.mapLevel].mapSize.y - 6) * gridScale.y)
                cameraPosition.y = (mapData[GameLogic.player.mapLevel].mapSize.y - 6) * gridScale.y;
        }
        
        Camera.main.transform.localPosition = cameraPosition;

        // Minimap Camera //
        Vector3 minimapCameraOffset = new Vector3(((15 - GameLogic.player.currentCoordinates.x) * gridScale.x) + (-GameLogic.player.targetMoveDirection.x * GameLogic.player.moveTimer * gridScale.x), ((15 - GameLogic.player.currentCoordinates.y) * gridScale.y) + (-GameLogic.player.targetMoveDirection.y * GameLogic.player.moveTimer * gridScale.y), 0);

        if(minimapCameraOffset.x / gridScale.x > 0) minimapCameraOffset.x = 0.0f;
        else if(minimapCameraOffset.x / gridScale.x < -(mapData[GameLogic.player.mapLevel].mapTiles.Count - 32)) minimapCameraOffset.x = -(mapData[GameLogic.player.mapLevel].mapTiles.Count - 32) * gridScale.x;
        if(minimapCameraOffset.y / gridScale.y > 0) minimapCameraOffset.y = 0.0f;
        else if(minimapCameraOffset.y / gridScale.y < -(mapData[GameLogic.player.mapLevel].mapTiles[0].Count - 32)) minimapCameraOffset.y = -(mapData[GameLogic.player.mapLevel].mapTiles[0].Count - 32) * gridScale.y;

        MinimapController.minimapCamera.transform.localPosition = MinimapController.defaultCameraPosition - minimapCameraOffset;
    }

    void InitiateMenuLevelChange()
    {
        string previousInputLevel = OverworldInput.currentMenuInputLevel;
        OverworldInput.currentMenuInputLevel = OverworldInput.processOverworldMenuInput;
        OverworldInput.processOverworldMenuInput = "";
        OverworldInput.currentInput = "";

        // Return To Overworld Screen From Previous Screen //
        if(OverworldInput.currentMenuInputLevel.Equals("Overworld")) {
            if(OverworldTertiaryMenu.Instance.gameObject.activeInHierarchy)
                OverworldTertiaryMenu.Instance.gameObject.SetActive(false);

            if(previousInputLevel.Equals("Items")) {
                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(false);
                OverworldAreaMenu.Instance.ResizeMenu(OverworldUI.OVERWORLD_AREA_MENU_SIZE, OverworldUI.OVERWORLD_AREA_MENU_LOCATION, false);
            }
            else if(previousInputLevel.Equals("Equip")) {
                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(false);
                OverworldAreaMenu.Instance.ResizeMenu(OverworldUI.OVERWORLD_AREA_MENU_SIZE, OverworldUI.OVERWORLD_AREA_MENU_LOCATION, false);
            }
            else if(previousInputLevel.Equals("Cards")) {
                startMenuLevelChange = true;
            }
            else if(previousInputLevel.Equals("Magic")) {
                startMenuLevelChange = true;
            }
            else if(previousInputLevel.Equals("Runes")) {
                foreach(Transform runeSlotTransform in OverworldUI.EQUIPPED_RUNES.transform)
                    GameObject.Destroy(runeSlotTransform.gameObject);

                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(false);
                OverworldAreaMenu.Instance.ResizeMenu(OverworldUI.OVERWORLD_AREA_MENU_SIZE, OverworldUI.OVERWORLD_AREA_MENU_LOCATION, false);
            }
            else if(previousInputLevel.Equals("Skills")) {
                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(false);
                OverworldAreaMenu.Instance.ResizeMenu(OverworldUI.OVERWORLD_AREA_MENU_SIZE, OverworldUI.OVERWORLD_AREA_MENU_LOCATION, false);
            }
            else if(previousInputLevel.Equals("Status")) {
                startMenuLevelChange = true;
            }
            else if(previousInputLevel.Equals("Config")) {
                startMenuLevelChange = true;
            }
        }

        // Items Screen //
        else if(OverworldInput.currentMenuInputLevel.Equals("Items")) {
            OverworldInput.itemMenuIndex = 0;

            TilemapController.Instance.gameObject.SetActive(false);
            OverworldAreaMenu.Instance.ResizeMenu(new Vector2(OverworldUI.OVERWORLD_AREA_MENU_SIZE.x, OverworldUI.OVERWORLD_AREA_MENU_SIZE.y - 290.0f), OverworldUI.OVERWORLD_AREA_MENU_LOCATION, false);
        }
        
        // Equip Screen //
        else if(OverworldInput.currentMenuInputLevel.Equals("Equip")) {
            OverworldInput.equipMenuSelectionIndex = 0;
            OverworldInput.equipMenuItemIndex = 0;

            OverworldAreaMenu.Instance.ResizeMenu(new Vector2(OverworldUI.OVERWORLD_AREA_MENU_SIZE.x, OverworldUI.OVERWORLD_AREA_MENU_SIZE.y - 685.0f), OverworldUI.OVERWORLD_AREA_MENU_LOCATION, false);

            OverworldTertiaryMenu.Instance.SetBorderSize(OverworldUI.OVERWORLD_TERTIARY_EQUIP_SIZE);
            OverworldTertiaryMenu.Instance.MoveMenu(new Vector2(OverworldUI.OVERWORLD_AREA_MENU_LOCATION.x, OverworldUI.OVERWORLD_AREA_MENU_LOCATION.y + 230.0f), true);

            TilemapController.Instance.gameObject.SetActive(false);
        }

        // Cards Screen //
        else if(OverworldInput.currentMenuInputLevel.Equals("Cards")) {
            TilemapController.Instance.gameObject.SetActive(false);
        }

        // Magic Screen //
        else if (OverworldInput.currentMenuInputLevel.Equals("Magic")) {
            TilemapController.Instance.gameObject.SetActive(false);
        }

        // Skills Screen //
        else if (OverworldInput.currentMenuInputLevel.Equals("Skills")) {
            OverworldInput.skillMenuIndex = 0;

            TilemapController.Instance.gameObject.SetActive(false);
            OverworldAreaMenu.Instance.ResizeMenu(new Vector2(OverworldUI.OVERWORLD_AREA_MENU_SIZE.x, OverworldUI.OVERWORLD_AREA_MENU_SIZE.y - 290.0f), OverworldUI.OVERWORLD_AREA_MENU_LOCATION, false);
        }

        // Runes Screen //
        else if (OverworldInput.currentMenuInputLevel.Equals("Runes")) {
            TilemapController.Instance.gameObject.SetActive(false);

            OverworldAreaMenu.Instance.ResizeMenu(new Vector2(OverworldUI.OVERWORLD_AREA_MENU_SIZE.x, OverworldUI.OVERWORLD_AREA_MENU_SIZE.y - 740.0f), OverworldUI.OVERWORLD_AREA_MENU_LOCATION, false);

            OverworldTertiaryMenu.Instance.SetBorderSize(OverworldUI.OVERWORLD_TERTIARY_EQUIP_SIZE);
            OverworldTertiaryMenu.Instance.MoveMenu(new Vector2(OverworldUI.OVERWORLD_AREA_MENU_LOCATION.x, OverworldUI.OVERWORLD_AREA_MENU_LOCATION.y + 285.0f), true);
        }

        // Status Screen //
        else if (OverworldInput.currentMenuInputLevel.Equals("Status")) {
            TilemapController.Instance.gameObject.SetActive(false);
        }

        // Config Screen //
        else if (OverworldInput.currentMenuInputLevel.Equals("Config")) {
            TilemapController.Instance.gameObject.SetActive(false);
        }

        // Quit Logic //
        else if (OverworldInput.currentMenuInputLevel.Equals("Quit")) {
#if UNITY_STANDALONE
            Application.Quit();
#endif
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        else
            OverworldInput.currentMenuInputLevel = "Overworld";
    }

    void StartMenuLevelChange()
    {
        // Occurs After OverworldAreaMenu & OverworldInputMenu Finishes Opening OR If startMenuLevelChange == true //

        // Menu Just Finished Opening //
        if(OverworldInput.currentMenuInputLevel.Equals("Overworld")) {
            OverworldInput.targetGradientControllerList.Clear();

            // Open Shop Screen //
            if(currentActiveShop != null)
                OverworldUI.LoadShopScreen();

            // Default Overworld Screen //
            else {
                TilemapController.Instance.gameObject.SetActive(true);

                if(currentActiveDialogue != null) {
                    MessageMenu.Instance.gameObject.SetActive(true);

                    currentActiveDialogue.currentDialogueLevel = "Shop Closed";
                    currentActiveDialogue.currentDialogueIndex = -1;
                    currentActiveDialogue.SetNextMessage();
                }
            }
        }

        else if(OverworldInput.currentMenuInputLevel.Equals("Items")) {
            OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(true);
            OverworldTertiaryMenu.headerText.SetActive(true);
            OverworldTertiaryMenu.bodyText.SetActive(true);

            OverworldAreaMenu.Instance.LoadItemMenuData();
        }

        else if(OverworldInput.currentMenuInputLevel.Equals("Equip")) {
            OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(true);
            OverworldTertiaryMenu.headerText.SetActive(false);
            OverworldTertiaryMenu.bodyText.SetActive(false);

            OverworldAreaMenu.Instance.GetEquipMenuItemList();
            OverworldAreaMenu.Instance.LoadEquipMenuData();

            OverworldTertiaryMenu.Instance.gameObject.SetActive(true);
        }

        else if(OverworldInput.currentMenuInputLevel.Equals("Skills")) {
            OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(true);
            OverworldTertiaryMenu.headerText.SetActive(false);
            OverworldTertiaryMenu.bodyText.SetActive(false);

            OverworldAreaMenu.Instance.LoadSkillsMenuData();
        }

        else if(OverworldInput.currentMenuInputLevel.Equals("Runes")) {
            OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(true);
            OverworldTertiaryMenu.headerText.SetActive(false);
            OverworldTertiaryMenu.bodyText.SetActive(false);

            OverworldAreaMenu.Instance.InitializeRunesMenuRuneList();
            OverworldAreaMenu.Instance.LoadRunesMenuData(true, true);

            OverworldTertiaryMenu.Instance.gameObject.SetActive(true);
        }

        startMenuLevelChange = false;
    }

    void InitiateOverworldEvent()
    {
        string targetEvent = processOverworldEvent;
        processOverworldEvent = "";

        if(targetEvent.Equals("Initiate Battle")) {
            GameLogic.InitiateBattle();
        }
    }
}
