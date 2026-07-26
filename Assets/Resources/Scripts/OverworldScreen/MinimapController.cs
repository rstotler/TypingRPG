using UnityEngine;
using UnityEngine.Tilemaps;

public class MinimapController : MonoBehaviour
{
    public static GameObject minimapCamera;

    public static Vector3 defaultCameraPosition;

    void Start()
    {
        minimapCamera = GameObject.FindGameObjectWithTag("Minimap Camera").gameObject;

        defaultCameraPosition = minimapCamera.transform.localPosition;
    }

    public static void SetTile(Tile targetTile)
    {
        TileBase targetTileImage = Resources.Load<TileBase>("Images/UI/Tilesets/Tiles/Ground/Solid");
        Vector3Int targetCoordinates = new Vector3Int(targetTile.coordinates.x, targetTile.coordinates.y, 0);
        Color targetColor = new Color(0.0f, 0.0f, 0.0f);

        if(targetTile.groundType.Equals("Grass")) targetColor = new Color(0.0f, 0.70f, 0.0f);
        else if(targetTile.groundType.Equals("Path")) targetColor = new Color(0.30f, 0.40f, 0.20f);
        targetColor.g *= Random.Range(0.80f, 0.90f);
        
        // Debug //
        if(targetTile.groundType.Length >= 7 && targetTile.groundType.Substring(0, 6).Equals("Solid-")) {
            if(targetTile.groundType[targetTile.groundType.Length - 1].ToString().Equals("1")) targetColor = new Color(0.30f, 0.50f, 0.20f);
            else if(targetTile.groundType[targetTile.groundType.Length - 1].ToString().Equals("2")) targetColor = new Color(0.0f, 0.30f, 0.70f);
            else if(targetTile.groundType[targetTile.groundType.Length - 1].ToString().Equals("3")) targetColor = new Color(0.30f, 0.30f, 0.30f);
            else if(targetTile.groundType[targetTile.groundType.Length - 1].ToString().Equals("4")) targetColor = new Color(0.50f, 0.10f, 0.20f);
        }

        TilemapController.TILEMAP_MINIMAP.GetComponent<Tilemap>().SetTile(targetCoordinates, targetTileImage);
        TilemapController.TILEMAP_MINIMAP.GetComponent<Tilemap>().SetTileFlags(targetCoordinates, TileFlags.None);
        TilemapController.TILEMAP_MINIMAP.GetComponent<Tilemap>().SetColor(targetCoordinates, targetColor);
    }
}
