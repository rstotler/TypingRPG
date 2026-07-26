using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Map
{
    public static string initLevel = "";
    public static Vector2Int playerInitCoordinates;
    public static int initPhase = -1;
    public static float initPauseTimer = 0.0f;
    public static float initPauseTimerDefault = 0.60f;

    public string level = "";
    public Vector2Int mapSize;

    public bool isOverworld = false;
    public bool isTown = false;
    public bool isInside = false;

    public Color grassMainColor = new Color(0.70f, 0.90f, 0.40f);
    public Color grassAccentColor = new Color(0.35f, 0.55f, 0.30f);
    public Color pathMainColor = new Color(0.50f, 0.33f, 0.25f);
    public Color pathAccentColor = new Color(0.35f, 0.20f, 0.125f);
    public static Color windowColor = new Color(0.60f, 0.45f, 0.35f);

    public List<List<Tile>> mapTiles = new List<List<Tile>>();
    public List<NPCLoadData> npcStartList = null;
    public List<HouseInitData> houseStartList = null;
    public List<TilemapObject> objectStartList = null;

    public Map(string mapLevel, Vector2Int mapSize)
    {
        level = mapLevel;
        this.mapSize = mapSize;

        for(int x = 0; x < mapSize.x; x++) {
            mapTiles.Add(new List<Tile>());
            for(int y = 0; y < mapSize.y; y++)
                mapTiles[x].Add(new Tile(new Vector2Int(x, y)));
        }
    }

    public static void CreateOverworldMapData(string mapLevel, Vector2Int mapSize)
    {
        Map newMap = new Map(mapLevel, mapSize);
        newMap.isOverworld = true;

        for(int x = 0; x < mapSize.x; x++) {
            for(int y = 0; y < mapSize.y; y++) {
                bool canPass = true;
                string teleportToMapLevel = "";
                Vector2Int teleportToMapLevelCoordinates = new Vector2Int(-1, -1);

                string groundType = "Grass";
                if(x == 0 && y == 0) groundType = "Grass";
                else if(x == 4 && y == 4) {
                    groundType = "Town";
                    teleportToMapLevel = "Debug Town";
                    teleportToMapLevelCoordinates = new Vector2Int(0, 0);
                }
                else if(Random.Range(0, 4) == 0) groundType = "Tree1";
                else if(Random.Range(0, 4) == 0) groundType = "Tree2";
                else if(Random.Range(0, 4) == 0) {
                    groundType = "Mountain";
                    canPass = false;
                }

                newMap.mapTiles[x][y].groundType = groundType;
                newMap.mapTiles[x][y].canPass = canPass;
                newMap.mapTiles[x][y].teleportToMapLevel = teleportToMapLevel;
                newMap.mapTiles[x][y].teleportToMapLevelCoordinates = teleportToMapLevelCoordinates;
            }
        }

        OverworldLogic.mapData[mapLevel] = newMap;
    }

    public static void CreateTownMapData(string mapLevel, Vector2Int mapSize)
    {
        Map newMap = new Map(mapLevel, new Vector2Int(mapSize.x * 32, mapSize.y * 32));
        newMap.isTown = true;

        // Initialize Map Tile Data //
        List<Dictionary<string, int>> connectingTileData = GetTownTemplateConnectingTileData();
        Texture2D templateTilesheet = Resources.Load<Texture2D>("Images/UI/Tilesets/Tiles/TownTemplate/TownTemplate");
        Vector2Int templateSize = new Vector2Int(templateTilesheet.width / 32, templateTilesheet.height / 32);
        
        int currentTemplateTileX = Random.Range(0, templateSize.x);
        int currentTemplateTileY = Random.Range(0, templateSize.y);
        Dictionary<string, int> currentTileData = connectingTileData[(currentTemplateTileY * templateSize.x) + currentTemplateTileX];
        Dictionary<string, int> southTileData = null;
        List<Vector2Int> useOnlyOnceList = new List<Vector2Int>() { new Vector2Int(2, 0), new Vector2Int(3, 0), new Vector2Int(4, 0) };
        List<Vector2Int> usedTemplateTileList = new List<Vector2Int>();
        int blankTileIndex = Random.Range(1, mapSize.x * mapSize.y);

        List<HouseInitData> houseData = new List<HouseInitData>();
        List<HouseInitData> extraRoomData = new List<HouseInitData>();
        List<HouseInitData> objectAreaDataList = new List<HouseInitData>();
        List<int> directionModList = new List<int>() { mapSize.x, 1, -mapSize.x, -1 }; // Up, Right, Down, Left
        
        // Assign Map Tile Data & Get House Data //
        for(int templateTileY = 0; templateTileY < mapSize.y; templateTileY++) {
            for(int templateTileX = 0; templateTileX < mapSize.x; templateTileX++) {
                HouseInitData[] templateHouseData = new HouseInitData[5];
                HouseInitData[] templateExtraRoomData = new HouseInitData[5];

                // Set Tile Type From Template Texture //
                for(int tileY = 0; tileY < 32; tileY++) {
                    for(int tileX = 0; tileX < 32; tileX++) {
                        Vector2Int pixelCoordinates = new Vector2Int((currentTemplateTileX * 32) + tileX, (currentTemplateTileY * 32) + tileY);
                        Color32 pixelColor = templateTilesheet.GetPixel(pixelCoordinates.x, pixelCoordinates.y);
                        
                        string groundType = "Grass";
                        if(currentTemplateTileX != -1 && currentTemplateTileY != -1) {
                            
                            // Path Tiles //
                            if((pixelColor.r == 64 && pixelColor.g == 38 && pixelColor.b == 13)
                            || ((pixelColor.r == 37 || pixelColor.r == 34 || pixelColor.r == 32 || pixelColor.r == 29) && pixelColor.g == 22 && pixelColor.b == 8))
                                groundType = "Path";

                            // Extra Room Tiles //
                            else if(pixelColor.r >= 100 && pixelColor.r < 104 && pixelColor.g == 13 && pixelColor.b == 13) {
                                int extraRoomIndex = -1;
                                if(pixelColor.r == 100) extraRoomIndex = 0;
                                else if(pixelColor.r == 101) extraRoomIndex = 1;
                                else if(pixelColor.r == 102) extraRoomIndex = 2;
                                else if(pixelColor.r == 103) extraRoomIndex = 3;

                                if(extraRoomIndex != -1) {
                                    if(templateExtraRoomData[extraRoomIndex] == null) templateExtraRoomData[extraRoomIndex] = new HouseInitData();
                                    templateExtraRoomData[extraRoomIndex].UpdateRoomData(new Vector2Int((templateTileX * 32) + tileX, (templateTileY * 32) + tileY), false);
                                }
                            }

                            // House Tiles //
                            else if(pixelColor.g == 13 && pixelColor.b == 13) {
                                int houseIndex = -1;
                                bool isBackRoom = false;
                                if(pixelColor.r == 141) houseIndex = 0;
                                else if(pixelColor.r == 143) houseIndex = 1;
                                else if(pixelColor.r == 145) houseIndex = 2;
                                else if(pixelColor.r == 147) houseIndex = 3;
                                else if(pixelColor.r == 149) houseIndex = 4;
                                else if(pixelColor.r == 121) { houseIndex = 0; isBackRoom = true; }
                                else if(pixelColor.r == 123) { houseIndex = 1; isBackRoom = true; }
                                else if(pixelColor.r == 125) { houseIndex = 2; isBackRoom = true; }
                                else if(pixelColor.r == 127) { houseIndex = 3; isBackRoom = true; }
                                else if(pixelColor.r == 129) { houseIndex = 4; isBackRoom = true; }

                                if(houseIndex != -1) {
                                    if(templateHouseData[houseIndex] == null) templateHouseData[houseIndex] = new HouseInitData();
                                    templateHouseData[houseIndex].UpdateRoomData(new Vector2Int((templateTileX * 32) + tileX, (templateTileY * 32) + tileY), isBackRoom);
                                }
                            }
                        }

                        // Set Map Data //
                        Vector2Int targetPosition = new Vector2Int((templateTileX * 32) + tileX, (templateTileY * 32) + tileY);
                        newMap.mapTiles[targetPosition.x][targetPosition.y].groundType = groundType;
                        newMap.mapTiles[targetPosition.x][targetPosition.y].canPass = true;
                        newMap.mapTiles[targetPosition.x][targetPosition.y].teleportToMapLevel = "";
                        newMap.mapTiles[targetPosition.x][targetPosition.y].teleportToMapLevelCoordinates = new Vector2Int(-1, -1);
                    }
                }
                for(int i = 0; i < templateHouseData.Length; i++) {
                    if(templateHouseData[i] != null)
                        houseData.Insert(0, templateHouseData[i]);
                    if(templateExtraRoomData[i] != null) {
                        extraRoomData.Add(templateExtraRoomData[i]);
                        objectAreaDataList.Add(templateExtraRoomData[i]);
                    }
                }

                // Get Next Template Tile //
                if(true) {
                    int currentMapTileIndex = (templateTileY * mapSize.x) + templateTileX;
                    if((templateTileY * mapSize.x) + templateTileX >= mapSize.x - 1 && usedTemplateTileList.Count > 0
                    && currentMapTileIndex - mapSize.x < usedTemplateTileList.Count) {
                        Vector2Int southTileTemplateCoordinates = usedTemplateTileList[currentMapTileIndex - (mapSize.x - 1)];
                        if(southTileTemplateCoordinates.x != -1 && southTileTemplateCoordinates.y != -1)
                            southTileData = connectingTileData[(southTileTemplateCoordinates.y * templateSize.x) + southTileTemplateCoordinates.x];
                    }
                    usedTemplateTileList.Add(new Vector2Int(currentTemplateTileX, currentTemplateTileY));

                    List<Vector2Int> compatibleTiles = new List<Vector2Int>();
                    for(int i = 0; i < connectingTileData.Count; i++) {
                        Vector2Int currentIndexCoordinates = new Vector2Int(i % templateSize.x, i / templateSize.x);

                        if(!(templateTileX < mapSize.x - 1 && (connectingTileData[i]["West"] != currentTileData["East"]))
                        && !(southTileData != null && (connectingTileData[i]["South"] != southTileData["North"]))
                        && !(useOnlyOnceList.Contains(currentIndexCoordinates) && usedTemplateTileList.Contains(currentIndexCoordinates)))
                            compatibleTiles.Add(new Vector2Int(i % templateSize.x, i / templateSize.x));
                    }

                    Vector2Int randomTemplateCoordinates = new Vector2Int(Random.Range(0, templateSize.x), Random.Range(0, templateSize.y));
                    if(compatibleTiles.Count == 0 || currentMapTileIndex + 1 == blankTileIndex) {
                        currentTemplateTileX = -1;
                        currentTemplateTileY = -1;
                    }
                    else {
                        randomTemplateCoordinates = compatibleTiles[Random.Range(0, compatibleTiles.Count - 1)];
                        currentTemplateTileX = randomTemplateCoordinates.x;
                        currentTemplateTileY = randomTemplateCoordinates.y;
                        currentTileData = connectingTileData[(currentTemplateTileY * templateSize.y) + currentTemplateTileX];
                    }
                }
            }
        }

        // Combine Extra Room Data With Rooms Without Backrooms //
        foreach(HouseInitData extraRoomInitData in extraRoomData) {
            foreach(HouseInitData houseInitData in houseData) {
                if(houseInitData.backRoomCoordinates.x == -1
                && houseInitData.size.y <= extraRoomInitData.size.y
                && houseInitData.coordinates.y >= extraRoomInitData.coordinates.y
                && houseInitData.coordinates.y + houseInitData.size.y <= extraRoomInitData.coordinates.y + extraRoomInitData.size.y) {
                    for(int i = 0; i < houseInitData.size.y; i++) {
                        Vector2Int targetRightPixel = new Vector2Int(houseInitData.coordinates.x + houseInitData.size.x, houseInitData.coordinates.y + i);
                        Vector2Int targetLeftPixel = new Vector2Int(houseInitData.coordinates.x - 1, houseInitData.coordinates.y + i);

                        if(extraRoomInitData.ContainsPoint(targetRightPixel)) {
                            houseInitData.UpdateWidth(extraRoomInitData, "Right");
                            break;
                        }
                        else if(extraRoomInitData.ContainsPoint(targetLeftPixel)) {
                            houseInitData.UpdateWidth(extraRoomInitData, "Left");
                            break;
                        }
                    }
                }
            }
        }

        // Combine Adjascent Houses Of Same Y Size (And Delete Bottom Houses On Certain Tiles) //
        List<HouseInitData> deleteHouseList = new List<HouseInitData>();
        foreach(HouseInitData targetHouseInitData in houseData) {
            foreach(HouseInitData comparisonHouseInitData in houseData) {
                if(!deleteHouseList.Contains(targetHouseInitData) && !deleteHouseList.Contains(comparisonHouseInitData) && targetHouseInitData.backRoomCoordinates.x == -1
                && comparisonHouseInitData.backRoomCoordinates.x == -1 && targetHouseInitData != comparisonHouseInitData
                && targetHouseInitData.size.y == comparisonHouseInitData.size.y && targetHouseInitData.coordinates.y == comparisonHouseInitData.coordinates.y) {
                    Vector2Int targetRightPixel = new Vector2Int(targetHouseInitData.coordinates.x + targetHouseInitData.size.x, targetHouseInitData.coordinates.y);
                    Vector2Int targetLeftPixel = new Vector2Int(targetHouseInitData.coordinates.x - 1, targetHouseInitData.coordinates.y);

                    if(comparisonHouseInitData.ContainsPoint(targetRightPixel)) {
                        targetHouseInitData.UpdateWidth(comparisonHouseInitData, "Right");
                        deleteHouseList.Add(comparisonHouseInitData);
                    }
                    else if(comparisonHouseInitData.ContainsPoint(targetLeftPixel)) {
                        targetHouseInitData.UpdateWidth(comparisonHouseInitData, "Left");
                        deleteHouseList.Add(comparisonHouseInitData);
                    }
                }
            }
            if(targetHouseInitData.coordinates.y < 4)
                deleteHouseList.Add(targetHouseInitData);
        }
        foreach(HouseInitData deleteHouseData in deleteHouseList) {
            houseData.Remove(deleteHouseData);
            objectAreaDataList.Add(deleteHouseData);
        }

        // Create Gap Around Houses On Edge Of Map //
        foreach(HouseInitData houseInitData in houseData) {
            if(houseInitData.coordinates.x == 0) {
                houseInitData.coordinates.x = 1;
                houseInitData.size.x -= 1;
            }
            if(houseInitData.coordinates.x + houseInitData.size.x >= (mapSize.x * 32) - 1)
                houseInitData.size.x = (mapSize.x * 32) - houseInitData.coordinates.x - 1;
            if(houseInitData.coordinates.y == 0) {
                houseInitData.coordinates.y = 1;
                houseInitData.size.y = (mapSize.y * 32) - houseInitData.coordinates.y - 1;
            }
            if(houseInitData.coordinates.y + houseInitData.size.y == (mapSize.y * 32) - 1)
                houseInitData.size.y -= 1;
        }

        // Slice House Areas //
        SortedDictionary<int, List<HouseInitData>> newHouseList = new SortedDictionary<int, List<HouseInitData>>();
        foreach(HouseInitData houseInitData in houseData) {
            if(houseInitData.backRoomCoordinates.x == -1 && Random.Range(0, 3) == 0) {
                
                // Long House Area //
                if((houseInitData.size.x + 0.0f) / houseInitData.size.y >= 1.25 && houseInitData.size.x >= 9) {
                    int newHouseCount = 2;
                    if(houseInitData.size.x >= 14 && houseInitData.size.x < 19) newHouseCount = 3;
                    else if(houseInitData.size.x >= 22) newHouseCount = 4;
                    if(newHouseCount > 2 && Random.Range(0, 2) == 0) newHouseCount -= 1;

                    int remainingAreaSize = houseInitData.size.x;
                    int newHouseXPosition = houseInitData.coordinates.x;

                    for(int i = 0; i < newHouseCount; i++) {
                        HouseInitData newHouseData = new HouseInitData();
                        int newHouseWidth = remainingAreaSize - (5 * (newHouseCount - (i + 1)));
                        if(newHouseWidth >= 6) newHouseWidth = (int) (newHouseWidth * Random.Range(0.80f, 1.0f));
                        if(newHouseWidth < 5) newHouseWidth = 5;
                        if(i == newHouseCount - 1) newHouseWidth = remainingAreaSize;
                        if(i > 0) { newHouseXPosition += 1; newHouseWidth -= 1; }

                        int newHouseHeight = houseInitData.size.y;
                        if(newHouseHeight > newHouseWidth) newHouseHeight = (int) (newHouseWidth * Random.Range(0.80f, 1.0f));
                        newHouseData.size = new Vector2Int(newHouseWidth, newHouseHeight);
                        newHouseData.coordinates = new Vector2Int(newHouseXPosition, houseInitData.coordinates.y);
                        if(i < newHouseCount - 1) newHouseData.size.x -= 1;

                        if(!newHouseList.ContainsKey(houseData.IndexOf(houseInitData)))
                            newHouseList.Add(houseData.IndexOf(houseInitData), new List<HouseInitData>());
                        newHouseList[houseData.IndexOf(houseInitData)].Add(newHouseData);

                        remainingAreaSize -= newHouseWidth;
                        if(i > 0) remainingAreaSize -= 1;
                        newHouseXPosition += newHouseWidth;
                    }

                    // Random Chance To Remove A House For Space //
                    if(newHouseCount > 2 && (newHouseList[houseData.IndexOf(houseInitData)][1].size.x <= 3 || Random.Range(0, 2) == 0))
                        newHouseList[houseData.IndexOf(houseInitData)].RemoveAt(1);
                }

                // Tall House Area //
                else if((houseInitData.size.y + 0.0f) / houseInitData.size.x >= 1.25 && houseInitData.size.y >= 10) {
                    HouseInitData bottomHouseData = new HouseInitData();
                    bottomHouseData.coordinates = new Vector2Int(houseInitData.coordinates.x, houseInitData.coordinates.y);
                    int bottomHouseHeight = (houseInitData.size.y / 2) - 2;
                    bottomHouseData.size = new Vector2Int(houseInitData.size.x, bottomHouseHeight);

                    HouseInitData topHouseData = new HouseInitData();
                    topHouseData.size = new Vector2Int(houseInitData.size.x, houseInitData.size.y - bottomHouseHeight - 4);
                    topHouseData.coordinates = new Vector2Int(houseInitData.coordinates.x, houseInitData.coordinates.y + houseInitData.size.y - topHouseData.size.y);

                    newHouseList.Add(houseData.IndexOf(houseInitData), new List<HouseInitData>());
                    newHouseList[houseData.IndexOf(houseInitData)].Add(bottomHouseData);
                    newHouseList[houseData.IndexOf(houseInitData)].Add(topHouseData);
                }
            }
        }
        foreach(KeyValuePair<int, List<HouseInitData>> newHouseDataDict in newHouseList.Reverse()) {
            // Add Sliced Houses & Remove Old House Data //
            for(int i = 0; i < newHouseDataDict.Value.Count; i++)
                houseData.Insert(newHouseDataDict.Key + 1 + i, newHouseDataDict.Value[i]);
            houseData.RemoveAt(newHouseDataDict.Key);
        }

        // Create Gap Between Houses Without A Gap //
        foreach(HouseInitData houseInitData in houseData) {
            foreach(HouseInitData comparisonHouseInitData in houseData) {
                if(houseInitData != comparisonHouseInitData && houseInitData.backRoomCoordinates.x == -1) {
                    if((comparisonHouseInitData.coordinates.y < houseInitData.coordinates.y + houseInitData.size.y && comparisonHouseInitData.coordinates.y + comparisonHouseInitData.size.y >= houseInitData.coordinates.y)
                    || (comparisonHouseInitData.coordinates.y + comparisonHouseInitData.size.y >= houseInitData.coordinates.y && comparisonHouseInitData.coordinates.y < houseInitData.coordinates.y + houseInitData.size.y)) {
                        if(comparisonHouseInitData.coordinates.x == houseInitData.coordinates.x + houseInitData.size.x)
                            houseInitData.size.x -= 2;
                        if(comparisonHouseInitData.coordinates.x + comparisonHouseInitData.size.x == houseInitData.coordinates.x) {
                            houseInitData.coordinates.x += 2;
                            houseInitData.size.x -= 2;
                        }
                    }
                }
            }
        }

        // Clean Template Tiles Edges Next To Empty Tiles //
        for(int i = 0; i < usedTemplateTileList.Count; i++) {
            Vector2Int targetMapCoordinates = new Vector2Int(i % mapSize.x, i / mapSize.x);

            // Clean Tiles Surrounding Empty Tile //
            if(usedTemplateTileList[i].x == -1 && usedTemplateTileList[i].y == -1) {
                foreach(int directionMod in directionModList) {
                    if(i + directionMod >= 0 && i + directionMod < connectingTileData.Count
                    && !(targetMapCoordinates.x == 0 && directionMod == -1)
                    && !(targetMapCoordinates.x == mapSize.x - 1 && directionMod == 1)
                    && !(targetMapCoordinates.y == 0 && directionMod == -mapSize.x)
                    && !(targetMapCoordinates.y == mapSize.y - 1 && directionMod == mapSize.x)) {
                        Vector2Int currentTemplateCoordinates = new Vector2Int((i + directionMod) % mapSize.x, (i + directionMod) / mapSize.x);
                        Vector2Int currentTemplateTileCoordinates = usedTemplateTileList[i + directionMod];
                        for(int y = 0; y < 32; y++) {
                            for(int x = 0; x < 32; x++) {
                                Color32 pixelColor = templateTilesheet.GetPixel((currentTemplateTileCoordinates.x * 32) + x, (currentTemplateTileCoordinates.y * 32) + y);
                                Vector2Int currentTileCoordinates = new Vector2Int((currentTemplateCoordinates.x * 32) + x, (currentTemplateCoordinates.y * 32) + y);

                                // North Path Color - (37, 22, 8) //
                                // East Path Color  - (34, 22, 8) //
                                // South Path Color - (32, 22, 8) //
                                // West Path Color  - (29, 22, 8) //
                                        
                                if(currentTemplateTileX != -1 && currentTemplateTileY != -1) {
                                    if((directionMod == -mapSize.x && pixelColor.r == 37 && pixelColor.g == 22 && pixelColor.b == 8)
                                    || (directionMod == -1 && pixelColor.r == 34 && pixelColor.g == 22 && pixelColor.b == 8)
                                    || (directionMod == mapSize.x && pixelColor.r == 32 && pixelColor.g == 22 && pixelColor.b == 8)
                                    || (directionMod == 1 && pixelColor.r == 29 && pixelColor.g == 22 && pixelColor.b == 8))
                                        newMap.mapTiles[currentTileCoordinates.x][currentTileCoordinates.y].groundType = "Grass";
                                }
                            }
                        }
                    }
                }
            }
        }

        // Initiate House Data //
        List<HouseInitData> finalHouseList = new List<HouseInitData>();
        foreach(HouseInitData houseInitData in houseData) {
            objectAreaDataList.Add(houseInitData);

            // House With Default Back Area //
            if(houseInitData.backRoomCoordinates.x != -1) {
                HouseInitData newHouseData = new HouseInitData();
                newHouseData.backRoomCoordinates = houseInitData.backRoomCoordinates;
                newHouseData.backRoomSize = houseInitData.backRoomSize;
                newHouseData.coordinates = houseInitData.coordinates;
                newHouseData.size = houseInitData.size;
                newHouseData.roofType = "Flat";
                finalHouseList.Add(newHouseData);
            }

            // Normal House Area //
            else if(!houseInitData.IsMansionSized() || houseInitData.size.x <= 8) {
                HouseInitData newHouseData = new HouseInitData();
                newHouseData.coordinates = houseInitData.coordinates;
                newHouseData.size = houseInitData.size;

                newHouseData.roofType = "Flat";
                if(Random.Range(0, 2) == 0) newHouseData.roofType = "Angled";
                
                if(newHouseData.roofType.Equals("Flat")) newHouseData.roofDepth = (int) Mathf.Round(newHouseData.size.y * 0.50f);
                else if(newHouseData.roofType.Equals("Angled") && newHouseData.size.x % 2 == 1) newHouseData.size.x -= 1;
                
                if(newHouseData.roofType.Equals("Angled") && newHouseData.size.y - (newHouseData.size.x / 2) < 2)
                    newHouseData.size.y = (newHouseData.size.x / 2) + 2;
                
                newHouseData.size.y -= newHouseData.roofDepth;

                if(newHouseData.size.x >= 4
                && !(newHouseData.roofType.Equals("Flat") && newHouseData.size.y < 3)
                && !(newHouseData.roofType.Equals("Angled") && newHouseData.size.y < 5))
                    finalHouseList.Add(newHouseData);
            }

            // Mansion House Area //
            else {
                bool hasTwoWings = false;
                if(houseInitData.size.x >= 18) hasTwoWings = true;

                int wingChoice = Random.Range(0, 2); // 0 - Left, 1 - Right
                if(hasTwoWings) wingChoice = 0;

                HouseInitData newHouseData = new HouseInitData();
                newHouseData.coordinates = houseInitData.coordinates;
                newHouseData.size = houseInitData.size;
                newHouseData.roofType = "Flat";
                if(Random.Range(0, 2) == 0) newHouseData.roofType = "Angled";

                int wingWidth = (newHouseData.size.x / 2) - 1;
                if(hasTwoWings) wingWidth = Random.Range(newHouseData.size.x / 5, newHouseData.size.x / 3);
                if(wingWidth > newHouseData.size.y) wingWidth = newHouseData.size.y;
                newHouseData.size.x -= wingWidth;
                if(hasTwoWings) newHouseData.size.x -= wingWidth;
                if(newHouseData.roofType.Equals("Angled") && newHouseData.size.x % 2 == 1) newHouseData.size.x -= 1;

                if(newHouseData.roofType.Equals("Flat")) {
                    newHouseData.size.y = (int) (newHouseData.size.y * 0.50f);
                    if(newHouseData.size.y < 4) newHouseData.size.y = 4;
                    newHouseData.roofDepth = (int) (newHouseData.size.y * 0.60f);
                    if(newHouseData.roofDepth < 3) newHouseData.roofDepth = 3;
                }
                else if(newHouseData.roofType.Equals("Angled"))
                    newHouseData.size.y = newHouseData.size.x;

                int wingHeight = newHouseData.size.y - 2;
                if(newHouseData.backRoomSize.x != -1) wingHeight = newHouseData.size.x / 2;
                if(wingHeight == 2) wingHeight = 3;
                int wingRoofDepth = newHouseData.roofDepth - 1;
                if(newHouseData.roofType.Equals("Angled")) {
                    wingHeight = newHouseData.size.y - (newHouseData.size.x / 2) - 1;
                    wingRoofDepth = newHouseData.size.x / 2;
                }

                if(wingHeight >= 2 && wingWidth >= 2) {
                    if(wingChoice == 0) newHouseData.leftWingSize = new Vector3Int(wingWidth, wingHeight, wingRoofDepth);
                    if(wingChoice == 1 || hasTwoWings) newHouseData.rightWingSize = new Vector3Int(wingWidth, wingHeight, wingRoofDepth);
                }
                else {
                    newHouseData.size.x += wingWidth;
                    if(hasTwoWings) newHouseData.size.x += wingWidth;
                }

                newHouseData.coordinates.y += Random.Range(0, (newHouseData.size.y / 3));

                // Add Front Section //
                if(newHouseData.roofType.Equals("Flat") && (hasTwoWings || Random.Range(0, 3) != 0)
                && newHouseData.coordinates.y > houseInitData.coordinates.y && newHouseData.size.x >= 6) {
                    newHouseData.backRoomCoordinates = newHouseData.coordinates;
                    newHouseData.backRoomSize = newHouseData.size;

                    int frontSectionYOffset = Random.Range(1, (newHouseData.coordinates.y - houseInitData.coordinates.y) + 1);
                    int frontSectionX = newHouseData.backRoomCoordinates.x + 1;
                    int frontSizeWidthMod = 0;
                    if(newHouseData.backRoomSize.x >= 8) frontSizeWidthMod = Random.Range(0, (newHouseData.backRoomSize.x - 6) + 1);
                    int frontSectionWidth = newHouseData.backRoomSize.x - 2 - frontSizeWidthMod;
                    if(frontSectionWidth % 2 == 1) frontSectionWidth -= 1;
                    if((newHouseData.backRoomCoordinates.x + newHouseData.backRoomSize.x) - (frontSectionX + frontSectionWidth) >= 2) frontSectionX += Random.Range(0, ((newHouseData.backRoomCoordinates.x + newHouseData.backRoomSize.x) - (frontSectionX + frontSectionWidth) - 1));

                    newHouseData.coordinates = new Vector2Int(frontSectionX, newHouseData.backRoomCoordinates.y - frontSectionYOffset);
                    newHouseData.size = new Vector2Int(frontSectionWidth, 0);
                }

                finalHouseList.Add(newHouseData);
            }

            // Draw House Area On Minimap (Debug) //
            if(false) {
                for(int y = 0; y < houseInitData.size.y; y++) {
                    for(int x = 0; x < houseInitData.size.x; x++) {
                        if(houseInitData.coordinates.x + x >= 0 && houseInitData.coordinates.x + x < newMap.mapTiles.Count
                        && houseInitData.coordinates.y + y >= 0 && houseInitData.coordinates.y + y < newMap.mapTiles[0].Count)
                            newMap.mapTiles[houseInitData.coordinates.x + x][houseInitData.coordinates.y + y].groundType = "Solid-3";
                    }
                }
                if(houseInitData.backRoomSize.x != -1) {
                    for(int y = 0; y < houseInitData.backRoomSize.y; y++) {
                        for(int x = 0; x < houseInitData.backRoomSize.x; x++) {
                            if(houseInitData.coordinates.x + x >= 0 && houseInitData.coordinates.x + x < newMap.mapTiles.Count
                            && houseInitData.coordinates.y + y >= 0 && houseInitData.coordinates.y + y < newMap.mapTiles[0].Count)
                                newMap.mapTiles[houseInitData.backRoomCoordinates.x + x][houseInitData.backRoomCoordinates.y + y].groundType = "Solid-3";
                        }
                    }
                }
            }
        }

        // Remove Houses Behind Bigger Houses, And Abnormally Tall Houses //
        deleteHouseList.Clear();
        foreach(HouseInitData houseInitData in finalHouseList){
            if(houseInitData.backRoomSize.x == -1 && houseInitData.size.y / houseInitData.size.x >= 2)
                deleteHouseList.Add(houseInitData);

            else {
                Vector2Int houseCoordinates = houseInitData.GetCoordinates();
                Vector2Int houseSize = houseInitData.GetSize();

                foreach(HouseInitData comparisonHouseInitData in finalHouseList) {
                    if(houseInitData != comparisonHouseInitData && !deleteHouseList.Contains(comparisonHouseInitData)) {
                        Vector2Int comparisonCoordinates = comparisonHouseInitData.GetCoordinates();
                        Vector2Int comparisonSize = comparisonHouseInitData.GetSize();

                        if(((houseCoordinates.x >= comparisonCoordinates.x && houseCoordinates.x < comparisonCoordinates.x + comparisonSize.x) || (houseCoordinates.x + houseSize.x >= comparisonCoordinates.x && houseCoordinates.x + houseSize.x < comparisonCoordinates.x + comparisonSize.x) || (houseCoordinates.x + (houseSize.x / 2) >= comparisonCoordinates.x && houseCoordinates.x + (houseSize.x / 2) < comparisonCoordinates.x + comparisonSize.x))
                        && houseCoordinates.y >= comparisonCoordinates.y && houseCoordinates.y < comparisonCoordinates.y + comparisonSize.y + comparisonHouseInitData.GetRoofDepth() - 1)
                            deleteHouseList.Add(houseInitData);
                    }
                }
            }
        }
        foreach(HouseInitData deleteHouseData in deleteHouseList)
            finalHouseList.Remove(deleteHouseData);

        // Create Houses On Map //
        newMap.houseStartList = new List<HouseInitData>();
        foreach(HouseInitData houseInitData in finalHouseList) {
            CreateHouse(newMap, houseInitData);
            newMap.houseStartList.Add(houseInitData);

            // Create House Area On Minimap (Debug) //
            if(false) {
                for(int y = 0; y < houseInitData.size.y; y++) {
                    for(int x = 0; x < houseInitData.size.x; x++) {
                        if(houseInitData.coordinates.x + x >= 0 && houseInitData.coordinates.x + x < newMap.mapTiles.Count
                        && houseInitData.coordinates.y + y >= 0 && houseInitData.coordinates.y + y < newMap.mapTiles[0].Count)
                            newMap.mapTiles[houseInitData.coordinates.x + x][houseInitData.coordinates.y + y].groundType = "Solid-1";
                    }
                }
                if(houseInitData.backRoomSize.x != -1) {
                    for(int y = 0; y < houseInitData.backRoomSize.y; y++) {
                        for(int x = 0; x < houseInitData.backRoomSize.x; x++) {
                            if(houseInitData.coordinates.x + x >= 0 && houseInitData.coordinates.x + x < newMap.mapTiles.Count
                            && houseInitData.coordinates.y + y >= 0 && houseInitData.coordinates.y + y < newMap.mapTiles[0].Count)
                                newMap.mapTiles[houseInitData.backRoomCoordinates.x + x][houseInitData.backRoomCoordinates.y + y].groundType = "Solid-2";
                        }
                    }
                }
            }
        }

        // Create Object Areas (Trees, Etc) //
        newMap.objectStartList = new List<TilemapObject>();
        foreach(HouseInitData objectAreaData in objectAreaDataList) {
            
            // Check If Area Contains House //
            bool areaContainsHouse = false;
            for(int y = objectAreaData.GetCoordinates().y; y < objectAreaData.GetCoordinates().y + objectAreaData.GetSize().y; y++) {
                for(int x = objectAreaData.GetCoordinates().x; x < objectAreaData.GetCoordinates().x + objectAreaData.GetSize().x; x++) {
                    if(x >= 0 && x < newMap.mapTiles.Count && y >= 0 && y < newMap.mapTiles[0].Count) {
                        if(newMap.mapTiles[x][y].IsHouseTile()) {
                            areaContainsHouse = true;
                            break;
                        }
                    }
                }
                if(areaContainsHouse) break;
            }

            // Create Object Area //
            if(!areaContainsHouse) {
                
                // Draw Area (Debug) //
                for(int y = objectAreaData.GetCoordinates().y; y < objectAreaData.GetCoordinates().y + objectAreaData.GetSize().y; y++) {
                    for(int x = objectAreaData.GetCoordinates().x; x < objectAreaData.GetCoordinates().x + objectAreaData.GetSize().x; x++) {
                        if(x >= 0 && x < newMap.mapTiles.Count && y >= 0 && y < newMap.mapTiles[0].Count) {
                            //newMap.mapTiles[x][y].groundType = "Solid-1";
                        }
                    }
                }

                int areaSize = objectAreaData.GetSize().x * objectAreaData.GetSize().y;
                int treeCount = 0;
                if(areaSize >= 4) treeCount = 1;
                if((areaSize - 4) >= 40) treeCount += (areaSize - 4) / 40;

                // Create Trees //
                for(int i = 0; i < treeCount; i++) {
                    for(int attempt = 0; attempt < 50; attempt++) {
                        Vector2Int treeCoordinates = new Vector2Int(objectAreaData.GetCoordinates().x, objectAreaData.GetCoordinates().y);
                        treeCoordinates.x += Random.Range(0, objectAreaData.GetSize().x - 1);
                        treeCoordinates.y += Random.Range(0, objectAreaData.GetSize().y);

                        // Obstacle Collision Check //
                        bool treeCollidesWithObstacle = false;
                        for(int y = treeCoordinates.y - 2; y < (treeCoordinates.y - 1) + 4; y++) {
                            for(int x = treeCoordinates.x - 2; x < (treeCoordinates.x - 1) + 5; x++) {
                                if(x >= 0 && x < newMap.mapTiles.Count && y >= 0 && y < newMap.mapTiles[0].Count
                                && !newMap.mapTiles[x][y].canPass) {
                                    treeCollidesWithObstacle = true;
                                    break;
                                }
                            }
                            if(treeCollidesWithObstacle) break;
                        }

                        if(!treeCollidesWithObstacle) {
                            TilemapObject treeObject = CreateTree(newMap, treeCoordinates);
                            newMap.objectStartList.Add(treeObject);

                            attempt = 50;
                        }
                    }
                }
            }
        }

        // Create Pathways In Front Of Houses //
        foreach (HouseInitData houseInitData in finalHouseList) {
            string walkwayNumString = Random.Range(1, 3).ToString();
            int maxPathLength = 5;

            if(Random.Range(0, 5) != 0) {
                Vector2Int currentTileCoordinates = new Vector2Int(houseInitData.doorCoordinates.x, houseInitData.doorCoordinates.y);
                bool hitPathCheck = false;

                // Check For Path //
                for(int i = 0; i < maxPathLength; i++) {
                    if(currentTileCoordinates.y >= 0 && currentTileCoordinates.y < newMap.mapTiles[0].Count) {
                        Tile targetTile = newMap.mapTiles[currentTileCoordinates.x][currentTileCoordinates.y];
                        bool hitObstacleCheck = (targetTile.background2Type.Length >= 6 && targetTile.background2Type.Substring(0, 6).Equals("House-")) || (targetTile.foreground1Type.Length >= 6 && targetTile.foreground1Type.Substring(0, 6).Equals("House-")) || (targetTile.foreground2Type.Length >= 6 && targetTile.foreground2Type.Substring(0, 6).Equals("House-")) || (targetTile.foreground3Type.Length >= 6 && targetTile.foreground3Type.Substring(0, 6).Equals("House-"));
                        hitPathCheck = targetTile.groundType.Equals("Path");

                        if(hitObstacleCheck)
                            break;
                        else if(hitPathCheck) {
                            maxPathLength = i;
                            break;
                        }

                        currentTileCoordinates.y -= 1;
                    }
                }

                // Draw Walkway To Path //
                currentTileCoordinates = new Vector2Int(houseInitData.doorCoordinates.x, houseInitData.doorCoordinates.y);
                if(hitPathCheck) {
                    for(int i = 0; i < maxPathLength; i++) {
                        if(currentTileCoordinates.y >= 0 && currentTileCoordinates.y < newMap.mapTiles[0].Count) {
                            Tile targetTile = newMap.mapTiles[currentTileCoordinates.x][currentTileCoordinates.y];

                            newMap.mapTiles[currentTileCoordinates.x][currentTileCoordinates.y].background2Type = "Walkway-" + walkwayNumString;
                            currentTileCoordinates.y -= 1;
                        }
                    }
                }
            }
        }

        // Mob 1 (Dialogue Debug) //
        newMap.npcStartList = new List<NPCLoadData>();
        if(false) {
            Dictionary<string, List<Dialogue>> dialogueData1 = new Dictionary<string, List<Dialogue>>();
            dialogueData1.Add("Default", new List<Dialogue>());
            dialogueData1["Default"].Add(new Dialogue("Welcome to the Debug Town!", null));
            dialogueData1["Default"].Add(new Dialogue("There isn't much here right now, but please check back again soon!", null));
            dialogueData1["Default"].Add(new Dialogue("Do you want to hear more?", new List<DialogueMenuOption>() { new DialogueMenuOption("Yes", "Choice 1-Yes Option", 0), new DialogueMenuOption("No", "Choice 1-No Option", 0) }, null));
            dialogueData1.Add("Choice 1-Yes Option", new List<Dialogue>());
            dialogueData1["Choice 1-Yes Option"].Add(new Dialogue("Well, to be perfectly honest.. there isn't any more than that yet!", null));
            dialogueData1.Add("Choice 1-No Option", new List<Dialogue>());
            dialogueData1["Choice 1-No Option"].Add(new Dialogue("Pretty please?", new List<DialogueMenuOption>() { new DialogueMenuOption("Yes", "Choice 2-Yes Option", 0), new DialogueMenuOption("No", "End Dialogue", 0) }, null));
            dialogueData1.Add("Choice 2-Yes Option", new List<Dialogue>());
            dialogueData1["Choice 2-Yes Option"].Add(new Dialogue("...Chocobo!", null));
            
            newMap.npcStartList.Add(new NPCLoadData(new Vector2Int(0, 0), dialogueData1, null));
        }

        // Mob 2 (Shopkeeper Debug) //
        if(false) {
            Dictionary<string, List<Dialogue>> dialogueData2 = new Dictionary<string, List<Dialogue>>();
            dialogueData2.Add("Default", new List<Dialogue>());
            dialogueData2["Default"].Add(new Dialogue("Would you like to shop?", new List<DialogueMenuOption>() { new DialogueMenuOption("Yes", "Open Shop", 0), new DialogueMenuOption("No", "End Dialogue", 0) }, null));
            dialogueData2.Add("Shop Closed", new List<Dialogue>());
            dialogueData2["Shop Closed"].Add(new Dialogue("Thanks for your business!", null));

            Shop shopData = new Shop(new List<ShopItem>());
            int itemNum = 1;
            string itemType = "Consumable";
            for(int i = 0; i < 18; i++) {
                shopData.itemData.Add(new ShopItem(itemNum, itemType, Random.Range(1, 50)));
                itemNum += 1;
                if(itemType.Equals("Consumable") && itemNum == 11) {
                    itemType = "Weapon";
                    itemNum = 1;
                }
                if(itemType.Equals("Weapon") && itemNum == 3) {
                    itemType = "Armor";
                    itemNum = 1;
                }
                if(itemType.Equals("Armor") && itemNum == 3) {
                    itemType = "Accessory";
                    itemNum = 1;
                }
            }
            newMap.npcStartList.Add(new NPCLoadData(new Vector2Int(1, 0), dialogueData2, shopData));
        }

        OverworldLogic.mapData[mapLevel] = newMap;
    }

    public static void CreateDebugMapData()
    {
        int mapSize = 50;
        string mapLevel = "Debug Town";
        Map newMap = new Map(mapLevel, new Vector2Int(mapSize, mapSize));
        newMap.isTown = true;

        for(int tileY = 0; tileY < mapSize; tileY++) {
            for(int tileX = 0; tileX < mapSize; tileX++) {
                newMap.mapTiles[tileX][tileY].groundType = "Grass";
                newMap.mapTiles[tileX][tileY].canPass = true;
            }
        }

        HouseInitData houseData = new HouseInitData();
        houseData.coordinates = new Vector2Int(3, 3);
        houseData.size = new Vector2Int(6, 10);
        houseData.roofDepth = 3;
        //houseData.leftWingSize = new Vector3Int(5, 2, 3);
        //houseData.rightWingSize = new Vector3Int(5, 2, 3);
        houseData.roofType = "Angled";
        CreateHouse(newMap, houseData);

        //HouseInitData house2Data = new HouseInitData();
        //house2Data.backRoomCoordinates = new Vector2Int(3, 5);
        //house2Data.backRoomSize = new Vector2Int(12, 8);
        //house2Data.coordinates = new Vector2Int(4, 4);
        //house2Data.size = new Vector2Int(8, 0);
        //house2Data.roofDepth = 5;
        //house2Data.leftWingSize = new Vector3Int(5, 3, 4);
        //house2Data.rightWingSize = new Vector3Int(5, 3, 4);
        //house2Data.roofType = "Flat";
        //CreateHouse(newMap, house2Data);

        OverworldLogic.mapData[mapLevel] = newMap;
    }

    public static List<Dictionary<string, int>> GetTownTemplateConnectingTileData()
    {
        /* North & South
         * 0 - Light Blue
         * 1 - Yellow
         * 2 - Green
         * East & West
         * 0 - Green
         * 1 - Pink
         * 2 - Light Blue
         * 3 - Orange
        */

        List<Dictionary<string, int>> connectingTileData = new List<Dictionary<string, int>>();

        Texture2D templateTilesheet = Resources.Load<Texture2D>("Images/UI/Tilesets/Tiles/TownTemplate/TownTemplate");
        Vector2Int templateTileSize = new Vector2Int(templateTilesheet.width / 32, templateTilesheet.height / 32);

        for(int y = 0; y < templateTileSize.y; y++) {
            for(int x = 0; x < templateTileSize.x; x++) {
                int northExitId = 0;
                int eastExitId = 0;
                int southExitId = 0;
                int westExitId = 0;

                if(y == 0) {
                    if(x == 0) { northExitId = 0; eastExitId = 0; southExitId = 0; westExitId = 2; }
                    else if(x == 1) { northExitId = 0; eastExitId = 2; southExitId = 2; westExitId = 0; }
                    else if(x == 2) { northExitId = 1; eastExitId = 2; southExitId = 1; westExitId = 2; }
                    else if(x == 3) { northExitId = 1; eastExitId = 2; southExitId = 1; westExitId = 2; }
                    else if(x == 4) { northExitId = 2; eastExitId = 2; southExitId = 0; westExitId = 2; }
                }
                else if(y == 1) {
                    if(x == 0) { northExitId = 0; eastExitId = 0; southExitId = 0; westExitId = 1; }
                    else if(x == 1) { northExitId = 1; eastExitId = 3; southExitId = 0; westExitId = 0; }
                    else if(x == 2) { northExitId = 0; eastExitId = 2; southExitId = 1; westExitId = 3; }
                    else if(x == 3) { northExitId = 2; eastExitId = 0; southExitId = 1; westExitId = 2; }
                    else if(x == 4) { northExitId = 2; eastExitId = 0; southExitId = 2; westExitId = 0; }
                }
                else if(y == 2) {
                    if(x == 0) { northExitId = 1; eastExitId = 1; southExitId = 0; westExitId = 0; }
                    else if(x == 1) { northExitId = 0; eastExitId = 0; southExitId = 1; westExitId = 1; }
                    else if(x == 2) { northExitId = 1; eastExitId = 2; southExitId = 0; westExitId = 0; }
                    else if(x == 3) { northExitId = 1; eastExitId = 0; southExitId = 2; westExitId = 2; }
                    else if(x == 4) { northExitId = 0; eastExitId = 3; southExitId = 2; westExitId = 0; }
                }
                else if(y == 3) {
                    if(x == 0) { northExitId = 1; eastExitId = 3; southExitId = 1; westExitId = 0; }
                    else if(x == 1) { northExitId = 0; eastExitId = 0; southExitId = 0; westExitId = 3; }
                    else if(x == 2) { northExitId = 0; eastExitId = 0; southExitId = 1; westExitId = 0; }
                    else if(x == 3) { northExitId = 1; eastExitId = 0; southExitId = 1; westExitId = 0; }
                    else if(x == 4) { northExitId = 1; eastExitId = 3; southExitId = 0; westExitId = 0; }
                }
                else if(y == 4) {
                    if(x == 0) { northExitId = 0; eastExitId = 1; southExitId = 1; westExitId = 0; }
                    else if(x == 1) { northExitId = 0; eastExitId = 0; southExitId = 0; westExitId = 1; }
                    else if(x == 2) { northExitId = 0; eastExitId = 0; southExitId = 0; westExitId = 0; }
                    else if(x == 3) { northExitId = 1; eastExitId = 0; southExitId = 1; westExitId = 0; }
                    else if(x == 4) { northExitId = 2; eastExitId = 2; southExitId = 1; westExitId = 0; }
                }

                Dictionary<string, int> connectingTileDataDict = new Dictionary<string, int>();
                connectingTileDataDict.Add("North", northExitId);
                connectingTileDataDict.Add("East", eastExitId);
                connectingTileDataDict.Add("South", southExitId);
                connectingTileDataDict.Add("West", westExitId);

                connectingTileData.Add(connectingTileDataDict);
            }
        }

        return connectingTileData;
    }

    public static void CreateInteriorMapData(string mapLevel, Vector2Int mapSize)
    {
        Map newMap = new Map(mapLevel, mapSize);
        newMap.isInside = true;

        for(int x = 0; x < mapSize.x; x++) {
            for(int y = 0; y < mapSize.y; y++) {
                bool canPass = true;
                string teleportToMapLevel = "";
                Vector2Int teleportToMapLevelCoordinates = new Vector2Int(-1, -1);

                string groundType = "Grass";

                newMap.mapTiles[x][y].groundType = groundType;
                newMap.mapTiles[x][y].canPass = canPass;
                newMap.mapTiles[x][y].teleportToMapLevel = teleportToMapLevel;
                newMap.mapTiles[x][y].teleportToMapLevelCoordinates = teleportToMapLevelCoordinates;
            }
        }

        newMap.mapTiles[0][0].teleportToMapLevel = "Debug Town";

        OverworldLogic.mapData[mapLevel] = newMap;
    }

    public static void CreateHouse(Map targetMap, HouseInitData houseInitData)
    {
        // Roof Types: Flat, Angled

        if(houseInitData.backRoomSize.x == -1 && houseInitData.roofType.Equals("Angled") && houseInitData.roofDepth < houseInitData.size.x / 2) houseInitData.roofDepth = houseInitData.size.x / 2;
        Vector2Int centerHouseCoordinates = houseInitData.coordinates;
        Vector2Int centerHouseSize = new Vector2Int(houseInitData.size.x, houseInitData.size.y + houseInitData.roofDepth);
        Vector2Int frontSectionCoordinates = houseInitData.coordinates;
        int frontSectionHeight = (houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y) + houseInitData.backRoomSize.y + (houseInitData.size.x / 2) + 2 - 1;
        bool hasNoWings = houseInitData.leftWingSize.x == -1 && houseInitData.rightWingSize.x == -1;

        // House With Front Room Section //
        if(houseInitData.backRoomSize.x != -1) {
            if(frontSectionHeight >= (houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y) + houseInitData.backRoomSize.y + houseInitData.roofDepth)
                houseInitData.roofDepth += frontSectionHeight - ((houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y) + houseInitData.backRoomSize.y + houseInitData.roofDepth) + 1;

            centerHouseCoordinates = new Vector2Int(houseInitData.backRoomCoordinates.x, houseInitData.backRoomCoordinates.y);
            centerHouseSize = new Vector2Int(houseInitData.backRoomSize.x, houseInitData.backRoomSize.y + houseInitData.roofDepth);
        }
        if(houseInitData.leftWingSize.x != -1) {
            centerHouseCoordinates.x += houseInitData.leftWingSize.x;
            frontSectionCoordinates.x += houseInitData.leftWingSize.x;
        }

        int canPassYLevel = 1;
        if(houseInitData.roofType.Equals("Flat")) canPassYLevel = houseInitData.roofDepth;
        else if(houseInitData.roofType.Equals("Angled")) canPassYLevel = centerHouseSize.x / 2;

        // Build Wings //
        if(houseInitData.leftWingSize.x != -1) {
            Vector2Int leftWingCoordinates = new Vector2Int(centerHouseCoordinates.x - houseInitData.leftWingSize.x, centerHouseCoordinates.y + 1);

            for(int y = 0; y < houseInitData.leftWingSize.y + houseInitData.leftWingSize.z; y++) {
                for(int x = 0; x < houseInitData.leftWingSize.x; x++) {
                    if(leftWingCoordinates.x + x < targetMap.mapTiles.Count && leftWingCoordinates.y + y < targetMap.mapTiles[0].Count) {
                        Tile targetTile = targetMap.mapTiles[leftWingCoordinates.x + x][leftWingCoordinates.y + y];
                        string targetTileBackgroundString = "";
                        string targetTileForegroundString = "";

                        if(y < canPassYLevel - 1) targetTile.canPass = false;
                                            
                        if(y == 0) { // Base Level //
                            if(x == 0) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else targetTileBackgroundString = "House-Wall-Bottom-Middle-Single";

                            if(targetTile.foreground1Type.Equals("") && targetTile.foreground2Type.Equals(""))
                                targetTile.background2Type = "House-Grass-Front-" + Random.Range(1, 3);
                        }
                        else if(y < houseInitData.leftWingSize.y - 1) { // Middle Wall //
                            if(x == 0) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else targetTileBackgroundString = "House-Wall-Top-Middle-Seamless";
                        }
                        else if(y == houseInitData.leftWingSize.y - 1) { // Upper Wall //
                            if(x == 0) targetTileBackgroundString = "House-Wall-Top-Side";
                            else if(x == 1) targetTileBackgroundString= "House-Wall-Angle-Left-Decorative";
                            else targetTileBackgroundString = "House-Wall-Top-Middle";
                        }
                        else if(y == houseInitData.leftWingSize.y) { // Bottom Roof //
                            targetTileForegroundString = "House-Roof-Bottom-Middle";

                            if(x == 0 && leftWingCoordinates.x + x - 1 < targetMap.mapTiles.Count) {
                                targetMap.mapTiles[leftWingCoordinates.x + x - 1][leftWingCoordinates.y + y].foreground1Type = "House-Roof-Bottom-Left";
                                if(IsRoofTile("House-Roof-Bottom-Left")) targetMap.mapTiles[leftWingCoordinates.x + x - 1][leftWingCoordinates.y + y].houseIdForeground1 = houseInitData.id;
                            }
                        }
                        else if(y == houseInitData.leftWingSize.y + houseInitData.leftWingSize.z - 1) { // Top Roof //
                            targetTileForegroundString = "House-Roof-Top-Middle";

                            if(x == 0 && leftWingCoordinates.x + x - 1 < targetMap.mapTiles.Count) {
                                targetMap.mapTiles[leftWingCoordinates.x + x - 1][leftWingCoordinates.y + y].foreground1Type = "House-Roof-Top-Left";
                                if(IsRoofTile("House-Roof-Top-Left")) targetMap.mapTiles[leftWingCoordinates.x + x - 1][leftWingCoordinates.y + y].houseIdForeground1 = houseInitData.id;
                            }
                        }
                        else { // Middle Roof //
                            targetTileForegroundString = "House-Roof-Middle-Middle";

                            if(x == 0 && leftWingCoordinates.x + x - 1 < targetMap.mapTiles.Count) {
                                targetMap.mapTiles[leftWingCoordinates.x + x - 1][leftWingCoordinates.y + y].foreground1Type = "House-Roof-Middle-Left";
                                if(IsRoofTile("House-Roof-Middle-Left")) targetMap.mapTiles[leftWingCoordinates.x + x - 1][leftWingCoordinates.y + y].houseIdForeground1 = houseInitData.id;
                            }
                        }

                        if(!targetTileBackgroundString.Equals("")) {
                            if(!targetTile.canPass)
                                targetTile.background1Type = targetTileBackgroundString;
                            else {
                                targetTile.foreground1Type = targetTileBackgroundString;
                                if(IsRoofTile(targetTileBackgroundString)) targetTile.houseIdForeground1 = houseInitData.id;
                            }
                        }

                        if(!targetTileForegroundString.Equals("")) {
                            targetTile.foreground1Type = targetTileForegroundString;
                            if(IsRoofTile(targetTileForegroundString)) targetTile.houseIdForeground1 = houseInitData.id;
                        }
                    }
                }
            }
        }
        if(houseInitData.rightWingSize.x != -1) {
            Vector2Int rightWingCoordinates = new Vector2Int(centerHouseCoordinates.x + centerHouseSize.x, centerHouseCoordinates.y + 1);

            for(int y = 0; y < houseInitData.rightWingSize.y + houseInitData.rightWingSize.z; y++) {
                for(int x = 0; x < houseInitData.rightWingSize.x; x++) {
                    if(rightWingCoordinates.x + x < targetMap.mapTiles.Count && rightWingCoordinates.y + y < targetMap.mapTiles[0].Count) {
                        Tile targetTile = targetMap.mapTiles[rightWingCoordinates.x + x][rightWingCoordinates.y + y];
                        string targetTileBackgroundString = "";
                        string targetTileForegroundString = "";

                        if(y < canPassYLevel - 1) targetTile.canPass = false;
                                            
                        if(y == 0) { // Base Level //
                            if(x == houseInitData.rightWingSize.x - 1) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else targetTileBackgroundString = "House-Wall-Bottom-Middle-Single";

                            if(targetTile.foreground1Type.Equals("") && targetTile.foreground2Type.Equals(""))
                                targetTile.background2Type = "House-Grass-Front-" + Random.Range(1, 3);
                        }
                        else if(y < houseInitData.rightWingSize.y - 1) { // Middle Wall //
                            if(x == houseInitData.rightWingSize.x - 1) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else targetTileBackgroundString = "House-Wall-Top-Middle-Seamless";
                        }
                        else if(y == houseInitData.rightWingSize.y - 1) { // Upper Wall //
                            if(x == houseInitData.rightWingSize.x - 1) targetTileBackgroundString = "House-Wall-Top-Side";
                            else if(x == houseInitData.rightWingSize.x - 2) targetTileBackgroundString = "House-Wall-Angle-Right-Decorative";
                            else targetTileBackgroundString = "House-Wall-Top-Middle";
                        }
                        else if(y == houseInitData.rightWingSize.y) { // Bottom Roof //
                            targetTileForegroundString = "House-Roof-Bottom-Middle";

                            if(x == houseInitData.rightWingSize.x - 1 && rightWingCoordinates.x + x + 1 < targetMap.mapTiles.Count) {
                                targetMap.mapTiles[rightWingCoordinates.x + x + 1][rightWingCoordinates.y + y].foreground1Type = "House-Roof-Bottom-Right";
                                if(IsRoofTile("House-Roof-Bottom-Right")) targetMap.mapTiles[rightWingCoordinates.x + x + 1][rightWingCoordinates.y + y].houseIdForeground1 = houseInitData.id;
                            }
                        }
                        else if(y == houseInitData.rightWingSize.y + houseInitData.rightWingSize.z - 1) { // Top Roof //
                            targetTileForegroundString = "House-Roof-Top-Middle";

                            if(x == houseInitData.rightWingSize.x - 1 && rightWingCoordinates.x + x + 1 < targetMap.mapTiles.Count) {
                                targetMap.mapTiles[rightWingCoordinates.x + x + 1][rightWingCoordinates.y + y].foreground1Type = "House-Roof-Top-Right";
                                if(IsRoofTile("House-Roof-Top-Right")) targetMap.mapTiles[rightWingCoordinates.x + x + 1][rightWingCoordinates.y + y].houseIdForeground1 = houseInitData.id;
                            }
                        }
                        else { // Middle Roof //
                            targetTileForegroundString = "House-Roof-Middle-Middle";

                            if(x == houseInitData.rightWingSize.x - 1 && rightWingCoordinates.x + x + 1 < targetMap.mapTiles.Count) {
                                targetMap.mapTiles[rightWingCoordinates.x + x + 1][rightWingCoordinates.y + y].foreground1Type = "House-Roof-Middle-Right";
                                if(IsRoofTile("House-Roof-Middle-Right")) targetMap.mapTiles[rightWingCoordinates.x + x + 1][rightWingCoordinates.y + y].houseIdForeground1 = houseInitData.id;
                            }
                        }

                        if(!targetTileBackgroundString.Equals("")) {
                            if(!targetTile.canPass)
                                targetTile.background1Type = targetTileBackgroundString;
                            else {
                                targetTile.foreground1Type = targetTileBackgroundString;
                                if(IsRoofTile(targetTileBackgroundString)) targetTile.houseIdForeground1 = houseInitData.id;
                            }
                        }

                        if(!targetTileForegroundString.Equals("")) {
                            targetTile.foreground1Type = targetTileForegroundString;
                            if(IsRoofTile(targetTileForegroundString)) targetTile.houseIdForeground1 = houseInitData.id;
                        }
                    }
                }
            }
        }
        
        // Build Center House //
        for(int y = 0; y < centerHouseSize.y; y++) {
            for(int x = 0; x < centerHouseSize.x; x++) {
                if(centerHouseCoordinates.x + x < targetMap.mapTiles.Count && centerHouseCoordinates.y + y < targetMap.mapTiles[0].Count) {
                    Tile targetTile = targetMap.mapTiles[centerHouseCoordinates.x + x][centerHouseCoordinates.y + y];
                    string targetTileBackgroundString = "";
                    string targetTileForegroundString = "";

                    if(y < canPassYLevel) targetTile.canPass = false;

                    // Base Level //
                    if(y == 0) {
                        if(x == 0) targetTile.background1Type = "House-Wall-Bottom-Side-Single";
                        else if(x == centerHouseSize.x - 1) targetTile.background1Type = "House-Wall-Bottom-Side-Single";
                        else targetTile.background1Type = "House-Wall-Bottom-Middle-Single";

                        int wingXMod = 0;
                        if(houseInitData.leftWingSize.x != -1) wingXMod += houseInitData.leftWingSize.x;
                        if(!(houseInitData.backRoomSize.x != -1 && targetTile.coordinates.x >= houseInitData.coordinates.x + wingXMod && targetTile.coordinates.x < houseInitData.coordinates.x + houseInitData.size.x + wingXMod)
                        && targetTile.foreground1Type.Equals("") && targetTile.foreground2Type.Equals(""))
                            targetTile.background2Type = "House-Grass-Front-" + Random.Range(1, 3);
                    }
                    
                    // Wall & Roof Levels (Flat) //
                    else if(houseInitData.roofType.Equals("Flat")) {
                        if((houseInitData.backRoomSize.y != -1 && y < houseInitData.backRoomSize.y - 1)
                        || (houseInitData.backRoomSize.y == -1 && y < houseInitData.size.y - 1)) {
                            if(x == 0) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else if(x == centerHouseSize.x - 1) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else targetTileBackgroundString = "House-Wall-Top-Middle-Seamless";
                        }
                        else if((houseInitData.backRoomSize.y != -1 && y == houseInitData.backRoomSize.y - 1)
                        || (houseInitData.backRoomSize.y == -1 && y == houseInitData.size.y - 1)) {
                            if(x == 0) targetTileBackgroundString = "House-Wall-Top-Side";
                            else if(x == 1) targetTileBackgroundString = "House-Wall-Angle-Left-Decorative";
                            else if(x == centerHouseSize.x - 1) targetTileBackgroundString = "House-Wall-Top-Side";
                            else if(x == centerHouseSize.x - 2) targetTileBackgroundString = "House-Wall-Angle-Right-Decorative";
                            else targetTileBackgroundString = "House-Wall-Top-Middle";
                        }
                        else if((houseInitData.backRoomSize.y != -1 && y == houseInitData.backRoomSize.y)
                        || (houseInitData.backRoomSize.y == -1 && y == houseInitData.size.y)) {
                            targetTileForegroundString = "House-Roof-Bottom-Middle";

                            if(x == 0 && centerHouseCoordinates.x + x - 1 < targetMap.mapTiles.Count) {
                                if(houseInitData.backRoomSize.x != -1) {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].foreground2Type = "House-Roof-Bottom-Left";
                                    if(IsRoofTile("House-Roof-Bottom-Left")) targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].houseIdForeground2 = houseInitData.id;
                                }
                                else {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].foreground3Type = "House-Roof-Bottom-Left";
                                    if(IsRoofTile("House-Roof-Bottom-Left")) targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].houseIdForeground3 = houseInitData.id;
                                }
                            }
                            else if(((houseInitData.backRoomSize.x != -1 && x == houseInitData.backRoomSize.x - 1) || (houseInitData.backRoomSize.x == -1 && x == houseInitData.size.x - 1))
                            && centerHouseCoordinates.x + x + 1 < targetMap.mapTiles.Count) {
                                if(houseInitData.backRoomSize.x != -1) {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].foreground2Type = "House-Roof-Bottom-Right";
                                    if(IsRoofTile("House-Roof-Bottom-Right")) targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].houseIdForeground2 = houseInitData.id;
                                }
                                else {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].foreground3Type = "House-Roof-Bottom-Right";
                                    if(IsRoofTile("House-Roof-Bottom-Right")) targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].houseIdForeground3 = houseInitData.id;
                                }
                            }
                        }
                        else if((houseInitData.backRoomSize.y != -1 && y == houseInitData.backRoomSize.y + houseInitData.roofDepth - 1)
                        || (houseInitData.backRoomSize.y == -1 && y == houseInitData.size.y + houseInitData.roofDepth - 1)) {
                            targetTileForegroundString = "House-Roof-Top-Middle";

                            if(x == 0 && centerHouseCoordinates.x + x - 1 < targetMap.mapTiles.Count) {
                                if(houseInitData.backRoomSize.x != -1) {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].foreground2Type = "House-Roof-Top-Left";
                                    if(IsRoofTile("House-Roof-Top-Left")) targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].houseIdForeground2 = houseInitData.id;
                                }
                                else {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].foreground3Type = "House-Roof-Top-Left";
                                    if(IsRoofTile("House-Roof-Top-Left")) targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].houseIdForeground3 = houseInitData.id;
                                }
                            }
                            else if(((houseInitData.backRoomSize.x != -1 && x == houseInitData.backRoomSize.x - 1) || (houseInitData.backRoomSize.x == -1 && x == houseInitData.size.x - 1))
                            && centerHouseCoordinates.x + x + 1 < targetMap.mapTiles.Count) {
                                if(houseInitData.backRoomSize.x != -1) {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].foreground2Type = "House-Roof-Top-Right";
                                    if(IsRoofTile("House-Roof-Top-Right")) targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].houseIdForeground2 = houseInitData.id;
                                }
                                else {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].foreground3Type = "House-Roof-Top-Right";
                                    if(IsRoofTile("House-Roof-Top-Right")) targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].houseIdForeground3 = houseInitData.id;
                                }
                            }
                        }
                        else {
                            targetTileForegroundString = "House-Roof-Middle-Middle";

                            if(x == 0 && centerHouseCoordinates.x + x - 1 < targetMap.mapTiles.Count) {
                                if(houseInitData.backRoomSize.x != -1) {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].foreground2Type = "House-Roof-Middle-Left";
                                    if(IsRoofTile("House-Roof-Middle-Left")) targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].houseIdForeground2 = houseInitData.id;
                                }
                                else {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].foreground3Type = "House-Roof-Middle-Left";
                                    if(IsRoofTile("House-Roof-Middle-Left")) targetMap.mapTiles[centerHouseCoordinates.x + x - 1][centerHouseCoordinates.y + y].houseIdForeground3 = houseInitData.id;
                                }
                            }
                            else if(((houseInitData.backRoomSize.x != -1 && x == houseInitData.backRoomSize.x - 1) || (houseInitData.backRoomSize.x == -1 && x == houseInitData.size.x - 1))
                            && centerHouseCoordinates.x + x + 1 < targetMap.mapTiles.Count) {
                                if(houseInitData.backRoomSize.x != -1) {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].foreground2Type = "House-Roof-Middle-Right";
                                    if(IsRoofTile("House-Roof-Middle-Right")) targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].houseIdForeground2 = houseInitData.id;
                                }
                                else {
                                    targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].foreground3Type = "House-Roof-Middle-Right";
                                    if(IsRoofTile("House-Roof-Middle-Right")) targetMap.mapTiles[centerHouseCoordinates.x + x + 1][centerHouseCoordinates.y + y].houseIdForeground3 = houseInitData.id;
                                }
                            }
                        }
                    }

                    // Wall & Roof Levels (Angled) //
                    else if(houseInitData.roofType.Equals("Angled")) {
                        int ySize = houseInitData.backRoomSize.y - (houseInitData.backRoomSize.x / 2);
                        Vector2Int roomSize = houseInitData.backRoomSize;
                        if(houseInitData.backRoomSize.y == -1) {
                            ySize = houseInitData.size.y - (houseInitData.size.x / 2);
                            roomSize = houseInitData.size;
                        }
                        
                        if((houseInitData.backRoomSize.y != -1 && y < houseInitData.backRoomSize.y - (houseInitData.size.x / 2) - 1)
                        || (houseInitData.backRoomSize.y == -1 && y < houseInitData.size.y - (houseInitData.size.x / 2))) {
                            if(x == 0) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else if(x == 1 && y == houseInitData.size.y - (houseInitData.size.x / 2) - 1) targetTileBackgroundString = "House-Wall-Angle-Left-Decorative";
                            else if(x == centerHouseSize.x - 2 && y == houseInitData.size.y - (houseInitData.size.x / 2) - 1) targetTileBackgroundString = "House-Wall-Angle-Right-Decorative";
                            else if(x == centerHouseSize.x - 1) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else if(y == ySize - 1) targetTileBackgroundString = "House-Wall-Top-Middle";
                            else targetTileBackgroundString = "House-Wall-Top-Middle-Seamless";
                        }

                        else if((houseInitData.backRoomSize.y != -1 && y < houseInitData.backRoomSize.y)
                        || (houseInitData.backRoomSize.y == -1 && y < houseInitData.size.y)) {
                            if(x == y - ySize) { targetTileForegroundString = "House-Roof-Angle-Bottom-Left-Wall"; targetTileBackgroundString = "House-Roof-Angle-Bottom-Left-Roof"; }
                            else if(x > y - ySize && x < roomSize.x / 2 && x == y - ySize + 1 && y - ySize == 0) targetTileBackgroundString = "House-Wall-Angle-Left";
                            else if(x > y - ySize && x < roomSize.x / 2 && x == y - ySize + 1) targetTileBackgroundString = "House-Wall-Top-Side";
                            else if(x > y - ySize && x < roomSize.x / 2 && y == ySize) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else if(x > y - ySize && x < roomSize.x / 2) targetTileBackgroundString = "House-Wall-Top-Side-Seamless";
                            else if(x < roomSize.x / 2) targetTileBackgroundString = "House-Roof-Angle-Middle-Left";

                            else if(x == roomSize.x - (y - ySize) - 1) { targetTileForegroundString = "House-Roof-Angle-Bottom-Right-Wall"; targetTileBackgroundString = "House-Roof-Angle-Bottom-Right-Roof"; }
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2 && x == roomSize.x - (y - ySize) - 2 && y - ySize == 0) targetTileBackgroundString = "House-Wall-Angle-Right";
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2 && x == roomSize.x - (y - ySize) - 2) targetTileBackgroundString = "House-Wall-Top-Side";
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2 && y == ySize) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2) targetTileBackgroundString = "House-Wall-Top-Side-Seamless";
                            else if(x >= roomSize.x / 2) targetTileBackgroundString = "House-Roof-Angle-Middle-Right";
                        }

                        else {
                            if(x == y - roomSize.y) targetTileForegroundString = "House-Roof-Angle-Top-Left";
                            else if(x > y - roomSize.y && x < roomSize.x / 2) targetTileForegroundString = "House-Roof-Angle-Middle-Left";

                            else if(x == roomSize.x - (y - roomSize.y) - 1) targetTileForegroundString = "House-Roof-Angle-Top-Right";
                            else if(x < roomSize.x - (y - roomSize.y) - 1 && x >= roomSize.x / 2) targetTileForegroundString = "House-Roof-Angle-Middle-Right";
                        }
                    }
                    
                    if(!targetTileBackgroundString.Equals("")) {
                        if(!targetTile.canPass) {
                            if(targetTileBackgroundString.Equals("House-Roof-Angle-Bottom-Left-Roof") || targetTileBackgroundString.Equals("House-Roof-Angle-Bottom-Right-Roof")
                            || targetTileBackgroundString.Equals("House-Roof-Angle-Middle-Right") || targetTileBackgroundString.Equals("House-Roof-Angle-Middle-Left")) {
                                targetTile.background2Type = targetTileBackgroundString;
                                if(IsRoofTile(targetTileBackgroundString)) targetTile.houseIdBackground2 = houseInitData.id;
                            }
                            else
                                targetTile.background1Type = targetTileBackgroundString;
                        }
                        else {
                            targetTile.foreground1Type = targetTileBackgroundString;
                            if(IsRoofTile(targetTileBackgroundString)) targetTile.houseIdForeground1 = houseInitData.id;
                        }
                    }

                    if(!targetTileForegroundString.Equals("")) {
                        if(houseInitData.roofType.Equals("Flat") && houseInitData.backRoomSize.x == -1) {
                            targetTile.foreground3Type = targetTileForegroundString;
                            if(IsRoofTile(targetTileForegroundString)) targetTile.houseIdForeground3 = houseInitData.id;
                        }
                        else {
                            targetTile.foreground2Type = targetTileForegroundString;
                            if(IsRoofTile(targetTileForegroundString)) targetTile.houseIdForeground2 = houseInitData.id;
                        }
                    }
                }
            }
        }

        // Build Front Section //
        if(houseInitData.backRoomSize.x != -1) {
            int yCoordinateDiff = houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y;
            int frontSectionRoofSectionStart = frontSectionHeight - (houseInitData.size.x / 2) - 2 - (yCoordinateDiff - 1);

            for(int y = 0; y < frontSectionHeight; y++) {
                for(int x = 0; x < houseInitData.size.x; x++) {
                    if(frontSectionCoordinates.x + x < targetMap.mapTiles.Count && frontSectionCoordinates.y + y < targetMap.mapTiles[0].Count) {
                        Tile targetTile = targetMap.mapTiles[frontSectionCoordinates.x + x][frontSectionCoordinates.y + y];
                        string targetTileBackgroundString = "";
                        string targetTileForegroundString = "";

                        if(y < yCoordinateDiff) targetTile.canPass = false;

                        // Base Level //                    
                        if(y == 0) {
                            if(x == 0) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else if(x == houseInitData.size.x - 1) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else targetTileBackgroundString = "House-Wall-Bottom-Middle-Single";

                            if(targetTile.foreground1Type.Equals("") && targetTile.foreground2Type.Equals(""))
                                targetTile.background2Type = "House-Grass-Front-" + Random.Range(1, 3);
                        }

                        // Wall Levels //
                        else if(y < frontSectionRoofSectionStart) {
                            if(x == 0) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else if(x == 1 && y == frontSectionRoofSectionStart - 1) targetTileBackgroundString = "House-Wall-Angle-Left-Decorative";
                            else if(x == houseInitData.size.x - 2 && y == frontSectionRoofSectionStart - 1) targetTileBackgroundString = "House-Wall-Angle-Right-Decorative";
                            else if(x == houseInitData.size.x - 1) targetTileBackgroundString = "House-Wall-Bottom-Side-Single";
                            else if(y == frontSectionRoofSectionStart - 1) targetTileBackgroundString = "House-Wall-Top-Middle";
                            else targetTileBackgroundString = "House-Wall-Top-Middle-Seamless";
                        }

                        // Roof Levels //
                        else if(y < frontSectionHeight - 2 - (yCoordinateDiff - 1)) {
                            int ySize = frontSectionRoofSectionStart;
                            Vector2Int roomSize = new Vector2Int(houseInitData.size.x, frontSectionHeight);

                            if(x == y - ySize) targetTileForegroundString = "House-Roof-Angle-Bottom-Left-Wall";
                            else if(x > y - ySize && x < roomSize.x / 2 && x == y - ySize + 1 && y - ySize == 0) targetTileForegroundString = "House-Wall-Angle-Left";
                            else if(x > y - ySize && x < roomSize.x / 2 && x == y - ySize + 1) targetTileForegroundString = "House-Wall-Top-Side";
                            else if(x > y - ySize && x < roomSize.x / 2 && y == ySize) targetTileForegroundString = "House-Wall-Bottom-Side-Single";
                            else if(x > y - ySize && x < roomSize.x / 2) targetTileForegroundString = "House-Wall-Top-Side-Seamless";
                            else if(x == y - ySize - 1 && y - ySize == 1 && y < houseInitData.backRoomSize.y + yCoordinateDiff) targetTileForegroundString = "House-Roof-Angle-Middle-Left";
                            else if(x <= y - ySize - 1 && y < houseInitData.backRoomSize.y + yCoordinateDiff) targetTileForegroundString = "House-Roof-Angle-Middle-Left";
                            else if(x >= y - ySize - (yCoordinateDiff - 1) && x < roomSize.x / 2 && y >= houseInitData.backRoomSize.y + yCoordinateDiff) targetTileForegroundString = "House-Roof-Angle-Middle-Left";
                            else if(x == y - ySize - (yCoordinateDiff - 1) - 1 && x < roomSize.x / 2 && y - (houseInitData.backRoomSize.y + yCoordinateDiff) == 0) targetTileForegroundString = "House-Section-Roof-Angle-Bottom-Left";
                            else if(x == y - ySize - (yCoordinateDiff - 1) - 1 && x < roomSize.x / 2 && y - (houseInitData.backRoomSize.y + yCoordinateDiff) > 0) targetTileForegroundString = "House-Inner-Section-Roof-Angle-Middle-Left";
                            else if(x == y - ySize - (yCoordinateDiff - 1) - 2 && x < roomSize.x / 2 && y - (houseInitData.backRoomSize.y + yCoordinateDiff) > 0) targetTileForegroundString = "House-Outer-Section-Roof-Angle-Middle-Left";

                            else if(x == roomSize.x - (y - ySize) - 1) targetTileForegroundString = "House-Roof-Angle-Bottom-Right-Wall";
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2 && x == roomSize.x - (y - ySize) - 2 && y - ySize == 0) targetTileForegroundString = "House-Wall-Angle-Right";
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2 && x == roomSize.x - (y - ySize) - 2) targetTileForegroundString = "House-Wall-Top-Side";
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2 && y == ySize) targetTileForegroundString = "House-Wall-Bottom-Side-Single";
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2) targetTileForegroundString = "House-Wall-Top-Side-Seamless";
                            else if(x == roomSize.x - (y - ySize) && y - ySize == 1 && y < houseInitData.backRoomSize.y + yCoordinateDiff) targetTileForegroundString = "House-Roof-Angle-Middle-Right";
                            else if(x >= roomSize.x - (y - ySize) && y < houseInitData.backRoomSize.y + yCoordinateDiff) targetTileForegroundString = "House-Roof-Angle-Middle-Right";
                            else if(x <= roomSize.x - (y - ySize) + (yCoordinateDiff - 2) && x >= roomSize.x / 2 && y >= houseInitData.backRoomSize.y + yCoordinateDiff) targetTileForegroundString = "House-Roof-Angle-Middle-Right";
                            else if(x == roomSize.x - (y - ySize) + (yCoordinateDiff - 2) + 1 && x >= roomSize.x / 2 && y - (houseInitData.backRoomSize.y + yCoordinateDiff) == 0) targetTileForegroundString = "House-Section-Roof-Angle-Bottom-Right";
                            else if(x == roomSize.x - (y - ySize) + (yCoordinateDiff - 2) + 1 && x >= roomSize.x / 2 && y - (houseInitData.backRoomSize.y + yCoordinateDiff) > 0) targetTileForegroundString = "House-Inner-Section-Roof-Angle-Middle-Right";
                            else if(x == roomSize.x - (y - ySize) + (yCoordinateDiff - 2) + 2 && x >= roomSize.x / 2 && y - (houseInitData.backRoomSize.y + yCoordinateDiff) > 0) targetTileForegroundString = "House-Outer-Section-Roof-Angle-Middle-Right";
                        }

                        // Roof Back Levels //
                        else {
                            int ySize = houseInitData.backRoomSize.y + yCoordinateDiff;
                            Vector2Int roomSize = new Vector2Int(houseInitData.size.x, frontSectionHeight);

                            if(x > y - ySize && x < roomSize.x / 2) targetTileForegroundString = "House-Roof-Angle-Middle-Left";
                            else if(x == y - ySize && x < roomSize.x / 2) targetTileForegroundString = "House-Inner-Section-Roof-Angle-Middle-Left";
                            else if(x == y - ySize - 1 && x < roomSize.x / 2) targetTileForegroundString = "House-Outer-Section-Roof-Angle-Middle-Left";
                            
                            else if(x < roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2) targetTileForegroundString = "House-Roof-Angle-Middle-Right";
                            else if(x == roomSize.x - (y - ySize) - 1 && x >= roomSize.x / 2) targetTileForegroundString = "House-Inner-Section-Roof-Angle-Middle-Right";
                            else if(x == roomSize.x - (y - ySize) && x >= roomSize.x / 2) targetTileForegroundString = "House-Outer-Section-Roof-Angle-Middle-Right";
                        }
                    
                        if(!targetTileBackgroundString.Equals("")) {
                            if(!targetTile.canPass)
                                targetTile.background1Type = targetTileBackgroundString;
                            else {
                                targetTile.foreground1Type = targetTileBackgroundString;
                                if(IsRoofTile(targetTileBackgroundString)) targetTile.houseIdForeground1 = houseInitData.id;
                            }
                        }

                        if(!targetTileForegroundString.Equals("")) {
                            if(targetTileForegroundString.Equals("House-Roof-Angle-Bottom-Left-Wall") || targetTileForegroundString.Equals("House-Roof-Angle-Bottom-Right-Wall")) {
                                targetTile.foreground2Type = targetTileForegroundString;
                                if(IsRoofTile(targetTileForegroundString)) targetTile.houseIdForeground2 = houseInitData.id;
                            }
                            else {
                                targetTile.foreground3Type = targetTileForegroundString;
                                if(IsRoofTile(targetTileForegroundString)) targetTile.houseIdForeground3 = houseInitData.id;
                            }

                            if(targetTileForegroundString.Equals("House-Roof-Angle-Bottom-Left-Wall"))  {
                                targetTile.foreground3Type = "House-Roof-Angle-Bottom-Left-Roof";
                                if(IsRoofTile("House-Roof-Angle-Bottom-Left-Roof")) targetTile.houseIdForeground3 = houseInitData.id;
                            }
                            if(targetTileForegroundString.Equals("House-Roof-Angle-Bottom-Right-Wall")) {
                                targetTile.foreground3Type = "House-Roof-Angle-Bottom-Right-Roof";
                                if(IsRoofTile("House-Roof-Angle-Bottom-Right-Roof")) targetTile.houseIdForeground3 = houseInitData.id;
                            }
                        }
                    }
                }
            }
        }

        // Doors //
        if(true) {
            Vector2Int doorPosition = new Vector2Int(-1, -1);
            string targetDoorSide = "";
            bool canHaveDoubleDoors = true;
            int doorCount = 0;
            
            // Door On House With No Front Section //
            if(houseInitData.backRoomSize.x == -1 && (hasNoWings || houseInitData.IsMansionSized() || Random.Range(0, 2) == 0)) {
                doorPosition = new Vector2Int(houseInitData.coordinates.x + 1, houseInitData.coordinates.y);
                if(houseInitData.leftWingSize.x != -1) doorPosition.x += houseInitData.leftWingSize.x;
                if(houseInitData.size.x >= 5) doorPosition.x += Random.Range(0, houseInitData.size.x - 3);
                if(houseInitData.backRoomSize.x != -1) doorPosition.y += houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y;
                targetDoorSide = "Left";

                bool thisSectionCanHaveDoubleDoors = canHaveDoubleDoors;
                if(houseInitData.IsMansionSized()) thisSectionCanHaveDoubleDoors = true;

                CreateDoor(targetMap, houseInitData, doorPosition, targetDoorSide, thisSectionCanHaveDoubleDoors);
                doorCount += 1;
            }

            // Door On Front OR Back Section //
            if(houseInitData.backRoomSize.x != -1 && ((hasNoWings && doorCount == 0) || (!hasNoWings && ((doorCount > 0 && houseInitData.IsMansionSized() && Random.Range(0, 2) == 0) || (doorCount == 0 && Random.Range(0, 2) == 0))))) {

                // Front Section //
                if(houseInitData.backRoomSize.x - houseInitData.size.x <= 2 || Random.Range(0, 2) == 0) {
                    doorPosition = new Vector2Int(houseInitData.coordinates.x + 1, houseInitData.coordinates.y);
                    if(houseInitData.leftWingSize.x != -1) doorPosition.x += houseInitData.leftWingSize.x;
                    if(houseInitData.size.x >= 6) doorPosition.x += Random.Range(0, houseInitData.size.x - 3);
                    targetDoorSide = "Left";
                }

                // Back Section //
                else {
                    int leftSideWidth = houseInitData.coordinates.x - houseInitData.backRoomCoordinates.x;
                    int rightSideWidth = (houseInitData.backRoomCoordinates.x + houseInitData.backRoomSize.x) - (houseInitData.coordinates.x + houseInitData.size.x);

                    if(leftSideWidth >= 2 && (rightSideWidth < 2 || Random.Range(0, 2) == 0)) {
                        doorPosition = new Vector2Int(houseInitData.backRoomCoordinates.x + 1, houseInitData.backRoomCoordinates.y);
                        if(leftSideWidth >= 4) doorPosition.x += Random.Range(0, leftSideWidth - 2);
                        targetDoorSide = "Left";
                        if(leftSideWidth < 3) canHaveDoubleDoors = false;
                    }
                    else if(rightSideWidth >= 2) {
                        doorPosition = new Vector2Int(houseInitData.backRoomCoordinates.x + houseInitData.size.x + leftSideWidth, houseInitData.backRoomCoordinates.y);
                        if(rightSideWidth >= 4) doorPosition.x += Random.Range(0, rightSideWidth - 2);
                        targetDoorSide = "Left";
                        if(rightSideWidth < 3) canHaveDoubleDoors = false;
                    }

                    if(houseInitData.leftWingSize.x != -1) doorPosition.x += houseInitData.leftWingSize.x;
                }

                bool thisSectionCanHaveDoubleDoors = canHaveDoubleDoors;
                if(houseInitData.IsMansionSized()) thisSectionCanHaveDoubleDoors = true;

                CreateDoor(targetMap, houseInitData, doorPosition, targetDoorSide, thisSectionCanHaveDoubleDoors);
                doorCount += 1;
            }

            // Door On House Wing //
            if((houseInitData.leftWingSize.x != -1 || houseInitData.rightWingSize.x != -1) && (doorCount == 0 || (houseInitData.IsMansionSized() && Random.Range(0, 2) == 0))) {
                if(houseInitData.rightWingSize.x == -1 || (houseInitData.leftWingSize.x != -1 && Random.Range(0, 2) == 0)) {
                    doorPosition = new Vector2Int(houseInitData.GetCoordinates().x + 1, houseInitData.GetCoordinates().y + 1);
                    if(houseInitData.leftWingSize.x >= 4) doorPosition.x += Random.Range(0, houseInitData.leftWingSize.x - 2);
                    if(houseInitData.backRoomSize.x != -1) doorPosition.y += houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y;
                    targetDoorSide = "Left";
                }
                else {
                    doorPosition = new Vector2Int(houseInitData.GetCoordinates().x + houseInitData.GetSize().x - 2, houseInitData.GetCoordinates().y + 1);
                    if(houseInitData.rightWingSize.x >= 4) doorPosition.x -= Random.Range(0, houseInitData.rightWingSize.x - 2);
                    if(houseInitData.backRoomSize.x != -1) doorPosition.y += houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y;
                    targetDoorSide = "Right";
                }

                bool thisSectionCanHaveDoubleDoors = canHaveDoubleDoors;
                if(doorCount > 0) thisSectionCanHaveDoubleDoors = false;

                CreateDoor(targetMap, houseInitData, doorPosition, targetDoorSide, thisSectionCanHaveDoubleDoors);
                doorCount += 1;
            }
        }
    
        // Windows //
        if(true) {
            int frontSectionYDiff = 0;
            if(houseInitData.backRoomSize.x != -1) frontSectionYDiff = houseInitData.backRoomCoordinates.y - houseInitData.coordinates.y;

            // Wings //
            if(!hasNoWings) {
                int windowSpacing = 2;
                int windowWidth = 1;
                int windowHeight = 1;

                Vector2Int windowPosition = new Vector2Int(houseInitData.GetCoordinates().x + 1, houseInitData.GetCoordinates().y + frontSectionYDiff + 1 + 1);

                // Left Wing //
                if(houseInitData.leftWingSize.x >= 2) {
                    string windowPositionBackground2String = targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type;

                    if(houseInitData.leftWingSize.x >= 4) windowSpacing = 3;
                    int maxWindowCount = 1 + ((houseInitData.leftWingSize.x - 2) / windowSpacing);
                    
                    if(houseInitData.leftWingSize.y >= 4 && houseInitData.leftWingSize.y <= 5 && houseInitData.leftWingSize.x <= 7) windowHeight = 2;
                    else if(houseInitData.leftWingSize.y >= 5) windowHeight = 3;
                    else if(houseInitData.leftWingSize.y == 4) windowHeight = 2;
                    if(houseInitData.leftWingSize.x >= 8 || houseInitData.leftWingSize.x == 3 || houseInitData.leftWingSize.x == 4) windowWidth = 2;
                    if((houseInitData.leftWingSize.x == 3 || houseInitData.leftWingSize.x == 4) && windowHeight >= 2) { windowWidth = 2; windowHeight = 2; }
                    else if(houseInitData.leftWingSize.x == 5 && windowHeight >= 2) windowWidth = 2;
                    else if(houseInitData.leftWingSize.x >= 6 && windowHeight >= 2 && !(windowPositionBackground2String.Length >= 11 && windowPositionBackground2String.Substring(0, 11).Equals("House-Door-") && houseInitData.leftWingSize.x <= 5)) windowWidth = 2;

                    for(int i = 0; i < maxWindowCount; i++) {
                        CreateWindow(targetMap, houseInitData, windowPosition, windowWidth, windowHeight, "Left", houseInitData.leftWingSize.x);
                        windowPosition.x += windowSpacing;
                    }
                }

                // Right Wing //
                if(houseInitData.rightWingSize.x >= 2) {
                    windowPosition.x = houseInitData.GetCoordinates().x + houseInitData.rightWingSize.x - 2;

                    string windowPositionBackground2String = targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type;

                    if(houseInitData.rightWingSize.x >= 4) windowSpacing = 3;
                    int maxWindowCount = 1 + ((houseInitData.rightWingSize.x - 2) / windowSpacing);
                    
                    if(houseInitData.rightWingSize.y >= 4 && houseInitData.rightWingSize.y <= 5 && houseInitData.rightWingSize.x <= 7) windowHeight = 2;
                    else if(houseInitData.rightWingSize.y >= 5) windowHeight = 3;
                    else if(houseInitData.rightWingSize.y == 4) windowHeight = 2;
                    if(houseInitData.rightWingSize.x >= 8 || houseInitData.rightWingSize.x == 3 || houseInitData.rightWingSize.x == 4) windowWidth = 2;
                    if((houseInitData.rightWingSize.x == 3 || houseInitData.rightWingSize.x == 4) && windowHeight >= 2) { windowWidth = 2; windowHeight = 2; }
                    else if(houseInitData.rightWingSize.x == 5 && windowHeight >= 2) windowWidth = 2;
                    else if(houseInitData.rightWingSize.x >= 6 && windowHeight >= 2 && !(windowPositionBackground2String.Length >= 11 && windowPositionBackground2String.Substring(0, 11).Equals("House-Door-") && houseInitData.rightWingSize.x <= 5)) windowWidth = 2;

                    if(houseInitData.leftWingSize.x != -1) windowPosition.x += houseInitData.leftWingSize.x;
                    if(houseInitData.backRoomSize.x != -1) windowPosition.x += houseInitData.backRoomSize.x;
                    else windowPosition.x += houseInitData.size.x;

                    for(int i = 0; i < maxWindowCount; i++) {
                        if(windowWidth > 1) windowPosition.x -= 1;

                        CreateWindow(targetMap, houseInitData, windowPosition, windowWidth, windowHeight, "Right", houseInitData.rightWingSize.x);
                        windowPosition.x -= windowSpacing;

                        if(windowWidth > 1) windowPosition.x += 1;
                    }
                }
            }

            // Back Section //
            if(houseInitData.backRoomSize.x != -1) {
                Vector2Int windowPosition = new Vector2Int(houseInitData.GetCoordinates().x + 1, houseInitData.GetCoordinates().y + frontSectionYDiff + 1);
                if(houseInitData.leftWingSize.x != -1) windowPosition.x += houseInitData.leftWingSize.x;

                int leftSideWidth = houseInitData.coordinates.x - houseInitData.backRoomCoordinates.x;
                int rightSideWidth = (houseInitData.backRoomCoordinates.x + houseInitData.backRoomSize.x) - (houseInitData.coordinates.x + houseInitData.size.x);

                // Left Side //
                if(leftSideWidth >= 2) {
                    int windowSpacing = 2;
                    int windowWidth = 1;
                    int windowHeight = 1;

                    string windowPositionBackground2String = targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type;

                    if(leftSideWidth >= 4) windowSpacing = 3;
                    int maxWindowCount = 0;
                    if(leftSideWidth >= 2) maxWindowCount += 1;
                    maxWindowCount += ((leftSideWidth - 2) / windowSpacing);

                    if(houseInitData.backRoomSize.y >= 4 && houseInitData.backRoomSize.y <= 5 && leftSideWidth <= 7) windowHeight = 2;
                    else if(houseInitData.backRoomSize.y >= 5) windowHeight = 3;
                    else if(houseInitData.backRoomSize.y == 4) windowHeight = 2;
                    if(leftSideWidth >= 8 || leftSideWidth == 3 || leftSideWidth == 4) windowWidth = 2;
                    if((leftSideWidth == 3 || leftSideWidth == 4) && windowHeight >= 2) { windowWidth = 2; windowHeight = 2; }
                    else if(leftSideWidth == 5 && windowHeight >= 2) windowWidth = 2;
                    else if(leftSideWidth >= 6 && windowHeight >= 2 && !(windowPositionBackground2String.Length >= 11 && windowPositionBackground2String.Substring(0, 11).Equals("House-Door-") && leftSideWidth <= 5)) windowWidth = 2;

                    for(int i = 0; i < maxWindowCount; i++) {
                        CreateWindow(targetMap, houseInitData, windowPosition, windowWidth, windowHeight, "Left", leftSideWidth);
                        windowPosition.x += windowSpacing;
                    }
                }

                // Right Side //
                if(rightSideWidth >= 2) {
                    int windowSpacing = 2;
                    int windowWidth = 1;
                    int windowHeight = 1;

                    windowPosition.x = houseInitData.GetCoordinates().x + leftSideWidth + houseInitData.size.x + rightSideWidth - 2;
                    if(houseInitData.leftWingSize.x != -1) windowPosition.x += houseInitData.leftWingSize.x;

                    string windowPositionBackground2String = targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type;

                    if(rightSideWidth >= 4) windowSpacing = 3;
                    int maxWindowCount = 0;
                    if(rightSideWidth >= 2) maxWindowCount += 1;
                    maxWindowCount += ((rightSideWidth - 2) / windowSpacing);

                    if(houseInitData.backRoomSize.y >= 4 && houseInitData.backRoomSize.y <= 5 && rightSideWidth <= 7) windowHeight = 2;
                    else if(houseInitData.backRoomSize.y >= 5) windowHeight = 3;
                    else if(houseInitData.backRoomSize.y == 4) windowHeight = 2;
                    if(rightSideWidth >= 8 || rightSideWidth == 3 || rightSideWidth == 4) windowWidth = 2;
                    if((rightSideWidth == 3 || rightSideWidth == 4) && windowHeight >= 2) { windowWidth = 2; windowHeight = 2; }
                    else if(rightSideWidth == 5 && windowHeight >= 2) windowWidth = 2;
                    else if(rightSideWidth >= 6 && windowHeight >= 2 && !(windowPositionBackground2String.Length >= 11 && windowPositionBackground2String.Substring(0, 11).Equals("House-Door-") && rightSideWidth <= 5)) windowWidth = 2;

                    for(int i = 0; i < maxWindowCount; i++) {
                        if(windowWidth > 1) windowPosition.x -= 1;

                        CreateWindow(targetMap, houseInitData, windowPosition, windowWidth, windowHeight, "Right", rightSideWidth);
                        windowPosition.x -= windowSpacing;

                        if(windowWidth > 1) windowPosition.x += 1;
                    }
                }
            }

            // Front Section //
            if(true) {
                Vector2Int windowPosition = new Vector2Int(houseInitData.coordinates.x + 1, houseInitData.coordinates.y + 1);
                if(houseInitData.leftWingSize.x != -1) windowPosition.x += houseInitData.leftWingSize.x;

                int leftSideWidth = houseInitData.size.x / 2;
                int rightSideWidth = houseInitData.size.x / 2;
                int roomHeight = houseInitData.size.y;
                if(houseInitData.roofType.Equals("Angled")) roomHeight = houseInitData.size.y - (houseInitData.size.x / 2) + 1;
                if(houseInitData.roofType.Equals("Flat") && houseInitData.backRoomSize.x != -1) roomHeight = houseInitData.backRoomSize.y + 1;

                List<Vector2Int> combinedWindowList = new List<Vector2Int>();

                // Left Side //
                if(leftSideWidth >= 2) {
                    int windowSpacing = 2;
                    int windowWidth = 1;
                    int windowHeight = 1;

                    string windowPositionBackground2String = targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type;

                    if(leftSideWidth >= 4) windowSpacing = 3;
                    else if(leftSideWidth >= 8) windowSpacing = 4;
                    int maxWindowCount = 0;
                    if(leftSideWidth >= 2) maxWindowCount += 1;
                    maxWindowCount += ((leftSideWidth - 2) / windowSpacing);
                    
                    if(roomHeight >= 4 && roomHeight <= 5 && leftSideWidth <= 7) windowHeight = 2;
                    else if(roomHeight >= 5) windowHeight = 3;
                    else if(roomHeight == 4) windowHeight = 2;
                    if(leftSideWidth == 4 && roomHeight <= 5 && windowHeight > 2) windowHeight = 2;

                    if(leftSideWidth >= 8 || leftSideWidth == 3 || leftSideWidth == 4) windowWidth = 2;
                    if(leftSideWidth == 5 && windowHeight >= 2) windowWidth = 2;
                    else if(leftSideWidth >= 6 && windowHeight >= 2 && !(windowPositionBackground2String.Length >= 11 && windowPositionBackground2String.Substring(0, 11).Equals("House-Door-") && leftSideWidth <= 5)) windowWidth = 2;

                    for(int i = 0; i < maxWindowCount; i++) {
                        CreateWindow(targetMap, houseInitData, windowPosition, windowWidth, windowHeight, "Left", leftSideWidth);
                        windowPosition.x += windowSpacing;
                    }
                }

                // Right Side //
                if(rightSideWidth >= 2) {
                    int windowSpacing = 2;
                    int windowWidth = 1;
                    int windowHeight = 1;

                    windowPosition.x = houseInitData.coordinates.x + houseInitData.size.x - 2;
                    if(houseInitData.leftWingSize.x != -1) windowPosition.x += houseInitData.leftWingSize.x;

                    string windowPositionBackground2String = targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type;

                    if(rightSideWidth >= 4) windowSpacing = 3;
                    else if(rightSideWidth >= 8) windowSpacing = 4;
                    int maxWindowCount = 0;
                    if(rightSideWidth >= 2) maxWindowCount += 1;
                    maxWindowCount += ((rightSideWidth - 2) / windowSpacing);

                    if(roomHeight >= 4 && roomHeight <= 5 && rightSideWidth <= 7) windowHeight = 2;
                    else if(roomHeight >= 5) windowHeight = 3;
                    else if(roomHeight == 4) windowHeight = 2;
                    if(rightSideWidth == 4 && roomHeight <= 5 && windowHeight > 2) windowHeight = 2;

                    if(rightSideWidth >= 8 || rightSideWidth == 3 || rightSideWidth == 4) windowWidth = 2;
                    if(rightSideWidth == 5 && windowHeight >= 2) windowWidth = 2;
                    else if(rightSideWidth >= 6 && windowHeight >= 2 && !(windowPositionBackground2String.Length >= 11 && windowPositionBackground2String.Substring(0, 11).Equals("House-Door-") && rightSideWidth <= 5)) windowWidth = 2;

                    for(int i = 0; i < maxWindowCount; i++) {
                        if(windowWidth > 1) windowPosition.x -= 1;

                        CreateWindow(targetMap, houseInitData, windowPosition, windowWidth, windowHeight, "Right", rightSideWidth);

                        // Combine Windows Check //
                        if(windowPosition.x - 1 >= 0 && windowPosition.x - 1 < targetMap.mapTiles.Count && windowPosition.x >= 0 && windowPosition.x < targetMap.mapTiles.Count
                        && targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type.Length > 13 && targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type.Substring(0, 13).Equals("House-Window-")
                        && targetMap.mapTiles[windowPosition.x - 1][windowPosition.y].background2Type.Length > 13 && targetMap.mapTiles[windowPosition.x - 1][windowPosition.y].background2Type.Substring(0, 13).Equals("House-Window-")) {
                            string background2Type = targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type.Substring(12);

                            string windowWidthString = "-Single";
                            if(background2Type.Length >= 7) { windowWidthString = background2Type.Substring(0, 7); background2Type = background2Type.Substring(7); }

                            string windowSectionString = "";
                            if(background2Type.Length >= 5 && background2Type.Substring(0, 5).Equals("-Wide")) { windowSectionString = "-Wide"; background2Type = background2Type.Substring(5); }
                            else if(background2Type.Length >= 11 && background2Type.Substring(0, 11).Equals("-TripleWide")) { windowSectionString = "-TripleWide"; background2Type = background2Type.Substring(11); }
                            windowSectionString = "-TripleWide";

                            string windowRowString = "";
                            if(background2Type.Length > 0 && background2Type.Substring(1).Contains('-')) { windowRowString = background2Type.Substring(0, background2Type.Substring(1).IndexOf('-') + 1); background2Type = background2Type.Substring(windowRowString.Length); }
                            else if(background2Type.Length > 0) { windowRowString = background2Type; background2Type = ""; }

                            string windowColumnString = "";
                            if(background2Type.Length > 0) { windowColumnString = background2Type; background2Type = background2Type.Substring(windowColumnString.Length); }
                            windowColumnString = "-Middle";
                            if(!(windowPosition.x + 1 >= 0 && windowPosition.x + 1 < targetMap.mapTiles.Count && targetMap.mapTiles[windowPosition.x + 1][windowPosition.y].background2Type.Length > 13 && targetMap.mapTiles[windowPosition.x + 1][windowPosition.y].background2Type.Substring(0, 13).Equals("House-Window-"))) {
                                windowColumnString = "-Right";
                                windowSectionString = "-Wide";
                            }

                            for(int windowIndex = 0; windowIndex < windowHeight; windowIndex++) {
                                if(windowPosition.y + windowIndex >= 0 && windowPosition.y + windowIndex < targetMap.mapTiles[0].Count) {
                                    if(windowIndex == 2 || (windowIndex == 1 && windowHeight == 2)) windowRowString = "-Top";
                                    else if(windowIndex == 1 && windowHeight > 2) windowRowString = "-Middle";

                                    if(targetMap.mapTiles[windowPosition.x][windowPosition.y + windowIndex].foreground2Type.Length >= 12 && targetMap.mapTiles[windowPosition.x][windowPosition.y + windowIndex].foreground2Type.Substring(0, 12).Equals("House-Window"))
                                        targetMap.mapTiles[windowPosition.x][windowPosition.y + windowIndex].foreground2Type = "House-Window" + windowWidthString + windowSectionString + windowRowString + windowColumnString;
                                    else
                                        targetMap.mapTiles[windowPosition.x][windowPosition.y + windowIndex].background2Type = "House-Window" + windowWidthString + windowSectionString + windowRowString + windowColumnString;
                                    
                                    string leftWindowColumnString = windowColumnString;
                                    string leftWindowSectionString = windowSectionString;
                                    if(!(targetMap.mapTiles[windowPosition.x - 2][windowPosition.y + windowIndex].background2Type.Length > 13 && targetMap.mapTiles[windowPosition.x - 2][windowPosition.y + windowIndex].background2Type.Substring(0, 13).Equals("House-Window-"))
                                    && !(targetMap.mapTiles[windowPosition.x - 2][windowPosition.y + windowIndex].foreground2Type.Length > 13 && targetMap.mapTiles[windowPosition.x - 2][windowPosition.y + windowIndex].foreground2Type.Substring(0, 13).Equals("House-Window-"))) {
                                        leftWindowColumnString = "-Left";
                                        leftWindowSectionString = "-Wide";
                                    }

                                    if(targetMap.mapTiles[windowPosition.x - 1][windowPosition.y + windowIndex].foreground2Type.Length >= 12 && targetMap.mapTiles[windowPosition.x - 1][windowPosition.y + windowIndex].foreground2Type.Substring(0, 12).Equals("House-Window"))
                                        targetMap.mapTiles[windowPosition.x - 1][windowPosition.y + windowIndex].foreground2Type = "House-Window" + windowWidthString + leftWindowSectionString + windowRowString + leftWindowColumnString;
                                    else
                                        targetMap.mapTiles[windowPosition.x - 1][windowPosition.y + windowIndex].background2Type = "House-Window" + windowWidthString + leftWindowSectionString + windowRowString + leftWindowColumnString;
                                }
                            }
                        }

                        windowPosition.x -= windowSpacing;
                        if(windowWidth > 1) windowPosition.x += 1;
                    }
                }
            }
        }
    }

    public static void CreateDoor(Map targetMap, HouseInitData houseInitData, Vector2Int doorPosition, string targetDoorSide, bool canHaveDoubleDoors)
    {
        Vector2Int firstDoorPosition = doorPosition;

        // Draw Door(s) //
        if(doorPosition.x >= 0 && doorPosition.x < targetMap.mapTiles.Count
        && doorPosition.y >= 0 && doorPosition.y < targetMap.mapTiles[0].Count)
            targetMap.mapTiles[doorPosition.x][doorPosition.y].background2Type = "House-Door-Bottom-" + targetDoorSide + "-Closed";
        if(doorPosition.x >= 0 && doorPosition.x < targetMap.mapTiles.Count
        && doorPosition.y + 1 >= 0 && doorPosition.y + 1< targetMap.mapTiles[0].Count)
            targetMap.mapTiles[doorPosition.x][doorPosition.y + 1].background2Type = "House-Door-Top-" + targetDoorSide + "-Closed";

        houseInitData.doorCoordinates = new Vector2Int(doorPosition.x, doorPosition.y - 1);

        if(canHaveDoubleDoors
        && ((targetDoorSide.Equals("Left") && houseInitData.leftWingSize.x >= 3) || (targetDoorSide.Equals("Right") && houseInitData.rightWingSize.x >= 3) || (houseInitData.leftWingSize.x == -1 && houseInitData.rightWingSize.x == -1 && houseInitData.size.x >= 4))
        && (Random.Range(0, 2) == 0 || (canHaveDoubleDoors && houseInitData.IsMansionSized()))) {
            string targetDoorOppositeSide = "";
            if(targetDoorSide.Equals("Left")) { targetDoorOppositeSide = "Right"; doorPosition.x += 1; }
            else { targetDoorOppositeSide = "Left"; doorPosition.x -= 1; }

            if(doorPosition.x >= 0 && doorPosition.x < targetMap.mapTiles.Count
            && doorPosition.y >= 0 && doorPosition.y < targetMap.mapTiles[0].Count)
                targetMap.mapTiles[doorPosition.x][doorPosition.y].background2Type = "House-Door-Bottom-" + targetDoorOppositeSide + "-Closed";
            if(doorPosition.x >= 0 && doorPosition.x < targetMap.mapTiles.Count
            && doorPosition.y + 1 >= 0 && doorPosition.y + 1< targetMap.mapTiles[0].Count)
                targetMap.mapTiles[doorPosition.x][doorPosition.y + 1].background2Type = "House-Door-Top-" + targetDoorOppositeSide + "-Closed";
        }
    }

    public static void CreateWindow(Map targetMap, HouseInitData houseInitData, Vector2Int windowPosition, int windowWidth, int windowHeight, string targetSide, int targetWallWidth)
    {
        string windowHeightSizeString = "Single";
        if(windowHeight == 2) windowHeightSizeString = "Double";
        else if(windowHeight == 3) windowHeightSizeString = "Triple";

        string background1Type = targetMap.mapTiles[windowPosition.x][windowPosition.y].background1Type;
        string background2Type = targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type;
        string foreground1Type = targetMap.mapTiles[windowPosition.x][windowPosition.y].foreground1Type;
        string foreground3Type = targetMap.mapTiles[windowPosition.x][windowPosition.y].foreground3Type;

        string windowSectionString = "";
        string rightSideBackground1Type = "";
        string rightSideBackground2Type = "";
        string rightSideForeground1Type = "";
        string rightSideForeground3Type = "";
        if(windowPosition.x + 1 >= 0 && windowPosition.x + 1 < targetMap.mapTiles.Count && windowPosition.y >= 0 && windowPosition.y < targetMap.mapTiles[0].Count) {
            rightSideBackground1Type = targetMap.mapTiles[windowPosition.x + 1][windowPosition.y].background1Type;
            rightSideBackground2Type = targetMap.mapTiles[windowPosition.x + 1][windowPosition.y].background2Type;
            rightSideForeground1Type = targetMap.mapTiles[windowPosition.x + 1][windowPosition.y].foreground1Type;
            rightSideForeground3Type = targetMap.mapTiles[windowPosition.x + 1][windowPosition.y].foreground3Type;
        }

        bool leftSideIgnoreCheck = (background2Type.Length >= 11 && background2Type.Substring(0, 11).Equals("House-Door-")) || background1Type.Equals("House-Wall-Top-Side") || background1Type.Equals("House-Wall-Top-Side-Seamless") || background1Type.Equals("House-Wall-Bottom-Side-Single") || background1Type.Equals("House-Roof-Angle-Bottom-Right-Wall") || background1Type.Equals("House-Roof-Angle-Middle-Right") || foreground1Type.Equals("House-Wall-Top-Side") || foreground1Type.Equals("House-Wall-Top-Side-Seamless") || foreground1Type.Equals("House-Wall-Bottom-Side-Single") || foreground1Type.Equals("House-Roof-Angle-Bottom-Right-Wall") || foreground1Type.Equals("House-Roof-Angle-Middle-Right") || foreground3Type.Equals("House-Roof-Angle-Middle-Right") || foreground3Type.Equals("House-Roof-Angle-Bottom-Right-NoWall") || foreground3Type.Equals("House-Roof-Angle-Bottom-Right-Roof");
        bool rightSideIgnoreCheck = (rightSideBackground2Type.Length >= 11 && rightSideBackground2Type.Substring(0, 11).Equals("House-Door-")) || rightSideBackground1Type.Equals("House-Wall-Top-Side") || rightSideBackground1Type.Equals("House-Wall-Top-Side-Seamless") || rightSideBackground1Type.Equals("House-Wall-Bottom-Side-Single") || rightSideBackground1Type.Equals("House-Roof-Angle-Bottom-Left-Wall") || rightSideBackground1Type.Equals("House-Roof-Angle-Middle-Left") || rightSideBackground1Type.Equals("House-Wall-Top-Side") || rightSideBackground1Type.Equals("House-Wall-Top-Side-Seamless") || rightSideBackground1Type.Equals("House-Wall-Bottom-Side-Single") || rightSideBackground1Type.Equals("House-Roof-Angle-Bottom-Right-Wall") || rightSideBackground1Type.Equals("House-Roof-Angle-Middle-Right") || rightSideForeground1Type.Equals("House-Roof-Angle-Middle-Left") || rightSideForeground3Type.Equals("House-Roof-Angle-Middle-Left") || rightSideForeground3Type.Equals("House-Roof-Angle-Bottom-Left-NoWall") || rightSideForeground3Type.Equals("House-Roof-Angle-Bottom-Left-Roof");

        // Bottom Window //
        if(windowPosition.x >= 0 && windowPosition.x < targetMap.mapTiles.Count
        && windowPosition.y >= 0 && windowPosition.y < targetMap.mapTiles[0].Count
        && !(windowWidth == 1 && leftSideIgnoreCheck)
        && !(windowWidth > 1 && leftSideIgnoreCheck && rightSideIgnoreCheck)
        && !(targetWallWidth > 4 && ((background2Type.Length >= 11 && background2Type.Substring(0, 11).Equals("House-Door-")) || (rightSideBackground2Type.Length >= 11 && rightSideBackground2Type.Substring(0, 11).Equals("House-Door-"))))) {
            if(windowHeight > 1) windowSectionString = "-Bottom";

            if(windowWidth == 1 || leftSideIgnoreCheck || rightSideIgnoreCheck) {
                if(leftSideIgnoreCheck)
                    windowPosition.x += 1;
                if(windowPosition.x >= 0 && windowPosition.x < targetMap.mapTiles.Count && windowPosition.y >= 0 && windowPosition.y < targetMap.mapTiles[0].Count) {
                    if(targetMap.mapTiles[windowPosition.x][windowPosition.y].foreground1Type.Equals(""))
                        targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type = "House-Window-" + windowHeightSizeString + windowSectionString;
                    else
                        targetMap.mapTiles[windowPosition.x][windowPosition.y].foreground2Type = "House-Window-" + windowHeightSizeString + windowSectionString;
                }
            }
            else if(windowPosition.x + 1 >= 0 && windowPosition.x + 1 < targetMap.mapTiles.Count && windowPosition.y >= 0 && windowPosition.y < targetMap.mapTiles[0].Count) {
                if(targetMap.mapTiles[windowPosition.x][windowPosition.y].foreground1Type.Equals("")) {
                    targetMap.mapTiles[windowPosition.x][windowPosition.y].background2Type = "House-Window-" + windowHeightSizeString + "-Wide" + windowSectionString + "-Left";
                    targetMap.mapTiles[windowPosition.x + 1][windowPosition.y].background2Type = "House-Window-" + windowHeightSizeString + "-Wide" + windowSectionString + "-Right";
                } else {
                    targetMap.mapTiles[windowPosition.x][windowPosition.y].foreground2Type = "House-Window-" + windowHeightSizeString + "-Wide" + windowSectionString + "-Left";
                    targetMap.mapTiles[windowPosition.x + 1][windowPosition.y].foreground2Type = "House-Window-" + windowHeightSizeString + "-Wide" + windowSectionString + "-Right";
                }
            }
        }

        // Middle Window //
        if(windowHeight > 1 && windowPosition.x >= 0 && windowPosition.x < targetMap.mapTiles.Count
        && windowPosition.y + 1 >= 0 && windowPosition.y + 1 < targetMap.mapTiles[0].Count
        && !(windowWidth == 1 && leftSideIgnoreCheck)
        && !(windowWidth > 1 && leftSideIgnoreCheck && rightSideIgnoreCheck)
        && !(targetWallWidth > 4 && ((background2Type.Length >= 11 && background2Type.Substring(0, 11).Equals("House-Door-")) || (rightSideBackground2Type.Length >= 11 && rightSideBackground2Type.Substring(0, 11).Equals("House-Door-"))))) {
            windowSectionString = "-Top";
            if(windowHeight > 2) windowSectionString = "-Middle";
            
            if(windowWidth == 1 || leftSideIgnoreCheck || rightSideIgnoreCheck) {
                if(targetMap.mapTiles[windowPosition.x][windowPosition.y + 1].foreground1Type.Equals(""))
                    targetMap.mapTiles[windowPosition.x][windowPosition.y + 1].background2Type = "House-Window-" + windowHeightSizeString + windowSectionString;
                else
                    targetMap.mapTiles[windowPosition.x][windowPosition.y + 1].foreground2Type = "House-Window-" + windowHeightSizeString + windowSectionString;
            }
            else if(windowPosition.x + 1 >= 0 && windowPosition.x + 1 < targetMap.mapTiles.Count && windowPosition.y + 1 >= 0 && windowPosition.y + 1 < targetMap.mapTiles[0].Count) {
                if(targetMap.mapTiles[windowPosition.x][windowPosition.y + 1].foreground1Type.Equals("")) {
                    targetMap.mapTiles[windowPosition.x][windowPosition.y + 1].background2Type = "House-Window-" + windowHeightSizeString + "-Wide" + windowSectionString + "-Left";
                    targetMap.mapTiles[windowPosition.x + 1][windowPosition.y + 1].background2Type = "House-Window-" + windowHeightSizeString + "-Wide" + windowSectionString + "-Right";
                } else {
                    targetMap.mapTiles[windowPosition.x][windowPosition.y + 1].foreground2Type = "House-Window-" + windowHeightSizeString + "-Wide" + windowSectionString + "-Left";
                    targetMap.mapTiles[windowPosition.x + 1][windowPosition.y + 1].foreground2Type = "House-Window-" + windowHeightSizeString + "-Wide" + windowSectionString + "-Right";
                }
            }
        }

        // Top Window //
        if(windowHeight > 2 && windowPosition.x >= 0 && windowPosition.x < targetMap.mapTiles.Count
        && windowPosition.y + 2 >= 0 && windowPosition.y + 2 < targetMap.mapTiles[0].Count
        && !(windowWidth == 1 && leftSideIgnoreCheck)
        && !(windowWidth > 1 && leftSideIgnoreCheck && rightSideIgnoreCheck)
        && !(targetWallWidth > 4 && ((background2Type.Length >= 11 && background2Type.Substring(0, 11).Equals("House-Door-")) || (rightSideBackground2Type.Length >= 11 && rightSideBackground2Type.Substring(0, 11).Equals("House-Door-"))))) {
            if(windowWidth == 1 || leftSideIgnoreCheck || rightSideIgnoreCheck) {
                if(targetMap.mapTiles[windowPosition.x][windowPosition.y + 2].foreground1Type.Equals(""))
                    targetMap.mapTiles[windowPosition.x][windowPosition.y + 2].background2Type = "House-Window-" + windowHeightSizeString + "-Top";
                else
                    targetMap.mapTiles[windowPosition.x][windowPosition.y + 2].foreground2Type = "House-Window-" + windowHeightSizeString + "-Top";
            }
            else if(windowPosition.x + 1 >= 0 && windowPosition.x + 1 < targetMap.mapTiles.Count && windowPosition.y + 2 >= 0 && windowPosition.y + 2 < targetMap.mapTiles[0].Count) {
                if(targetMap.mapTiles[windowPosition.x][windowPosition.y + 2].foreground1Type.Equals("")) {
                    targetMap.mapTiles[windowPosition.x][windowPosition.y + 2].background2Type = "House-Window-" + windowHeightSizeString + "-Wide-Top-Left";
                    targetMap.mapTiles[windowPosition.x + 1][windowPosition.y + 2].background2Type = "House-Window-" + windowHeightSizeString + "-Wide-Top-Right";
                } else {
                    targetMap.mapTiles[windowPosition.x][windowPosition.y + 2].foreground2Type = "House-Window-" + windowHeightSizeString + "-Wide-Top-Left";
                    targetMap.mapTiles[windowPosition.x + 1][windowPosition.y + 2].foreground2Type = "House-Window-" + windowHeightSizeString + "-Wide-Top-Right";
                }
            }
        }
    }

    public static TilemapObject CreateTree(Map targetMap, Vector2Int treeCoordinates)
    {
        TilemapObject treeObject = new TilemapObject("Tree", treeCoordinates, new Vector2Int(2, 1), new Vector2Int(-1, 3), new Vector2Int(4, 5));

        targetMap.mapTiles[treeCoordinates.x][treeCoordinates.y].background1Type = "Tree-1-Bottom";
        targetMap.mapTiles[treeCoordinates.x][treeCoordinates.y].canPass = false;

        if(treeCoordinates.x + 1 < targetMap.mapTiles.Count) {
            targetMap.mapTiles[treeCoordinates.x + 1][treeCoordinates.y].background1Type = "Tree-1-Bottom (Right Side)";
            targetMap.mapTiles[treeCoordinates.x + 1][treeCoordinates.y].canPass = false;
        }

        float hue = Mathf.Lerp(0.025f, 0.125f, Random.Range(0.0f, 1.0f));
        float saturation = Random.Range(0.50f, 0.70f);
        float value = Random.Range(0.45f, 0.70f);
        Color treeTrunkColor = Color.HSVToRGB(hue, saturation, value);

        treeObject.colorList.Add("Tree Trunk", treeTrunkColor);

        hue = Mathf.Lerp(0.125f, 0.525f, Random.Range(0.0f, 1.0f));
        saturation = Random.Range(0.50f, 0.825f);
        value = Random.Range(0.50f, 0.825f);
        Color treeTopColor = Color.HSVToRGB(hue, saturation, value);

        treeObject.colorList.Add("Tree Top", treeTopColor);

        treeObject.tilemapObjectInitDataList = new List<TilemapObjectInitData>();

        TilemapObjectInitData trunkObjectInitData = new TilemapObjectInitData("Trunk Image", "Tree-1_Top", treeTrunkColor);
        treeObject.tilemapObjectInitDataList.Add(trunkObjectInitData);

        TilemapObjectInitData treeTopObjectInitData = new TilemapObjectInitData("Tree Top Image", "Tree-1-Top", treeTopColor);
        treeObject.tilemapObjectInitDataList.Add(treeTopObjectInitData);

        return treeObject;
    }

    public static bool IsRoofTile(string targetTileString)
    {
        if(targetTileString.Length >= 10 && (targetTileString.Substring(0, 10).Equals("House-Roof") || targetTileString.Substring(0, 10).Equals("House-Sect") || targetTileString.Substring(0, 10).Equals("House-Inne") || targetTileString.Substring(0, 10).Equals("House-Oute")))
            return true;

        return false;
    }
}
