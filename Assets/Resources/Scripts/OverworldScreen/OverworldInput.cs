using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OverworldInput : MonoBehaviour
{
    static List<List <string>> menuLevelList = new List<List<string>>() { new List<string>() { "Items", "Equip", "Cards" }, new List<string>() { "Magic", "Skills", "Runes" }, new List<string>() { "Status", "Config" }, new List<string>() { "Save", "Quit" } };
    public static Dictionary<string, List<TMP_AnimatedGradientController>> menuGradientControllers = new Dictionary<string, List<TMP_AnimatedGradientController>>();
    public static Dictionary<string, List<Vector3>> menuDefaultPositions = new Dictionary<string, List<Vector3>>();
    public static List<TMP_AnimatedGradientController> targetGradientControllerList = new List<TMP_AnimatedGradientController>();
    bool updateGradientControllers = false;

    public static string currentMenuInputLevel = "Overworld";
    public static string currentInput = "";
    public static string processOverworldMenuInput = "";

    public static List<int> selectedMenuLevelIndexList = new List<int>();
    public static List<int> selectedMenuLevelMasterIndexList = new List<int>();

    public static List<KeyCode> targetInputMoveDirections = new List<KeyCode>();

    public static int itemMenuIndex = 0;
    public static List<int> selectedItemList = new List<int>();
    public static List<int> selectedItemMasterList = new List<int>();
    Item itemMenuSelectedItem = null;

    public static int equipMenuSelectionIndex = 0;
    public static int equipMenuItemIndex = 0;
    public static List<Item> targetItemList = new List<Item>();

    public static int skillMenuIndex = 0;

    public static int runeMenuIndex = 0;
    public static int runeMenuSlotIndex = 0;

    void Start()
    {
        menuGradientControllers.Add("Overworld", new List<TMP_AnimatedGradientController>());
        for(int i = 0; i < menuLevelList.Count; i++) {
            TMP_AnimatedGradientController gradientController = OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(i).GetComponent<TMP_AnimatedGradientController>();
            menuGradientControllers["Overworld"].Add(gradientController);
            gradientController.transform.GetComponent<TMP_Text>().text = menuLevelList[i][0];
        }

        menuGradientControllers.Add("Overworld Area Menu Items", new List<TMP_AnimatedGradientController>());
        menuDefaultPositions.Add("Overworld Area Menu Rows", new List<Vector3>());
        for(int i = 0; i < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
            menuDefaultPositions["Overworld Area Menu Rows"].Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).localPosition);
            for(int ii = 0; ii < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).childCount; ii++) {
                TMP_AnimatedGradientController gradientController = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>();
                menuGradientControllers["Overworld Area Menu Items"].Add(gradientController);
            }
        }

        InitiateGradientControllers("Overworld");
    }

    void Update()
    {
        if(OverworldAreaMenu.Instance.resizeTimer == 1.0) {
            if(currentMenuInputLevel.Equals("Overworld")) {
                if(OverworldLogic.currentActiveShop != null)
                    Shop.GetInput();
                else {
                    if(Map.initLevel.Equals("")) {
                        if(OverworldLogic.currentActiveDialogue == null)
                            GetOverworldMovementInput();
                        if(GameLogic.player.moveTimer == 1.0) {
                            if(OverworldLogic.currentActiveDialogue == null) GetOverworldActivateEntityInput();
                            else if(MessageMenu.Instance.resizeTimer == 1.0 && OverworldLogic.currentActiveDialogue.currentDialogueIndex >= 0) OverworldLogic.currentActiveDialogue.GetInput();
                        }
                        if(OverworldLogic.currentActiveDialogue == null)
                            GetOverworldMenuInput();
                    }
                    GetOverworldMovementInputUp();
                }
            }

            else if(currentMenuInputLevel.Equals("Items"))
                GetItemsMenuInput();
            else if(currentMenuInputLevel.Equals("Equip"))
                GetEquipMenuInput();
            else if(currentMenuInputLevel.Equals("Cards"))
                GetCardsMenuInput();
            else if(currentMenuInputLevel.Equals("Skills"))
                GetSkillsMenuInput();
            else if(currentMenuInputLevel.Equals("Runes"))
                GetRunesMenuInput();
            else {
                if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace))
                    processOverworldMenuInput = "Overworld";
            }
        }
    }

    void GetOverworldMovementInput()
    {
        if(Input.GetKeyDown(KeyCode.LeftArrow) && !targetInputMoveDirections.Contains(KeyCode.LeftArrow))
            targetInputMoveDirections.Insert(0, KeyCode.LeftArrow);
        else if(Input.GetKeyDown(KeyCode.RightArrow) && !targetInputMoveDirections.Contains(KeyCode.RightArrow))
            targetInputMoveDirections.Insert(0, KeyCode.RightArrow);
        else if(Input.GetKeyDown(KeyCode.UpArrow) && !targetInputMoveDirections.Contains(KeyCode.UpArrow))
            targetInputMoveDirections.Insert(0, KeyCode.UpArrow);
        else if(Input.GetKeyDown(KeyCode.DownArrow) && !targetInputMoveDirections.Contains(KeyCode.DownArrow))
            targetInputMoveDirections.Insert(0, KeyCode.DownArrow);
    }

    void GetOverworldMovementInputUp()
    {
        if(Input.GetKeyUp(KeyCode.LeftArrow) && targetInputMoveDirections.Contains(KeyCode.LeftArrow))
            targetInputMoveDirections.Remove(KeyCode.LeftArrow);
        if(Input.GetKeyUp(KeyCode.RightArrow) && targetInputMoveDirections.Contains(KeyCode.RightArrow))
            targetInputMoveDirections.Remove(KeyCode.RightArrow);
        if(Input.GetKeyUp(KeyCode.UpArrow) && targetInputMoveDirections.Contains(KeyCode.UpArrow))
            targetInputMoveDirections.Remove(KeyCode.UpArrow);
        if(Input.GetKeyUp(KeyCode.DownArrow) && targetInputMoveDirections.Contains(KeyCode.DownArrow))
            targetInputMoveDirections.Remove(KeyCode.DownArrow);
    }

    void GetOverworldActivateEntityInput()
    {
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) {
            Vector2Int targetCoordinates = GameLogic.player.currentCoordinates;
            if(GameLogic.player.facingDirection.Equals("Right")) targetCoordinates.x += 1;
            else if(GameLogic.player.facingDirection.Equals("Up")) targetCoordinates.y += 1;
            else if(GameLogic.player.facingDirection.Equals("Left")) targetCoordinates.x -= 1;
            else if(GameLogic.player.facingDirection.Equals("Down")) targetCoordinates.y -= 1;

            if(targetCoordinates.x >= 0 && targetCoordinates.x < OverworldLogic.mapData[GameLogic.player.mapLevel].mapTiles.Count
            && targetCoordinates.y >= 0 && targetCoordinates.x < OverworldLogic.mapData[GameLogic.player.mapLevel].mapTiles[targetCoordinates.x].Count) {
                Tile targetTile = OverworldLogic.mapData[GameLogic.player.mapLevel].mapTiles[targetCoordinates.x][targetCoordinates.y];

                if(targetTile.currentNPC != null && targetTile.currentNPC.dialogueSequence != null)
                    MessageMenu.Instance.InitiateDialogueMessage(targetTile.currentNPC);
            }
        }
    }

    void GetOverworldMenuInput()
    {
        string previousInput = currentInput;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Return //
        else if(Input.GetKeyDown(KeyCode.Return)) {
            if(selectedMenuLevelIndexList.Count > 0) {
                processOverworldMenuInput = OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelIndexList[0]).GetComponent<TMP_Text>().text;
                currentInput = "";
                selectedMenuLevelIndexList.Clear();
                selectedMenuLevelMasterIndexList.Clear();

                // Reset Text Component Text (If Set To Alternative Text) //
                for(int i = 0; i < OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.childCount; i++) {
                    if(!OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(i).GetComponent<TMP_Text>().text.Equals(menuLevelList[i][0]))
                        OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(i).GetComponent<TMP_Text>().text = menuLevelList[i][0];
                }
            }
        }

        // Menu Input //
        else if(Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();

            // First Letter Input //
            if(currentInput.Length == 0) {
                for(int i = 0; i < menuLevelList.Count; i++) {
                    for(int ii = 0; ii < menuLevelList[i].Count; ii++) {
                        if(targetChar.Equals(menuLevelList[i][ii][0].ToString().ToLower())) {
                            selectedMenuLevelIndexList.Add(i);
                            selectedMenuLevelMasterIndexList.Add(i);

                            if(!targetGradientControllerList.Contains(menuGradientControllers["Overworld"][i]))
                                targetGradientControllerList.Add(menuGradientControllers["Overworld"][i]);

                            if(ii > 0)
                                OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(i).GetComponent<TMP_Text>().text = menuLevelList[i][ii];

                            if(currentInput.Length == 0)
                                currentInput = targetChar;
                        }
                    }
                }
            }

            // Not-First Letter Input //
            else {

                // See If Any Input Matches Currently Exist //
                bool noMatchesCheck = true;
                for(int i = 0; i < selectedMenuLevelIndexList.Count; i++) {
                    string targetMenuName = OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelIndexList[i]).GetComponent<TMP_Text>().text;

                    if((currentInput + targetChar).Equals(targetMenuName.Substring(0, currentInput.Length + 1).ToLower())) {
                        noMatchesCheck = false;
                        break;
                    }
                }

                // Parse Input, Add No-Longer Active Selected Items //
                List<int> removeIndexList = new List<int>();
                bool inputAdded = false;
                for(int i = 0; i < selectedMenuLevelIndexList.Count; i++) {
                    string targetMenuName = OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelIndexList[i]).GetComponent<TMP_Text>().text;

                    if(currentInput.Length < targetMenuName.Length
                    && (currentInput + targetChar).Equals(targetMenuName.Substring(0, currentInput.Length + 1).ToLower())) {
                        if(!inputAdded)
                            inputAdded = true;
                        if((currentInput + targetChar).Equals(targetMenuName.ToLower())) {
                            processOverworldMenuInput = targetMenuName;
                            currentInput = "";

                            if(!OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelIndexList[i]).GetComponent<TMP_Text>().text.Equals(menuLevelList[selectedMenuLevelIndexList[i]][0])) {
                                OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelIndexList[i]).GetComponent<TMP_Text>().text = menuLevelList[selectedMenuLevelIndexList[i]][0];
                                menuGradientControllers["Overworld"][selectedMenuLevelIndexList[i]].ApplyToSubstring(0, 0);
                            }

                            selectedMenuLevelIndexList.Clear();
                            selectedMenuLevelMasterIndexList.Clear();
                        }
                    }
                    else if(!noMatchesCheck) {
                        removeIndexList.Add(selectedMenuLevelIndexList[i]);

                        if(!OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelIndexList[i]).GetComponent<TMP_Text>().text.Equals(menuLevelList[selectedMenuLevelIndexList[i]][0]))
                            OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelIndexList[i]).GetComponent<TMP_Text>().text = menuLevelList[selectedMenuLevelIndexList[i]][0];
                    }
                }

                // Remove No-Longer Active Selected Items & Gradient Controllers //
                for(int i = removeIndexList.Count - 1; i >= 0; i--) {
                    menuGradientControllers["Overworld"][removeIndexList[i]].ApplyToSubstring(0, 0);
                    targetGradientControllerList.Remove(menuGradientControllers["Overworld"][removeIndexList[i]]);

                    selectedMenuLevelIndexList.Remove(removeIndexList[i]);
                }

                if(inputAdded && processOverworldMenuInput.Equals("")) currentInput += targetChar;
            }
        }

        // Backspace (Hold) //
        GameOptions.backspaceTick -= Time.deltaTime * GameOptions.backspaceSpeed;
        if(Input.GetKey(KeyCode.Backspace)) {
            if(GameOptions.backspaceTick <= 0.0) {
                GameOptions.backspaceTick = 1.0f;

                if(currentInput.Length > 0) {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);

                    if(currentInput.Length == 0) {

                        // Revert Menu Text //
                        for(int i = 0; i < OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.childCount; i++) {
                            string currentMenuText = OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(i).GetComponent<TMP_Text>().text;

                            if(selectedMenuLevelIndexList.Contains(i)
                            && !currentMenuText.Equals(menuLevelList[i][0]))
                                OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(i).GetComponent<TMP_Text>().text = menuLevelList[i][0];
                        }

                        selectedMenuLevelIndexList.Clear();
                        selectedMenuLevelMasterIndexList.Clear();
                    }

                    else {

                        // Re-Add Previous Gradient Controllers //
                        for(int i = 0; i < selectedMenuLevelMasterIndexList.Count; i++) {
                            int submenuIndex = -1;
                            for(int ii = 0; ii < menuLevelList[selectedMenuLevelMasterIndexList[i]].Count; ii++) {
                                if(currentInput.Equals(menuLevelList[selectedMenuLevelMasterIndexList[i]][ii].Substring(0, currentInput.Length).ToLower())) {
                                    submenuIndex = ii;
                                    break;
                                }
                            }

                            if(submenuIndex >= 0) {
                                string targetMenuName = menuLevelList[selectedMenuLevelMasterIndexList[i]][submenuIndex];

                                if(!selectedMenuLevelIndexList.Contains(selectedMenuLevelMasterIndexList[i])
                                && currentInput.Length <= targetMenuName.Length
                                && currentInput.Equals(targetMenuName.Substring(0, currentInput.Length).ToLower())) {
                                    selectedMenuLevelIndexList.Add(selectedMenuLevelMasterIndexList[i]);

                                    // Reset Text Component Text (If Set To Alternative Text) //
                                    if(currentInput.Equals(menuLevelList[selectedMenuLevelMasterIndexList[i]][submenuIndex].Substring(0, currentInput.Length).ToLower())
                                    && !OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelMasterIndexList[i]).GetComponent<TMP_Text>().text.Equals(menuLevelList[selectedMenuLevelMasterIndexList[i]][submenuIndex]))
                                        OverworldUI.UTILITY_SCREEN_TEXT_OBJECTS.transform.GetChild(selectedMenuLevelMasterIndexList[i]).GetComponent<TMP_Text>().text = menuLevelList[selectedMenuLevelMasterIndexList[i]][submenuIndex];

                                    TMP_AnimatedGradientController gradientController = menuGradientControllers["Overworld"][selectedMenuLevelMasterIndexList[i]];
                                    if(!targetGradientControllerList.Contains(gradientController))
                                        targetGradientControllerList.Add(gradientController);
                                }
                            }
                        }
                    }
                }
            }
        }
        
        // Update Text Gradient //
        if(currentInput != previousInput) {
            for(int i = 0; i < targetGradientControllerList.Count; i++)
                targetGradientControllerList[i].ApplyToSubstring(0, currentInput.Length);

            if(currentInput.Length == 0)
                targetGradientControllerList.Clear();
        }
    }

    void GetItemsMenuInput()
    {
        string previousInput = currentInput;
        Item currentUseItem = null;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Return //
        else if(Input.GetKeyDown(KeyCode.Return)) {
            if(currentInput.Length > 0
            && selectedItemList.Count > 0
            && selectedItemList[0] < GameLogic.player.itemList.Count) {
                Item targetUseItem = GameLogic.player.itemList[selectedItemList[0]];
                GameLogic.player.RemoveItemFromInventory(targetUseItem);

                currentInput = "";
                selectedItemList.Clear();
                selectedItemMasterList.Clear();

                // Blank End Line Check //
                int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                int maxItemLineIndex = 0;
                if(GameLogic.player.itemList.Count > maxMenuItems)
                    maxItemLineIndex = (GameLogic.player.itemList.Count - maxMenuItems + 1) / 2;
                if(itemMenuIndex > 0 && itemMenuIndex == maxItemLineIndex + 1)
                    itemMenuIndex = maxItemLineIndex;

                OverworldTertiaryMenu.Instance.gameObject.SetActive(false);
                OverworldAreaMenu.Instance.LoadItemMenuData();
            }
        }

        // Up/Down Arrows //
        else if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) {
            int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
            int maxItemLineIndex = 0;
            int previousIndex = itemMenuIndex;
            if(GameLogic.player.itemList.Count > maxMenuItems)
                maxItemLineIndex = (GameLogic.player.itemList.Count - maxMenuItems + 1) / OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;

            if(Input.GetKeyDown(KeyCode.UpArrow) && itemMenuIndex > 0)
                itemMenuIndex -= 1;
            else if(Input.GetKeyDown(KeyCode.DownArrow) && itemMenuIndex < maxItemLineIndex)
                itemMenuIndex += 1;

            if(previousIndex != itemMenuIndex) {
                targetGradientControllerList.Clear();
                OverworldAreaMenu.Instance.LoadItemMenuData();

                for(int i = 0; i < menuGradientControllers["Overworld Area Menu Items"].Count; i++) {
                    int targetItemIndex = (itemMenuIndex * 2) + i;

                    if(targetItemIndex < GameLogic.player.itemList.Count
                    && GameLogic.player.itemList[targetItemIndex].IsUsable()
                    && currentInput.Length < GameLogic.player.itemList[targetItemIndex].nameRaw.Length
                    && currentInput.Equals(GameLogic.player.itemList[targetItemIndex].nameRaw.Substring(0, currentInput.Length).ToLower())
                    && !targetGradientControllerList.Contains(menuGradientControllers["Overworld Area Menu Items"][i]))
                        targetGradientControllerList.Add(menuGradientControllers["Overworld Area Menu Items"][i]);
                }

                updateGradientControllers = true;
            }
        }

        // Menu Input //
        else if(Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();

            // First Letter Input //
            if(currentInput.Length == 0) {
                for(int i = 0; i < GameLogic.player.itemList.Count; i++) {
                    if(targetChar.Equals(GameLogic.player.itemList[i].nameRaw[0].ToString().ToLower())
                    && GameLogic.player.itemList[i].IsUsable()) {
                        int targetItemSkillMenuRow = i / 2;
                        selectedItemList.Add(i);
                        selectedItemMasterList.Add(i);

                        // Do Not Move Item Menu Index //
                        if((targetItemSkillMenuRow >= itemMenuIndex)
                        && (targetItemSkillMenuRow < itemMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount)) {
                            int textElementRow = targetItemSkillMenuRow - itemMenuIndex;
                            int textElementColumn = i % 2;

                            if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                            && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount)
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                        }

                        // Move Menu Index //
                        else if(currentInput.Length == 0) {
                            int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                            int maxItemLineIndex = 0;
                            if(GameLogic.player.itemList.Count > maxMenuItems)
                                maxItemLineIndex = (GameLogic.player.itemList.Count - maxMenuItems + 1) / OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;

                            int newItemMenuIndex = i / 2;
                            if(i >= maxMenuItems)
                                newItemMenuIndex = (i + 1 - maxMenuItems + 1) / 2;
                            if(newItemMenuIndex > maxItemLineIndex)
                                newItemMenuIndex = maxItemLineIndex;
                            else if(newItemMenuIndex < 0)
                                newItemMenuIndex = 0;

                            if(newItemMenuIndex != itemMenuIndex) {
                                itemMenuIndex = newItemMenuIndex;
                                OverworldAreaMenu.Instance.LoadItemMenuData();

                                int textElementRow = targetItemSkillMenuRow - newItemMenuIndex;
                                int textElementColumn = i % 2;

                                if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                                && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                                    OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                                    targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                                }
                            }
                        }

                        if(currentInput.Length == 0)
                            currentInput = targetChar;
                    }
                }
            }

            // Not-First Letter Input //
            else {

                // See If Any Input Matches Currently Exist //
                bool noMatchesCheck = true;
                for(int i = 0; i < selectedItemList.Count; i++) {
                    if((currentInput + targetChar).Equals(GameLogic.player.itemList[selectedItemList[i]].nameRaw.Substring(0, currentInput.Length + 1).ToLower())) {
                        noMatchesCheck = false;
                        break;
                    }
                }

                // Parse Input, Add No-Longer Active Selected Items, Add Target Gradient Controllers //
                List<int> removeIndexList = new List<int>();
                bool inputAdded = false;
                for(int i = 0; i < selectedItemMasterList.Count; i++) {
                    if(selectedItemList.Contains(selectedItemMasterList[i])) {
                        int targetItemIndex = selectedItemMasterList[i];
                        string targetItemName = GameLogic.player.itemList[targetItemIndex].nameRaw;

                        if(currentInput.Length < targetItemName.Length
                        && targetChar.Equals(targetItemName[currentInput.Length].ToString().ToLower())) {
                            if(!inputAdded)
                                inputAdded = true;
                            if((currentInput + targetChar).Equals(targetItemName.ToLower()))
                                currentUseItem = GameLogic.player.itemList[targetItemIndex];
                        }
                        else if(!noMatchesCheck)
                            removeIndexList.Add(targetItemIndex);
                    }
                }

                // Remove No-Longer Active Selected Items & Gradient Controllers //
                for(int i = removeIndexList.Count - 1; i >= 0; i--) {
                    int targetItemSkillMenuRow = removeIndexList[i] / 2;
                    int textElementRow = targetItemSkillMenuRow - itemMenuIndex;
                    int textElementColumn = removeIndexList[i] % 2;

                    if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                    && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        targetGradientControllerList.Remove(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                    }

                    selectedItemList.Remove(removeIndexList[i]);
                }

                if(inputAdded) currentInput += targetChar;

                // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                if(inputAdded) RefocusToSelectedItemMenuItem();
            }

            // Update Selected Item (Tertiary) Menu //
            if(selectedItemList.Count > 0 && (itemMenuSelectedItem == null || itemMenuSelectedItem.num != GameLogic.player.itemList[selectedItemList[0]].num))
                OverworldTertiaryMenu.Instance.LoadSelectedItemMenu(GameLogic.player.itemList[selectedItemList[0]]);

            // Use Item Check //
            if(currentUseItem != null) {
                currentInput = "";
                selectedItemList.Clear();
                selectedItemMasterList.Clear();

                GameLogic.player.RemoveItemFromInventory(currentUseItem);

                // Blank End Line Check //
                int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                int maxItemLineIndex = 0;
                if(GameLogic.player.itemList.Count > maxMenuItems)
                    maxItemLineIndex = (GameLogic.player.itemList.Count - maxMenuItems + 1) / 2;
                if(itemMenuIndex > 0 && itemMenuIndex == maxItemLineIndex + 1)
                    itemMenuIndex = maxItemLineIndex;

                OverworldTertiaryMenu.Instance.gameObject.SetActive(false);
                OverworldAreaMenu.Instance.LoadItemMenuData();
            }
        }

        // Backspace (Hold) //
        GameOptions.backspaceTick -= Time.deltaTime * GameOptions.backspaceSpeed;
        if(Input.GetKey(KeyCode.Backspace)) {
            if(GameOptions.backspaceTick <= 0.0) {
                GameOptions.backspaceTick = 1.0f;

                if(currentInput.Length > 0) {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);

                    if(currentInput.Length == 0) {
                        selectedItemList.Clear();
                        selectedItemMasterList.Clear();

                        if(OverworldTertiaryMenu.Instance.gameObject.activeInHierarchy)
                            OverworldTertiaryMenu.Instance.gameObject.SetActive(false);
                    }

                    else {

                        // Re-Add Previous Gradient Controllers //
                        for(int i = 0; i < selectedItemMasterList.Count; i++) {
                            if(!selectedItemList.Contains(selectedItemMasterList[i])
                            && currentInput.Length <= GameLogic.player.itemList[selectedItemMasterList[i]].nameRaw.Length
                            && currentInput.Equals(GameLogic.player.itemList[selectedItemMasterList[i]].nameRaw.Substring(0, currentInput.Length).ToLower())) {
                                selectedItemList.Add(selectedItemMasterList[i]);

                                int targetItemSkillMenuRow = selectedItemMasterList[i] / 2;
                                int textElementRow = targetItemSkillMenuRow - itemMenuIndex;
                                int textElementColumn = selectedItemMasterList[i] % 2;

                                if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                                && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                                    if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                                        targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                                }
                            }
                        }

                        // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                        RefocusToSelectedItemMenuItem();
                    }
                }

                else
                    processOverworldMenuInput = "Overworld";
            }
        }

        // Update Text Gradient //
        if(!currentInput.Equals(previousInput) || updateGradientControllers) {
            for(int i = 0; i < targetGradientControllerList.Count; i++)
                targetGradientControllerList[i].ApplyToSubstring(0, currentInput.Length);

            if(currentInput.Length == 0)
                targetGradientControllerList.Clear();

            if(updateGradientControllers)
                updateGradientControllers = false;
        }
    }

    void GetEquipMenuInput()
    {
        string previousInput = currentInput;
        Item currentEquipItem = null;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Return //
        else if(Input.GetKeyDown(KeyCode.Return)) {

            // Enter Current Input //
            if(!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl)) {
                if(currentInput.Length > 0
                && selectedItemList.Count > 0
                && selectedItemList[0] < targetItemList.Count) {
                    Item targetEquipItem = targetItemList[selectedItemList[0]];
                    GameLogic.player.EquipTargetItemFromInventory(targetEquipItem);

                    currentInput = "";
                    selectedItemList.Clear();
                    selectedItemMasterList.Clear();
                
                    OverworldAreaMenu.Instance.GetEquipMenuItemList();

                    // Blank End Line Check //
                    int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                    int maxItemLineIndex = 0;
                    if(targetItemList.Count > maxMenuItems)
                        maxItemLineIndex = (targetItemList.Count - maxMenuItems + 1) / 2;
                    if(equipMenuItemIndex > 0 && equipMenuItemIndex == maxItemLineIndex + 1)
                        equipMenuItemIndex = maxItemLineIndex;

                    OverworldAreaMenu.Instance.LoadEquipMenuData();
                }
            }

            // Remove Currently Equipped Armor (CTRL-L Or CTRL-R) //
            else {
                if(new List<string>(GameLogic.player.gear.Keys)[equipMenuSelectionIndex] != null) {
                    GameLogic.player.RemoveEquipmentFromSlot(equipMenuSelectionIndex);
                    OverworldAreaMenu.Instance.GetEquipMenuItemList();
                    OverworldAreaMenu.Instance.LoadEquipMenuData();

                    currentInput = "";
                    selectedItemList.Clear();
                    selectedItemMasterList.Clear();
                }
            }
        }

        // Up/Down Arrows //
        else if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) {
            
            // Change Equip Menu Selection Index //
            if(!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl)) {
                int previousIndex = equipMenuSelectionIndex;

                if(Input.GetKeyDown(KeyCode.UpArrow)) equipMenuSelectionIndex -= 1;
                else if(Input.GetKeyDown(KeyCode.DownArrow)) equipMenuSelectionIndex += 1;
                if(equipMenuSelectionIndex == -1) equipMenuSelectionIndex = 3;
                else if(equipMenuSelectionIndex == 4) equipMenuSelectionIndex = 0;

                if(equipMenuSelectionIndex == 0 || equipMenuSelectionIndex == 1)
                    equipMenuItemIndex = 0;

                TMP_AnimatedGradientController previousGearNameGradientController = menuGradientControllers["Overworld Area Menu Items"][(previousIndex * 2) + 1];
                previousGearNameGradientController.runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                TMP_AnimatedGradientController gearNameGradientController = menuGradientControllers["Overworld Area Menu Items"][(equipMenuSelectionIndex * 2) + 1];
                gearNameGradientController.runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);

                if(!((previousIndex == 2 || previousIndex == 3) && (equipMenuSelectionIndex == 2 || equipMenuSelectionIndex == 3))) {
                    OverworldAreaMenu.Instance.GetEquipMenuItemList();
                    OverworldAreaMenu.Instance.LoadEquipMenuData();

                    currentInput = "";
                    selectedItemList.Clear();
                    selectedItemMasterList.Clear();
                    targetGradientControllerList.Clear();
                }

                else {
                    if(equipMenuSelectionIndex == 2) {
                        menuGradientControllers["Overworld Area Menu Items"][equipMenuSelectionIndex * 2].runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                        menuGradientControllers["Overworld Area Menu Items"][previousIndex * 2].runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                    }
                    else {
                        menuGradientControllers["Overworld Area Menu Items"][equipMenuSelectionIndex * 2].runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                        menuGradientControllers["Overworld Area Menu Items"][previousIndex * 2].runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                    }
                }
            }
            
            // Change Item Index //
            else {
                int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                int maxItemLineIndex = 0;
                int previousIndex = equipMenuItemIndex;
                if(targetItemList.Count > maxMenuItems)
                    maxItemLineIndex = (targetItemList.Count - maxMenuItems + 1) / 2;

                if(Input.GetKeyDown(KeyCode.UpArrow) && equipMenuItemIndex > 0)
                    equipMenuItemIndex -= 1;
                else if(Input.GetKeyDown(KeyCode.DownArrow) && equipMenuItemIndex < maxItemLineIndex)
                    equipMenuItemIndex += 1;

                if(previousIndex != equipMenuItemIndex) {
                    targetGradientControllerList.Clear();
                    OverworldAreaMenu.Instance.LoadEquipMenuData();

                    for(int i = 8; i < menuGradientControllers["Overworld Area Menu Items"].Count; i++) {
                        int targetItemIndex = (equipMenuItemIndex * 2) + (i - 8);

                        if(targetItemIndex < targetItemList.Count
                        && currentInput.Length < targetItemList[targetItemIndex].nameRaw.Length
                        && currentInput.Equals(targetItemList[targetItemIndex].nameRaw.Substring(0, currentInput.Length).ToLower())
                        && !targetGradientControllerList.Contains(menuGradientControllers["Overworld Area Menu Items"][i]))
                            targetGradientControllerList.Add(menuGradientControllers["Overworld Area Menu Items"][i]);
                    }

                    updateGradientControllers = true;
                }
            }
        }

        // Menu Input //
        else if(Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();

            // First Letter Input //
            if(currentInput.Length == 0) {
                for(int i = 0; i < targetItemList.Count; i++) {
                    if(targetChar.Equals(targetItemList[i].nameRaw[0].ToString().ToLower())) {
                        int targetItemMenuRow = i / 2;
                        selectedItemList.Add(i);
                        selectedItemMasterList.Add(i);

                        // Do Not Move Item Menu Index //
                        if((targetItemMenuRow >= equipMenuItemIndex)
                        && (targetItemMenuRow < equipMenuItemIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4)) {
                            int textElementRow = (targetItemMenuRow - equipMenuItemIndex) + 4;
                            int textElementColumn = i % 2;

                            if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                            && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount)
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                        }

                        // Move Menu Index //
                        else if(currentInput.Length == 0) {
                            int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                            int maxItemLineIndex = 0;
                            if(targetItemList.Count > maxMenuItems)
                                maxItemLineIndex = (targetItemList.Count - maxMenuItems + 1) / 2;

                            int newItemMenuIndex = i / 2;
                            if(i >= maxMenuItems)
                                newItemMenuIndex = (i + 1 - maxMenuItems + 1) / 2;
                            if(newItemMenuIndex > maxItemLineIndex)
                                newItemMenuIndex = maxItemLineIndex;
                            else if(newItemMenuIndex < 0)
                                newItemMenuIndex = 0;

                            if(newItemMenuIndex != equipMenuItemIndex) {
                                equipMenuItemIndex = newItemMenuIndex;
                                OverworldAreaMenu.Instance.LoadEquipMenuData();

                                int textElementRow = (targetItemMenuRow - newItemMenuIndex) + 4;
                                int textElementColumn = i % 2;

                                if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                                && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                                    OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                                    targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                                }
                            }
                        }

                        if(currentInput.Length == 0)
                            currentInput = targetChar;
                    }
                }
            }

            // Not-First Letter Input //
            else {

                // See If Any Input Matches Currently Exist //
                bool noMatchesCheck = true;
                for(int i = 0; i < selectedItemList.Count; i++) {
                    if((currentInput + targetChar).Equals(targetItemList[selectedItemList[i]].nameRaw.Substring(0, currentInput.Length + 1).ToLower())) {
                        noMatchesCheck = false;
                        break;
                    }
                }

                // Parse Input, Add No-Longer Active Selected Items, Add Target Gradient Controllers //
                List<int> removeIndexList = new List<int>();
                bool inputAdded = false;
                for(int i = 0; i < selectedItemMasterList.Count; i++) {
                    if(selectedItemList.Contains(selectedItemMasterList[i])) {
                        int targetItemIndex = selectedItemMasterList[i];
                        string targetItemName = targetItemList[targetItemIndex].nameRaw;

                        if(currentInput.Length < targetItemName.Length
                        && targetChar.Equals(targetItemName[currentInput.Length].ToString().ToLower())) {
                            if(!inputAdded)
                                inputAdded = true;
                            if((currentInput + targetChar).Equals(targetItemName.ToLower()))
                                currentEquipItem = targetItemList[targetItemIndex];
                        }
                        else if(!noMatchesCheck)
                            removeIndexList.Add(targetItemIndex);
                    }
                }

                // Remove No-Longer Active Selected Items & Gradient Controllers //
                for(int i = removeIndexList.Count - 1; i >= 0; i--) {
                    int targetItemSkillMenuRow = removeIndexList[i] / 2;
                    int textElementRow = (targetItemSkillMenuRow - equipMenuItemIndex) + 4;
                    int textElementColumn = removeIndexList[i] % 2;

                    if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                    && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        targetGradientControllerList.Remove(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                    }

                    selectedItemList.Remove(removeIndexList[i]);
                }

                if(inputAdded) currentInput += targetChar;

                // Re-Update Item Menu Index (If No Selected Items Are On Screen) //
                bool noSelectedItemsOnScreen = false;
                if(selectedItemList.Count > 0) {
                    noSelectedItemsOnScreen = true;
                    for(int i = 0; i < selectedItemList.Count; i++) {
                        int targetItemSkillMenuRow = selectedItemList[i] / 2;

                        if((targetItemSkillMenuRow >= equipMenuItemIndex)
                        && (targetItemSkillMenuRow < equipMenuItemIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4)) {
                            noSelectedItemsOnScreen = false;
                            break;
                        }
                    }
                }

                // Re-Load Item Menu Data //
                if(noSelectedItemsOnScreen) {
                    int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                    int maxItemLineIndex = 0;
                    if(targetItemList.Count > maxMenuItems)
                        maxItemLineIndex = (targetItemList.Count - maxMenuItems + 1) / 2;

                    int newItemSkillMenuIndex = selectedItemList[0] / 2;
                    if(selectedItemList[0] >= maxMenuItems)
                        newItemSkillMenuIndex = (selectedItemList[0] + 1 - maxMenuItems + 1) / 2;
                    if(newItemSkillMenuIndex > maxItemLineIndex)
                        newItemSkillMenuIndex = maxItemLineIndex;
                    else if(newItemSkillMenuIndex < 0)
                        newItemSkillMenuIndex = 0;

                    if(newItemSkillMenuIndex != equipMenuItemIndex) {
                        equipMenuItemIndex = newItemSkillMenuIndex;
                        OverworldAreaMenu.Instance.LoadEquipMenuData();
                    }
                }

                // Re-Update Gradient Controllers //
                for(int i = 0; i < selectedItemList.Count; i++) {
                    int targetItemSkillMenuRow = selectedItemList[i] / 2;
                    if((targetItemSkillMenuRow >= equipMenuItemIndex)
                    && (targetItemSkillMenuRow < equipMenuItemIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4)) {
                        int textElementRow = (targetItemSkillMenuRow - equipMenuItemIndex) + 4;
                        int textElementColumn = selectedItemList[i] % 2;

                        if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                        && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                            if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                        }
                    }
                }
            }

            // Equip Item Check //
            if(currentEquipItem != null) {
                currentInput = "";
                selectedItemList.Clear();
                selectedItemMasterList.Clear();

                GameLogic.player.EquipTargetItemFromInventory(currentEquipItem);
                OverworldAreaMenu.Instance.GetEquipMenuItemList();

                // Blank End Line Check //
                int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                int maxItemLineIndex = 0;
                if(targetItemList.Count > maxMenuItems)
                    maxItemLineIndex = (targetItemList.Count - maxMenuItems + 1) / 2;
                if(equipMenuItemIndex > 0 && equipMenuItemIndex == maxItemLineIndex + 1)
                    equipMenuItemIndex = maxItemLineIndex;

                OverworldAreaMenu.Instance.LoadEquipMenuData();
            }
        }

        // Backspace (Hold) //
        GameOptions.backspaceTick -= Time.deltaTime * GameOptions.backspaceSpeed;
        if(Input.GetKey(KeyCode.Backspace)) {
            if(GameOptions.backspaceTick <= 0.0) {
                GameOptions.backspaceTick = 1.0f;

                if(currentInput.Length > 0) {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);

                    if(currentInput.Length == 0) {
                        selectedItemList.Clear();
                        selectedItemMasterList.Clear();
                    }

                    else {

                        // Re-Add Previous Gradient Controllers //
                        for(int i = 0; i < selectedItemMasterList.Count; i++) {
                            if(!selectedItemList.Contains(selectedItemMasterList[i])
                            && currentInput.Length <= targetItemList[selectedItemMasterList[i]].nameRaw.Length
                            && currentInput.Equals(targetItemList[selectedItemMasterList[i]].nameRaw.Substring(0, currentInput.Length).ToLower())) {
                                selectedItemList.Add(selectedItemMasterList[i]);

                                int targetItemSkillMenuRow = selectedItemMasterList[i] / 2;
                                int textElementRow = (targetItemSkillMenuRow - equipMenuItemIndex) + 4;
                                int textElementColumn = selectedItemMasterList[i] % 2;

                                if(textElementRow >= equipMenuItemIndex && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                                && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                                    if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                                        targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                                }
                            }
                        }
                    }
                }

                else
                    processOverworldMenuInput = "Overworld";
            }
        }
    
        // Update Text Gradient //
        if(!currentInput.Equals(previousInput) || updateGradientControllers) {
            for(int i = 0; i < targetGradientControllerList.Count; i++)
                targetGradientControllerList[i].ApplyToSubstring(0, currentInput.Length);

            if(currentInput.Length == 0)
                targetGradientControllerList.Clear();

            if(updateGradientControllers)
                updateGradientControllers = false;
        }
    }

    void GetCardsMenuInput()
    {
        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            processOverworldMenuInput = "Overworld";
        }
    }

    void GetSkillsMenuInput()
    {
        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            processOverworldMenuInput = "Overworld";
        }

        // Left/Right Arrows //
        else if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)) {
            int previousIndex = skillMenuIndex;
            int maxSkillMenuIndex = OverworldAreaMenu.CalculateMaxSkillMenuIndex();

            if(Input.GetKeyDown(KeyCode.LeftArrow) && skillMenuIndex > 0)
                skillMenuIndex -= 1;
            else if(Input.GetKeyDown(KeyCode.RightArrow) && skillMenuIndex < maxSkillMenuIndex)
                skillMenuIndex += 1;

            if(previousIndex != skillMenuIndex)
                OverworldAreaMenu.Instance.LoadSkillsMenuData();
        }
    }

    void GetRunesMenuInput()
    {
        string previousInput = currentInput;
        Rune targetEquipRune = null;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Return //
        else if(Input.GetKeyDown(KeyCode.Return)) {

            // Enter Current Input //
            if(!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl)) {
                if(currentInput.Length > 0
                && selectedItemList.Count > 0
                && selectedItemList[0] < GameLogic.player.runeList.Count) {
                    Rune targetRune = GameLogic.player.runeList[selectedItemList[0]];
                    GameLogic.player.EquipTargetRuneFromInventory(targetRune, runeMenuSlotIndex);

                    currentInput = "";
                    selectedItemList.Clear();
                    selectedItemMasterList.Clear();
                
                    // Blank End Line Check //
                    int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                    int maxRuneLineIndex = 0;
                    if(GameLogic.player.runeList.Count > maxMenuItems)
                        maxRuneLineIndex = (GameLogic.player.runeList.Count - maxMenuItems + 1) / 2;
                    if(runeMenuIndex > 0 && runeMenuIndex == maxRuneLineIndex + 1)
                        runeMenuIndex = maxRuneLineIndex;

                    OverworldAreaMenu.Instance.LoadRunesMenuData(true, true);
                }
            }

            // Remove Currently Equipped Rune (CTRL-L Or CTRL-R) //
            else {
                if(runeMenuSlotIndex < GameLogic.player.equippedRunes.Count
                && GameLogic.player.equippedRunes[runeMenuSlotIndex] != null) {
                    GameLogic.player.RemoveRuneFromSlot(runeMenuSlotIndex);
                    OverworldAreaMenu.Instance.LoadRunesMenuData(true, true);

                    currentInput = "";
                    selectedItemList.Clear();
                    selectedItemMasterList.Clear();
                }
            }
        }

        // Left & Right Arrows //
        else if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)) {
            if(Input.GetKeyDown(KeyCode.RightArrow)) runeMenuSlotIndex += 1;
            else runeMenuSlotIndex -= 1;
            if(runeMenuSlotIndex < 0) runeMenuSlotIndex = 6;
            else if(runeMenuSlotIndex >= GameLogic.player.equippedRunes.Count) runeMenuSlotIndex = 0;
            
            OverworldAreaMenu.Instance.LoadRunesMenuData(true, false);
        }

        // Up & Down Arrows //
        else if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) {
            int previousIndex = runeMenuIndex;

            int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
            int maxRuneMenuIndex = 0;
            if(GameLogic.player.runeList.Count > maxMenuItems)
                maxRuneMenuIndex = (GameLogic.player.runeList.Count - maxMenuItems + 1) / 2;

            if(Input.GetKeyDown(KeyCode.UpArrow) && runeMenuIndex > 0) runeMenuIndex -= 1;
            else if(Input.GetKeyDown(KeyCode.DownArrow) && runeMenuIndex < maxRuneMenuIndex) runeMenuIndex += 1;

            if(previousIndex != runeMenuIndex) {
                targetGradientControllerList.Clear();
                OverworldAreaMenu.Instance.LoadRunesMenuData(true, true);

                for(int i = 8; i < menuGradientControllers["Overworld Area Menu Items"].Count; i++) {
                    int targetRuneIndex = (runeMenuIndex * 2) + (i - 8);

                    if(targetRuneIndex < GameLogic.player.runeList.Count
                    && currentInput.Length < GameLogic.player.runeList[targetRuneIndex].nameRaw.Length
                    && currentInput.Equals(GameLogic.player.runeList[targetRuneIndex].nameRaw.Substring(0, currentInput.Length).ToLower())
                    && !targetGradientControllerList.Contains(menuGradientControllers["Overworld Area Menu Items"][i]))
                        targetGradientControllerList.Add(menuGradientControllers["Overworld Area Menu Items"][i]);
                }

                updateGradientControllers = true;
            }
        }
    
        // Menu Input //
        else if(Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();

            // First Letter Input //
            if(currentInput.Length == 0) {
                for(int i = 0; i < GameLogic.player.runeList.Count; i++) {
                    if(targetChar.Equals(GameLogic.player.runeList[i].nameRaw[0].ToString().ToLower())) {
                        int targetRuneMenuRow = i / 2;
                        selectedItemList.Add(i);
                        selectedItemMasterList.Add(i);

                        // Do Not Move Item Menu Index //
                        if((targetRuneMenuRow >= runeMenuIndex)
                        && (targetRuneMenuRow < runeMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4)) {
                            int textElementRow = (targetRuneMenuRow - runeMenuIndex) + 4;
                            int textElementColumn = i % 2;

                            if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                            && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount)
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                        }

                        // Move Menu Index //
                        else if(currentInput.Length == 0) {
                            int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                            int maxRuneLineIndex = 0;
                            if(GameLogic.player.runeList.Count > maxMenuItems)
                                maxRuneLineIndex = (GameLogic.player.runeList.Count - maxMenuItems + 1) / 2;

                            int newRuneMenuIndex = i / 2;
                            if(i >= maxMenuItems)
                                newRuneMenuIndex = (i + 1 - maxMenuItems + 1) / 2;
                            if(newRuneMenuIndex > maxRuneLineIndex)
                                newRuneMenuIndex = maxRuneLineIndex;
                            else if(newRuneMenuIndex < 0)
                                newRuneMenuIndex = 0;

                            if(newRuneMenuIndex != runeMenuIndex) {
                                runeMenuIndex = newRuneMenuIndex;
                                OverworldAreaMenu.Instance.LoadRunesMenuData(true, true);

                                int textElementRow = (targetRuneMenuRow - newRuneMenuIndex) + 4;
                                int textElementColumn = i % 2;

                                if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                                && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                                    OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                                    targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                                }
                            }
                        }

                        if(currentInput.Length == 0)
                            currentInput = targetChar;
                    }
                }
            }

            // Not-First Letter Input //
            else {

                // See If Any Input Matches Currently Exist //
                bool noMatchesCheck = true;
                for(int i = 0; i < selectedItemList.Count; i++) {
                    if((currentInput + targetChar).Equals(GameLogic.player.runeList[selectedItemList[i]].nameRaw.Substring(0, currentInput.Length + 1).ToLower())) {
                        noMatchesCheck = false;
                        break;
                    }
                }

                // Parse Input, Add No-Longer Active Selected Items, Add Target Gradient Controllers //
                List<int> removeIndexList = new List<int>();
                bool inputAdded = false;
                for(int i = 0; i < selectedItemMasterList.Count; i++) {
                    if(selectedItemList.Contains(selectedItemMasterList[i])) {
                        int targetRuneIndex = selectedItemMasterList[i];
                        string targetRuneName = GameLogic.player.runeList[targetRuneIndex].nameRaw;

                        if(currentInput.Length < targetRuneName.Length
                        && targetChar.Equals(targetRuneName[currentInput.Length].ToString().ToLower())) {
                            if(!inputAdded)
                                inputAdded = true;
                            if((currentInput + targetChar).Equals(targetRuneName.ToLower()))
                                targetEquipRune = GameLogic.player.runeList[targetRuneIndex];
                        }
                        else if(!noMatchesCheck)
                            removeIndexList.Add(targetRuneIndex);
                    }
                }

                // Remove No-Longer Active Selected Items & Gradient Controllers //
                for(int i = removeIndexList.Count - 1; i >= 0; i--) {
                    int targetItemSkillMenuRow = removeIndexList[i] / 2;
                    int textElementRow = (targetItemSkillMenuRow - runeMenuIndex) + 4;
                    int textElementColumn = removeIndexList[i] % 2;

                    if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                    && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        targetGradientControllerList.Remove(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                    }

                    selectedItemList.Remove(removeIndexList[i]);
                }

                if(inputAdded) currentInput += targetChar;

                // Re-Update Item Menu Index (If No Selected Items Are On Screen) //
                bool noSelectedItemsOnScreen = false;
                if(selectedItemList.Count > 0) {
                    noSelectedItemsOnScreen = true;
                    for(int i = 0; i < selectedItemList.Count; i++) {
                        int targetItemSkillMenuRow = selectedItemList[i] / 2;

                        if((targetItemSkillMenuRow >= runeMenuIndex)
                        && (targetItemSkillMenuRow < runeMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4)) {
                            noSelectedItemsOnScreen = false;
                            break;
                        }
                    }
                }

                // Re-Load Item Menu Data //
                if(noSelectedItemsOnScreen) {
                    int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                    int maxRuneLineIndex = 0;
                    if(GameLogic.player.runeList.Count > maxMenuItems)
                        maxRuneLineIndex = (GameLogic.player.runeList.Count - maxMenuItems + 1) / 2;

                    int newItemSkillMenuIndex = selectedItemList[0] / 2;
                    if(selectedItemList[0] >= maxMenuItems)
                        newItemSkillMenuIndex = (selectedItemList[0] + 1 - maxMenuItems + 1) / 2;
                    if(newItemSkillMenuIndex > maxRuneLineIndex)
                        newItemSkillMenuIndex = maxRuneLineIndex;
                    else if(newItemSkillMenuIndex < 0)
                        newItemSkillMenuIndex = 0;

                    if(newItemSkillMenuIndex != runeMenuIndex) {
                        runeMenuIndex = newItemSkillMenuIndex;
                        OverworldAreaMenu.Instance.LoadRunesMenuData(true, true);
                    }
                }

                // Re-Update Gradient Controllers //
                for(int i = 0; i < selectedItemList.Count; i++) {
                    int targetItemSkillMenuRow = selectedItemList[i] / 2;
                    if((targetItemSkillMenuRow >= runeMenuIndex)
                    && (targetItemSkillMenuRow < runeMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4)) {
                        int textElementRow = (targetItemSkillMenuRow - runeMenuIndex) + 4;
                        int textElementColumn = selectedItemList[i] % 2;

                        if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                        && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                            if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                        }
                    }
                }
            }
        
            // Equip Rune Check //
            if(targetEquipRune != null) {
                currentInput = "";
                selectedItemList.Clear();
                selectedItemMasterList.Clear();

                GameLogic.player.EquipTargetRuneFromInventory(targetEquipRune, runeMenuSlotIndex);

                // Blank End Line Check //
                int maxMenuItems = (OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 4) * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
                int maxRuneLineIndex = 0;
                if(GameLogic.player.runeList.Count > maxMenuItems)
                    maxRuneLineIndex = (GameLogic.player.runeList.Count - maxMenuItems + 1) / 2;
                if(runeMenuIndex > 0 && runeMenuIndex == maxRuneLineIndex + 1)
                    runeMenuIndex = maxRuneLineIndex;

                OverworldAreaMenu.Instance.LoadRunesMenuData(true, true);
            }
        }

        // Backspace (Hold) //
        GameOptions.backspaceTick -= Time.deltaTime * GameOptions.backspaceSpeed;
        if(Input.GetKey(KeyCode.Backspace)) {
            if(GameOptions.backspaceTick <= 0.0) {
                GameOptions.backspaceTick = 1.0f;

                if(currentInput.Length > 0) {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);

                    if(currentInput.Length == 0) {
                        selectedItemList.Clear();
                        selectedItemMasterList.Clear();
                    }

                    else {

                        // Re-Add Previous Gradient Controllers //
                        for(int i = 0; i < selectedItemMasterList.Count; i++) {
                            if(!selectedItemList.Contains(selectedItemMasterList[i])
                            && currentInput.Length <= GameLogic.player.runeList[selectedItemMasterList[i]].nameRaw.Length
                            && currentInput.Equals(GameLogic.player.runeList[selectedItemMasterList[i]].nameRaw.Substring(0, currentInput.Length).ToLower())) {
                                selectedItemList.Add(selectedItemMasterList[i]);

                                int targetItemSkillMenuRow = selectedItemMasterList[i] / 2;
                                int textElementRow = (targetItemSkillMenuRow - runeMenuIndex) + 4;
                                int textElementColumn = selectedItemMasterList[i] % 2;

                                if(textElementRow >= runeMenuIndex && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                                && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                                    if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                                        targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                                }
                            }
                        }
                    }
                }

                else
                    processOverworldMenuInput = "Overworld";
            }
        }

        // Update Text Gradient //
        if(!currentInput.Equals(previousInput) || updateGradientControllers) {
            for(int i = 0; i < targetGradientControllerList.Count; i++)
                targetGradientControllerList[i].ApplyToSubstring(0, currentInput.Length);

            if(currentInput.Length == 0)
                targetGradientControllerList.Clear();

            if(updateGradientControllers)
                updateGradientControllers = false;
        }
    }

    void RefocusToSelectedItemMenuItem()
    {
        // Re-Update Item Menu Index (If No Selected Items Are On Screen) //
        bool noSelectedItemsOnScreen = false;
        if(selectedItemList.Count > 0) {
            noSelectedItemsOnScreen = true;
            for(int i = 0; i < selectedItemList.Count; i++) {
                int targetItemSkillMenuRow = selectedItemList[i] / 2;

                if((targetItemSkillMenuRow >= itemMenuIndex)
                && (targetItemSkillMenuRow < itemMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount)) {
                    noSelectedItemsOnScreen = false;
                    break;
                }
            }
        }

        // Re-Load Item Menu Data //
        if(noSelectedItemsOnScreen) {
            int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount * OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;
            int maxItemLineIndex = 0;
            if(GameLogic.player.itemList.Count > maxMenuItems)
                maxItemLineIndex = (GameLogic.player.itemList.Count - maxMenuItems + 1) / OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).childCount;

            int newItemSkillMenuIndex = selectedItemList[0] / 2;
            if(selectedItemList[0] >= maxMenuItems)
                newItemSkillMenuIndex = (selectedItemList[0] + 1 - maxMenuItems + 1) / 2;
            if(newItemSkillMenuIndex > maxItemLineIndex)
                newItemSkillMenuIndex = maxItemLineIndex;
            else if(newItemSkillMenuIndex < 0)
                newItemSkillMenuIndex = 0;

            if(newItemSkillMenuIndex != itemMenuIndex) {
                itemMenuIndex = newItemSkillMenuIndex;
                OverworldAreaMenu.Instance.LoadItemMenuData();

                // Re-Update Gradient Controllers //
                for(int i = 0; i < selectedItemList.Count; i++) {
                    int targetItemSkillMenuRow = selectedItemList[i] / 2;
                    if((targetItemSkillMenuRow >= itemMenuIndex)
                    && (targetItemSkillMenuRow < itemMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount)) {
                        int textElementRow = targetItemSkillMenuRow - itemMenuIndex;
                        int textElementColumn = selectedItemList[i] % 2;

                        if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount
                        && textElementColumn >= 0 && textElementColumn < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).childCount) {
                            if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(textElementColumn).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                        }
                    }
                }
            }
        }
    }

    public static void InitiateGradientControllers(string targetControllerGroup)
    {
        if(menuGradientControllers.ContainsKey(targetControllerGroup)) {
            for(int i = 0; i < menuGradientControllers[targetControllerGroup].Count; i++)
                menuGradientControllers[targetControllerGroup][i].ApplyToSubstring(0, 0);
        }
    }

    public static void ResetMenuInput()
    {
        if(currentInput.Length > 0) {
            currentInput = "";
            selectedMenuLevelIndexList.Clear();
            selectedItemMasterList.Clear();
            targetInputMoveDirections.Clear();

            foreach(TMP_AnimatedGradientController gradientController in targetGradientControllerList)
                gradientController.ApplyToSubstring(0, 0);
            targetGradientControllerList.Clear();
        }
    }
}
