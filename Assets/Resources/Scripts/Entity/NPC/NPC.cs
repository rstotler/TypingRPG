using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public string mapLevel = "";
    public Vector2Int currentCoordinates = new Vector2Int(0, 0);

    Vector2Int targetMoveDirection = new Vector2Int(0, 0);
    Vector2 movementStartPosition;

    float moveCountdownTimeMin = 1.0f;
    float moveCountdownTimeMax = 7.0f;
    float moveCountdownTimer;
    float moveTimer = 1.0f;
    float moveSpeed = 3.0f;
    
    public DialogueSequence dialogueSequence = null;
    public Shop shopData = null;

    public void LoadNPCDialogue(Dictionary<string, List<Dialogue>> dialogueData)
    {
        DialogueSequence dialogue = new DialogueSequence();

        foreach(string dialogueLevel in dialogueData.Keys) {
            dialogue.dialogueList.Add(dialogueLevel, new List<Dialogue>());

            for(int ii = 0; ii < dialogueData[dialogueLevel].Count; ii++)
                dialogue.dialogueList[dialogueLevel].Add(new Dialogue(dialogueData[dialogueLevel][ii].message, dialogueData[dialogueLevel][ii].menuOptions, dialogue));
        }

        dialogueSequence = dialogue;
    }

    void Awake()
    {
        gameObject.name = "NPC";

        moveCountdownTimer = Random.Range(moveCountdownTimeMin, moveCountdownTimeMax);
    }

    void Update()
    {
        if(Map.initLevel.Equals("") && (moveCountdownTimer > 0.0 || moveTimer < 1.0)
        && OverworldLogic.currentActiveShop == null
        && OverworldInput.currentMenuInputLevel.Equals("Overworld"))
            UpdateMoveTimers();
    }

    public void Initialize(string mapLevel, NPCLoadData loadData, Tile targetTile)
    {
        this.mapLevel = mapLevel;

        currentCoordinates.x = loadData.initCoordinates.x;
        currentCoordinates.y = loadData.initCoordinates.y;

        Vector2 npcPos = OverworldLogic.centerCellPosition + currentCoordinates;
        gameObject.transform.localPosition = new Vector3(npcPos.x, npcPos.y + 0.50f, 0.0f);

        targetTile.currentNPC = this;
    }

    void UpdateMoveTimers()
    {
        // Wait Between Moving //
        if(moveCountdownTimer > 0.0 && !(OverworldLogic.currentActiveDialogue != null && OverworldLogic.currentActiveDialogue.npc == this)) {
            moveCountdownTimer -= Time.deltaTime;

            // Get Next Move Direction //
            if(moveCountdownTimer <= 0.0) {
                List<Vector2Int> moveDirectionList = new List<Vector2Int>() { new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(-1, 0) };
                while(moveDirectionList.Count > 0) {
                    Vector2Int targetMoveDirectionFromList = moveDirectionList[Random.Range(0, moveDirectionList.Count)];
                    Vector2Int finalMovePosition = currentCoordinates + targetMoveDirectionFromList;

                    if(finalMovePosition.x >= 0 && finalMovePosition.x < OverworldLogic.mapData[mapLevel].mapTiles.Count
                    && finalMovePosition.y >= 0 && finalMovePosition.y < OverworldLogic.mapData[mapLevel].mapTiles[finalMovePosition.x].Count) {
                        Tile targetTile = OverworldLogic.mapData[mapLevel].mapTiles[finalMovePosition.x][finalMovePosition.y];

                        if(targetTile.canPass && targetTile.currentNPC == null && targetTile.isDoor.Equals("")
                        && finalMovePosition != GameLogic.player.currentCoordinates
                        && finalMovePosition != GameLogic.player.currentCoordinates + GameLogic.player.targetMoveDirection) {
                            targetMoveDirection = targetMoveDirectionFromList;
                            break;
                        }
                    }

                    moveDirectionList.Remove(targetMoveDirectionFromList);
                }

                if(moveDirectionList.Count > 0) {
                    moveTimer = 0.0f;
                    movementStartPosition = gameObject.GetComponent<RectTransform>().anchoredPosition;
                    OverworldLogic.mapData[mapLevel].mapTiles[currentCoordinates.x + targetMoveDirection.x][currentCoordinates.y + targetMoveDirection.y].currentNPC = this;
                }
                else {
                    moveTimer = 1.0f;
                    moveCountdownTimer = Random.Range(1.0f, 5.0f);
                }
            }
        }

        // Move NPC //
        if(moveTimer < 1.0) {
            moveTimer += Time.deltaTime * moveSpeed;
            gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(movementStartPosition, movementStartPosition + targetMoveDirection, moveTimer);

            if(moveTimer >= 1.0) {
                OverworldLogic.mapData[mapLevel].mapTiles[currentCoordinates.x][currentCoordinates.y].currentNPC = null;
                currentCoordinates += targetMoveDirection;
                
                moveCountdownTimer = Random.Range(moveCountdownTimeMin, moveCountdownTimeMax);
            }
        }
    }
}
