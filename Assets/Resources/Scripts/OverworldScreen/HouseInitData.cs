using UnityEngine;

public class HouseInitData
{
    public static int idCounter = 1;
    public int id;
    public Vector2Int coordinates;
    public Vector2Int size;
    public int roofDepth;
    public Vector2Int backRoomCoordinates;
    public Vector2Int backRoomSize;
    public Vector3Int leftWingSize;
    public Vector3Int rightWingSize;
    public string roofType;
    public Color roofMainColor = GenerateRoofColor();
    public Color roofAccentColor = GenerateRoofColor();
    public Vector2Int doorCoordinates;

    public HouseInitData()
    {
        id = idCounter++;
        coordinates = new Vector2Int(-1, -1);
        size = new Vector2Int(-1, -1);
        roofDepth = -1;
        backRoomCoordinates = new Vector2Int(-1, -1);
        backRoomSize = new Vector2Int(-1, -1);
        leftWingSize = new Vector3Int(-1, -1, -1);
        rightWingSize = new Vector3Int(-1, -1, -1);
        roofType = "Flat";
        doorCoordinates = new Vector2Int(-1, -1);
    }

    public void UpdateRoomData(Vector2Int targetCoordinates, bool isBackRoom)
    {
        if((isBackRoom && backRoomCoordinates.x == -1)
        || (!isBackRoom && coordinates.x == -1))
            CreateNewRoomData(targetCoordinates, isBackRoom);
        else
            UpdateSize(targetCoordinates, isBackRoom);
    }

    public void CreateNewRoomData(Vector2Int targetCoordinates, bool isBackRoom)
    {
        if(isBackRoom) {
            backRoomCoordinates = targetCoordinates;
            backRoomSize = new Vector2Int(1, 1);
        }
        else {
            coordinates = targetCoordinates;
            size = new Vector2Int(1, 1);
        }
    }

    public void UpdateSize(Vector2Int newTileCoordinates, bool isBackRoom)
    {
        if(isBackRoom) {
            if(newTileCoordinates.x > backRoomCoordinates.x) backRoomSize.x = 1 + (newTileCoordinates.x - backRoomCoordinates.x);
            if(newTileCoordinates.y > backRoomCoordinates.y) backRoomSize.y = 1 + (newTileCoordinates.y - backRoomCoordinates.y);
        }
        else {
            if(newTileCoordinates.x > coordinates.x) size.x = 1 + (newTileCoordinates.x - coordinates.x);
            if(newTileCoordinates.y > coordinates.y) size.y = 1 + (newTileCoordinates.y - coordinates.y);
        }
    }

    public void UpdateWidth(HouseInitData extraRoomInitData, string targetDirection)
    {
        if(targetDirection.Equals("Left")) {
            int extraWidthSize = coordinates.x - extraRoomInitData.coordinates.x;
            coordinates.x -= extraWidthSize;
            size.x += extraWidthSize;
        }
        else if(targetDirection.Equals("Right")) {
            int extraWidthSize = (extraRoomInitData.coordinates.x + extraRoomInitData.size.x) - (coordinates.x + size.x);
            size.x += extraWidthSize;
        }
    }

    public bool ContainsPoint(Vector2Int point)
    {
        if(point.x >= coordinates.x && point.x < coordinates.x + size.x
        && point.y >= coordinates.y && point.y < coordinates.y + size.y)
            return true;

        return false;
    }

    public Vector2Int GetCoordinates()
    {
        Vector2Int targetCoordinates = new Vector2Int(coordinates.x, coordinates.y);

        if(backRoomSize.x != -1)
            targetCoordinates = new Vector2Int(backRoomCoordinates.x, coordinates.y);

        return targetCoordinates;
    }

    public Vector2Int GetSize()
    {
        Vector2Int targetSize = new Vector2Int(size.x, size.y);

        if(backRoomSize.x != -1)
            targetSize = new Vector2Int(backRoomSize.x, backRoomSize.y + (size.x / 2));
        
        if(leftWingSize.x != -1) targetSize.x += leftWingSize.x;
        if(rightWingSize.x != -1) targetSize.x += rightWingSize.x;

        return targetSize;
    }

    public int GetRoofDepth()
    {
        int targetRoofDepth = roofDepth;

        if(backRoomSize.x == -1 && roofType.Equals("Angled")) targetRoofDepth = size.x / 2;
        else if(backRoomSize.x != -1 && roofType.Equals("Flat")) targetRoofDepth = (backRoomCoordinates.y + backRoomSize.y + ((size.x / 2) + (backRoomCoordinates.y - coordinates.y) + 1)) - (coordinates.y + GetSize().y);

        return targetRoofDepth;
    }

    public bool IsMansionSized()
    {
        return size.x * size.y > 72;
    }

    public static Color GenerateRoofColor()
    {
        float hue = Mathf.Lerp(0.0f, 0.225f, Random.Range(0.0f, 1.0f));
        float saturation = Random.Range(0.30f, 0.70f);
        float value = Random.Range(0.20f, 0.60f);

        Color targetColor = Color.HSVToRGB(hue, saturation, value);

        return targetColor;
    }
}
