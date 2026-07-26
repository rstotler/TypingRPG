using System.Collections.Generic;
using UnityEngine;

public class TilemapObject
{
    public string type;
    public Vector2Int coordinates;
    public Vector2Int size;
    public Vector2Int obstacleCheckCoordinates;
    public Vector2Int obstacleCheckSize;

    public List<TilemapObjectInitData> tilemapObjectInitDataList = null;

    public Dictionary<string, Color> colorList = new Dictionary<string, Color>();

    public TilemapObject(string type, Vector2Int coordinates, Vector2Int size, Vector2Int obstacleCheckCoordinates, Vector2Int obstacleCheckSize)
    {
        this.type = type;
        this.coordinates = coordinates;
        this.size = size;
        this.obstacleCheckCoordinates = obstacleCheckCoordinates;
        this.obstacleCheckSize = obstacleCheckSize;
    }

    public TilemapObject(string type, Vector2Int coordinates, Vector2Int size) : this(type, coordinates, size, new Vector2Int(-1, -1), new Vector2Int(-1, -1)) {}

    public bool ObstacleExists(Map mapData)
    {
        if(obstacleCheckSize.x != -1) {
            for(int y = coordinates.y + obstacleCheckCoordinates.y; y < coordinates.y + obstacleCheckCoordinates.y + obstacleCheckSize.y; y++) {
                for(int x = coordinates.x + obstacleCheckCoordinates.x; x < coordinates.x + obstacleCheckCoordinates.x + obstacleCheckSize.x; x++) {
                    if(x >= 0 && x < mapData.mapTiles.Count && y >= 0 && y < mapData.mapTiles[0].Count
                    && mapData.mapTiles[x][y].background2Type.Length >= 11 && mapData.mapTiles[x][y].background2Type.Substring(0, 11).Equals("House-Door-")) {
                        return true;
                    }
                }
            }
        }

        return false;
    }
}
