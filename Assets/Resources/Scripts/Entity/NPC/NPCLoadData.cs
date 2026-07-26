using System.Collections.Generic;
using UnityEngine;

public class NPCLoadData
{
    public Vector2Int initCoordinates;
    public Dictionary<string, List<Dialogue>> dialogueData;
    public Shop shopData;

    public NPCLoadData(Vector2Int initCoordinates, Dictionary<string, List<Dialogue>> dialogueData, Shop shopData)
    {
        this.initCoordinates = initCoordinates;
        this.dialogueData = dialogueData;
        this.shopData = shopData;
    }
}
