using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Shop
{
    public static List<TMP_AnimatedGradientController> targetGradientControllerList = new List<TMP_AnimatedGradientController>();
    public static List<int> selectedIndexList = new List<int>();
    public static List<int> selectedMasterIndexList = new List<int>();
    public static string currentInput = "";
    static bool updateGradientControllers = false;
    
    public static string processInput = "";

    public static string shopMenuLevel = "";
    public static int shopMenuIndex = 0;

    public List<ShopItem> itemData;

    public Shop(List<ShopItem> itemData)
    {
        this.itemData = itemData;
    }

    public static void GetInput()
    {
        if(shopMenuLevel.Equals("Buy Or Sell"))
            GetShopBuyOrSellScreenInput();
        else if(shopMenuLevel.Equals("Buy"))
            GetShopBuyScreenInput();
        else if(shopMenuLevel.Equals("Sell"))
            GetShopSellScreenInput();
    }

    static void GetShopBuyOrSellScreenInput()
    {
        string previousInput = currentInput;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            if(currentInput.Length > 0)
                GameOptions.backspaceTick = 0.0f;
            else
                OverworldUI.InitializeOverworldScreen();
        }

        // Return //
        else if(Input.GetKeyDown(KeyCode.Return)) {
            if(currentInput.Length > 0) {
                string targetInput = "Buy";
                if(currentInput[0].ToString().Equals("s")) targetInput = "Sell";
                processInput = targetInput;
            }
        }

        // Menu Input //
        else if (Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();

            // First Letter Input //
            if(currentInput.Length == 0) {
                for(int i = 0; i < 2; i++) {
                    if((i == 0 && targetChar.Equals("b"))
                    || (i == 1 && targetChar.Equals("s"))) {
                        currentInput = targetChar;

                        if(i == 0) targetGradientControllerList.Add(OverworldTertiaryMenu.headerText.GetComponent<TMP_AnimatedGradientController>());
                        else if(i == 1) targetGradientControllerList.Add(OverworldTertiaryMenu.bodyText.GetComponent<TMP_AnimatedGradientController>());

                        break;
                    }
                }
            }

            // Not-First Letter Input //
            else {
                string targetInput = "Buy";
                if(currentInput[0].ToString().Equals("s")) targetInput = "Sell";

                // Parse Input //
                if(currentInput.Length < targetInput.Length
                && targetChar.Equals(targetInput[currentInput.Length].ToString().ToLower())) {
                    currentInput += targetChar;

                    if(currentInput.Equals(targetInput.ToLower()))
                        processInput = targetInput;
                }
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
                        selectedIndexList.Clear();
                        selectedMasterIndexList.Clear();
                    }
                }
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
    
        // Process Input //
        if(!processInput.Equals("")) {
            OverworldUI.InitializeShopBuyAndSellScreen();
            shopMenuLevel = processInput;
            shopMenuIndex = 0;
            processInput = "";
        }
    }

    static void GetShopBuyScreenInput()
    {
        string previousInput = currentInput;
        Item currentBuyItem = null;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            if(currentInput.Length > 0)
                GameOptions.backspaceTick = 0.0f;
            else
                ReturnToBuySellScreen();
        }

        // Return //
        else if(Input.GetKeyDown(KeyCode.Return)) {
            if(selectedIndexList.Count > 0) {
                ShopItem targetBuyShopItem = OverworldLogic.currentActiveShop.itemData[selectedIndexList[0]];
                Item targetBuyItem = Item.LoadNewFromNumAndType(targetBuyShopItem.num, targetBuyShopItem.type, targetBuyShopItem.buyQuantity);
                OverworldLogic.currentActiveShop.BuyItemFromShop(targetBuyItem);

                // Blank End Line Check //
                int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
                int maxItemLineIndex = 0;
                if(OverworldLogic.currentActiveShop.itemData.Count > maxMenuItems)
                    maxItemLineIndex = OverworldLogic.currentActiveShop.itemData.Count - maxMenuItems;
                if(shopMenuIndex > 0 && shopMenuIndex == maxItemLineIndex + 1)
                    shopMenuIndex = maxItemLineIndex;

                currentInput = "";
                selectedIndexList.Clear();
                selectedMasterIndexList.Clear();

                OverworldAreaMenu.Instance.LoadShopBuyMenuData();
            }
        }

        // Up/Down Arrows //
        else if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) {
            bool updateMenu = false;

            // Scroll Shop Screen //
            if(!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl)) {
                int previousIndex = shopMenuIndex;
                int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
                int maxShopMenuIndex = 0;
                if(OverworldLogic.currentActiveShop.itemData.Count > maxMenuItems)
                    maxShopMenuIndex = OverworldLogic.currentActiveShop.itemData.Count - maxMenuItems;

                if(Input.GetKeyDown(KeyCode.UpArrow) && shopMenuIndex > 0) shopMenuIndex -= 1;
                else if(Input.GetKeyDown(KeyCode.DownArrow) && shopMenuIndex < maxShopMenuIndex) shopMenuIndex += 1;

                if(shopMenuIndex != previousIndex)
                    updateMenu = true;
            }

            // Increase/Decrease Shop Buy Quantity //
            else {
                for(int i = 0; i < selectedIndexList.Count; i++) {
                    if(Input.GetKeyDown(KeyCode.DownArrow) && OverworldLogic.currentActiveShop.itemData[selectedIndexList[i]].buyQuantity > 1) {
                        OverworldLogic.currentActiveShop.itemData[selectedIndexList[i]].buyQuantity -= 1;
                        updateMenu = true;
                    }
                    else if(Input.GetKeyDown(KeyCode.UpArrow) && OverworldLogic.currentActiveShop.itemData[selectedIndexList[i]].buyQuantity < OverworldLogic.currentActiveShop.itemData[selectedIndexList[i]].quantity
                    && GameLogic.player.currency >= (OverworldLogic.currentActiveShop.itemData[selectedIndexList[i]].value * (OverworldLogic.currentActiveShop.itemData[selectedIndexList[i]].buyQuantity + 1))) {
                        OverworldLogic.currentActiveShop.itemData[selectedIndexList[i]].buyQuantity += 1;
                        updateMenu = true;
                    }
                }
            }

            // Update Menu //
            if(updateMenu) {
                targetGradientControllerList.Clear();
                OverworldAreaMenu.Instance.LoadShopBuyMenuData();

                for(int i = 0; i < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
                    int targetItemIndex = shopMenuIndex + i;

                    if(targetItemIndex < OverworldLogic.currentActiveShop.itemData.Count
                    && GameLogic.player.currency >= OverworldLogic.currentActiveShop.itemData[targetItemIndex].value
                    && currentInput.Length < OverworldLogic.currentActiveShop.itemData[targetItemIndex].nameRaw.Length
                    && currentInput.Equals(OverworldLogic.currentActiveShop.itemData[targetItemIndex].nameRaw.Substring(0, currentInput.Length).ToLower())
                    && !targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(0).Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                        targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(0).Find("Text").GetComponent<TMP_AnimatedGradientController>());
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
                for(int i = 0; i < OverworldLogic.currentActiveShop.itemData.Count; i++) {
                    if(targetChar.Equals(OverworldLogic.currentActiveShop.itemData[i].nameRaw[0].ToString().ToLower())
                    && GameLogic.player.currency >= OverworldLogic.currentActiveShop.itemData[i].value) {
                        int targetItemSkillMenuRow = i;
                        selectedIndexList.Add(i);
                        selectedMasterIndexList.Add(i);

                        OverworldLogic.currentActiveShop.itemData[i].buyQuantity = 1;

                        // Do Not Move Item Menu Index //
                        if((targetItemSkillMenuRow >= shopMenuIndex)
                        && (targetItemSkillMenuRow < shopMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount)) {
                            int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                            if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());

                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text = "(1) " + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text;
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Flush;
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                            }
                        }

                        // Move Menu Index //
                        else if(currentInput.Length == 0) {
                            int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
                            int maxItemLineIndex = 0;
                            if (OverworldLogic.currentActiveShop.itemData.Count > maxMenuItems)
                                maxItemLineIndex = OverworldLogic.currentActiveShop.itemData.Count - maxMenuItems;

                            int newItemMenuIndex = i;
                            if(i >= maxMenuItems)
                                newItemMenuIndex = i + 1 - maxMenuItems;
                            if(newItemMenuIndex > maxItemLineIndex)
                                newItemMenuIndex = maxItemLineIndex;
                            else if(newItemMenuIndex < 0)
                                newItemMenuIndex = 0;

                            if(newItemMenuIndex != shopMenuIndex) {
                                shopMenuIndex = newItemMenuIndex;
                                OverworldAreaMenu.Instance.LoadShopBuyMenuData();

                                int textElementRow = targetItemSkillMenuRow - newItemMenuIndex;

                                if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                                    OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                                    targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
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
                for (int i = 0; i < selectedIndexList.Count; i++) {
                    if ((currentInput + targetChar).Equals(OverworldLogic.currentActiveShop.itemData[selectedIndexList[i]].nameRaw.Substring(0, currentInput.Length + 1).ToLower())) {
                        noMatchesCheck = false;
                        break;
                    }
                }

                // Parse Input, Add No-Longer Active Selected Items, Add Target Gradient Controllers //
                List<int> removeIndexList = new List<int>();
                bool inputAdded = false;
                for(int i = 0; i < selectedMasterIndexList.Count; i++) {
                    if(selectedIndexList.Contains(selectedMasterIndexList[i])) {
                        int targetItemIndex = selectedMasterIndexList[i];
                        string targetItemName = OverworldLogic.currentActiveShop.itemData[targetItemIndex].nameRaw;

                        if(currentInput.Length < targetItemName.Length
                        && targetChar.Equals(targetItemName[currentInput.Length].ToString().ToLower())) {
                            if(!inputAdded)
                                inputAdded = true;
                            if((currentInput + targetChar).Equals(targetItemName.ToLower()))
                                currentBuyItem = Item.LoadNewFromNumAndType(OverworldLogic.currentActiveShop.itemData[targetItemIndex].num, OverworldLogic.currentActiveShop.itemData[targetItemIndex].type, OverworldLogic.currentActiveShop.itemData[targetItemIndex].buyQuantity);
                        }
                        else if(!noMatchesCheck)
                            removeIndexList.Add(targetItemIndex);
                    }
                }

                // Remove No-Longer Active Selected Items & Gradient Controllers //
                for(int i = removeIndexList.Count - 1; i >= 0; i--) {
                    int targetItemSkillMenuRow = removeIndexList[i];
                    int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                    if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                        ShopItem targetShopItem = OverworldLogic.currentActiveShop.itemData[removeIndexList[i]];

                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text = targetShopItem.value.ToString("N0") + "\u00A0Dram";
                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Right;

                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        targetGradientControllerList.Remove(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                    }

                    selectedIndexList.Remove(removeIndexList[i]);
                }

                if(inputAdded && currentBuyItem == null) currentInput += targetChar;

                // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                if(inputAdded) RefocusToSelectedItemMenuItem();
            }

            // Buy Item Check //
            if(currentBuyItem != null) {
                currentInput = "";
                selectedIndexList.Clear();
                selectedMasterIndexList.Clear();

                OverworldLogic.currentActiveShop.BuyItemFromShop(currentBuyItem);

                // Blank End Line Check //
                int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
                int maxItemLineIndex = 0;
                if(OverworldLogic.currentActiveShop.itemData.Count > maxMenuItems)
                    maxItemLineIndex = OverworldLogic.currentActiveShop.itemData.Count - maxMenuItems;
                if(shopMenuIndex > 0 && shopMenuIndex == maxItemLineIndex + 1)
                    shopMenuIndex = maxItemLineIndex;

                OverworldAreaMenu.Instance.LoadShopBuyMenuData();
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
                        for(int i = 0; i < selectedIndexList.Count; i++) {
                            int targetItemSkillMenuRow = selectedIndexList[i];
                            int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                            if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                                ShopItem targetShopItem = OverworldLogic.currentActiveShop.itemData[targetItemSkillMenuRow];
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_Text>().text = targetShopItem.value.ToString("N0") + "\u00A0Dram";
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Right;
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                            }
                        }

                        selectedIndexList.Clear();
                        selectedMasterIndexList.Clear();
                    }

                    else {

                        // Re-Add Previous Gradient Controllers //
                        for(int i = 0; i < selectedMasterIndexList.Count; i++) {
                            if(!selectedIndexList.Contains(selectedMasterIndexList[i])
                            && currentInput.Length <= OverworldLogic.currentActiveShop.itemData[selectedMasterIndexList[i]].nameRaw.Length
                            && currentInput.Equals(OverworldLogic.currentActiveShop.itemData[selectedMasterIndexList[i]].nameRaw.Substring(0, currentInput.Length).ToLower())) {
                                selectedIndexList.Add(selectedMasterIndexList[i]);

                                int targetItemSkillMenuRow = selectedMasterIndexList[i];
                                int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                                if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                                    if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).Find("Text").GetComponent<TMP_AnimatedGradientController>())) {
                                        targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).Find("Text").GetComponent<TMP_AnimatedGradientController>());

                                        ShopItem targetShopItem = OverworldLogic.currentActiveShop.itemData[selectedMasterIndexList[i]];
                                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_Text>().text = "(" + targetShopItem.buyQuantity + ") " + (targetShopItem.value * targetShopItem.buyQuantity).ToString("N0") + "\u00A0Dram";
                                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Flush;
                                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                                    }
                                }
                            }
                        }

                        // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                        RefocusToSelectedItemMenuItem();
                    }
                }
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

    static void GetShopSellScreenInput()
    {
        string previousInput = currentInput;
        Item currentSellItem = null;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            if(currentInput.Length > 0)
                GameOptions.backspaceTick = 0.0f;
            else
                ReturnToBuySellScreen();
        }

        // Return //
        else if(Input.GetKeyDown(KeyCode.Return)) {
            if(selectedIndexList.Count > 0) {
                Item targetSellItem = GameLogic.player.itemList[selectedIndexList[0]];
                OverworldLogic.currentActiveShop.SellItemToShop(targetSellItem);

                // Blank End Line Check //
                int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
                int maxItemLineIndex = 0;
                if(GameLogic.player.itemList.Count > maxMenuItems)
                    maxItemLineIndex = GameLogic.player.itemList.Count - maxMenuItems;
                if(shopMenuIndex > 0 && shopMenuIndex == maxItemLineIndex + 1)
                    shopMenuIndex = maxItemLineIndex;

                currentInput = "";
                selectedIndexList.Clear();
                selectedMasterIndexList.Clear();

                OverworldAreaMenu.Instance.LoadShopSellMenuData();
            }
        }

        // Up/Down Arrows //
        else if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) {
            bool updateMenu = false;

            // Scroll Shop Screen //
            if(!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl)) {
                int previousIndex = shopMenuIndex;
                int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
                int maxShopMenuIndex = 0;
                if(GameLogic.player.itemList.Count > maxMenuItems)
                    maxShopMenuIndex = GameLogic.player.itemList.Count - maxMenuItems;

                if(Input.GetKeyDown(KeyCode.UpArrow) && shopMenuIndex > 0) shopMenuIndex -= 1;
                else if(Input.GetKeyDown(KeyCode.DownArrow) && shopMenuIndex < maxShopMenuIndex) shopMenuIndex += 1;

                if(shopMenuIndex != previousIndex)
                    updateMenu = true;
            }

            // Increase/Decrease Shop Sell Quantity //
            else {
                for(int i = 0; i < selectedIndexList.Count; i++) {
                    if(Input.GetKeyDown(KeyCode.DownArrow) && GameLogic.player.itemList[selectedIndexList[i]].sellQuantity > 1) {
                        GameLogic.player.itemList[selectedIndexList[i]].sellQuantity -= 1;
                        updateMenu = true;
                    }
                    else if(Input.GetKeyDown(KeyCode.UpArrow) && GameLogic.player.itemList[selectedIndexList[i]].sellQuantity < GameLogic.player.itemList[selectedIndexList[i]].quantity) {
                        GameLogic.player.itemList[selectedIndexList[i]].sellQuantity += 1;
                        updateMenu = true;
                    }
                }
            }

            // Update Menu //
            if(updateMenu) {
                targetGradientControllerList.Clear();
                OverworldAreaMenu.Instance.LoadShopSellMenuData();

                for(int i = 0; i < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
                    int targetItemIndex = shopMenuIndex + i;

                    if(targetItemIndex < GameLogic.player.itemList.Count
                    && currentInput.Length < GameLogic.player.itemList[targetItemIndex].nameRaw.Length
                    && currentInput.Equals(GameLogic.player.itemList[targetItemIndex].nameRaw.Substring(0, currentInput.Length).ToLower())
                    && !targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(0).Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                        targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(0).Find("Text").GetComponent<TMP_AnimatedGradientController>());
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
                    if(targetChar.Equals(GameLogic.player.itemList[i].nameRaw[0].ToString().ToLower())) {
                        int targetItemSkillMenuRow = i;
                        selectedIndexList.Add(i);
                        selectedMasterIndexList.Add(i);

                        GameLogic.player.itemList[i].sellQuantity = 1;

                        // Do Not Move Item Menu Index //
                        if((targetItemSkillMenuRow >= shopMenuIndex)
                        && (targetItemSkillMenuRow < shopMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount)) {
                            int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                            if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());

                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text = "(1) " + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text;
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Flush;
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                            }
                        }

                        // Move Menu Index //
                        else if(currentInput.Length == 0) {
                            int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
                            int maxItemLineIndex = 0;
                            if(GameLogic.player.itemList.Count > maxMenuItems)
                                maxItemLineIndex = GameLogic.player.itemList.Count - maxMenuItems;

                            int newItemMenuIndex = i;
                            if(i >= maxMenuItems)
                                newItemMenuIndex = i + 1 - maxMenuItems;
                            if(newItemMenuIndex > maxItemLineIndex)
                                newItemMenuIndex = maxItemLineIndex;
                            else if(newItemMenuIndex < 0)
                                newItemMenuIndex = 0;

                            if(newItemMenuIndex != shopMenuIndex) {
                                shopMenuIndex = newItemMenuIndex;
                                OverworldAreaMenu.Instance.LoadShopSellMenuData();

                                int textElementRow = targetItemSkillMenuRow - newItemMenuIndex;

                                if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                                    OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                                    targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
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
                for (int i = 0; i < selectedIndexList.Count; i++) {
                    if ((currentInput + targetChar).Equals(GameLogic.player.itemList[selectedIndexList[i]].nameRaw.Substring(0, currentInput.Length + 1).ToLower())) {
                        noMatchesCheck = false;
                        break;
                    }
                }

                // Parse Input, Add No-Longer Active Selected Items, Add Target Gradient Controllers //
                List<int> removeIndexList = new List<int>();
                bool inputAdded = false;
                for(int i = 0; i < selectedMasterIndexList.Count; i++) {
                    if(selectedIndexList.Contains(selectedMasterIndexList[i])) {
                        int targetItemIndex = selectedMasterIndexList[i];
                        string targetItemName = GameLogic.player.itemList[targetItemIndex].nameRaw;

                        if(currentInput.Length < targetItemName.Length
                        && targetChar.Equals(targetItemName[currentInput.Length].ToString().ToLower())) {
                            if(!inputAdded)
                                inputAdded = true;
                            if((currentInput + targetChar).Equals(targetItemName.ToLower()))
                                currentSellItem = GameLogic.player.itemList[targetItemIndex];
                        }
                        else if(!noMatchesCheck)
                            removeIndexList.Add(targetItemIndex);
                    }
                }

                // Remove No-Longer Active Selected Items & Gradient Controllers //
                for(int i = removeIndexList.Count - 1; i >= 0; i--) {
                    int targetItemSkillMenuRow = removeIndexList[i];
                    int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                    if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                        Item targetItem = GameLogic.player.itemList[removeIndexList[i]];

                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text = targetItem.value.ToString("N0") + "\u00A0Dram";
                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Right;

                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        targetGradientControllerList.Remove(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                    }

                    selectedIndexList.Remove(removeIndexList[i]);
                }

                if(inputAdded && currentSellItem == null) currentInput += targetChar;

                // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                if(inputAdded) RefocusToSelectedItemMenuItem();
            }

            // Buy Item Check //
            if(currentSellItem != null) {
                currentInput = "";
                selectedIndexList.Clear();
                selectedMasterIndexList.Clear();

                OverworldLogic.currentActiveShop.SellItemToShop(currentSellItem);

                // Blank End Line Check //
                int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
                int maxItemLineIndex = 0;
                if(GameLogic.player.itemList.Count > maxMenuItems)
                    maxItemLineIndex = GameLogic.player.itemList.Count - maxMenuItems;
                if(shopMenuIndex > 0 && shopMenuIndex == maxItemLineIndex + 1)
                    shopMenuIndex = maxItemLineIndex;

                OverworldAreaMenu.Instance.LoadShopSellMenuData();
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
                        for(int i = 0; i < selectedIndexList.Count; i++) {
                            int targetItemSkillMenuRow = selectedIndexList[i];
                            int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                            if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                                Item targetItem = GameLogic.player.itemList[targetItemSkillMenuRow];
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_Text>().text = targetItem.value.ToString("N0") + "\u00A0Dram";
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Right;
                                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                            }
                        }

                        selectedIndexList.Clear();
                        selectedMasterIndexList.Clear();
                    }

                    else {

                        // Re-Add Previous Gradient Controllers //
                        for(int i = 0; i < selectedMasterIndexList.Count; i++) {
                            if(!selectedIndexList.Contains(selectedMasterIndexList[i])
                            && currentInput.Length <= GameLogic.player.itemList[selectedMasterIndexList[i]].nameRaw.Length
                            && currentInput.Equals(GameLogic.player.itemList[selectedMasterIndexList[i]].nameRaw.Substring(0, currentInput.Length).ToLower())) {
                                selectedIndexList.Add(selectedMasterIndexList[i]);

                                int targetItemSkillMenuRow = selectedMasterIndexList[i];
                                int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                                if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                                    if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).Find("Text").GetComponent<TMP_AnimatedGradientController>())) {
                                        targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).Find("Text").GetComponent<TMP_AnimatedGradientController>());

                                        Item targetItem = GameLogic.player.itemList[selectedMasterIndexList[i]];
                                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_Text>().text = "(" + targetItem.sellQuantity + ") " + (targetItem.value * targetItem.sellQuantity).ToString("N0") + "\u00A0Dram";
                                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Flush;
                                        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(1).Find("Text").GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                                    }
                                }
                            }
                        }

                        // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                        RefocusToSelectedItemMenuItem();
                    }
                }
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

    static void RefocusToSelectedItemMenuItem()
    {
        bool noSelectedItemsOnScreen = false;
        if(selectedIndexList.Count > 0) {
            noSelectedItemsOnScreen = true;
            for(int i = 0; i < selectedIndexList.Count; i++) {
                int targetItemSkillMenuRow = selectedIndexList[i];

                if((targetItemSkillMenuRow >= shopMenuIndex)
                && (targetItemSkillMenuRow < shopMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount)) {
                    noSelectedItemsOnScreen = false;
                    break;
                }
            }
        }

        // Re-Load Item Menu Data //
        if(noSelectedItemsOnScreen) {
            int maxMenuItems = OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
            int maxItemLineIndex = 0;
            if(shopMenuLevel.Equals("Buy") && OverworldLogic.currentActiveShop.itemData.Count > maxMenuItems)
                maxItemLineIndex = OverworldLogic.currentActiveShop.itemData.Count - maxMenuItems;
            else if(shopMenuLevel.Equals("Sell") && GameLogic.player.itemList.Count > maxMenuItems)
                maxItemLineIndex = GameLogic.player.itemList.Count - maxMenuItems;

            int newItemSkillMenuIndex = selectedIndexList[0];
            if(selectedIndexList[0] >= maxMenuItems)
                newItemSkillMenuIndex = selectedIndexList[0] + 1 - maxMenuItems;
            if(newItemSkillMenuIndex > maxItemLineIndex)
                newItemSkillMenuIndex = maxItemLineIndex;
            else if(newItemSkillMenuIndex < 0)
                newItemSkillMenuIndex = 0;

            if(newItemSkillMenuIndex != shopMenuIndex) {
                shopMenuIndex = newItemSkillMenuIndex;
                if(shopMenuLevel.Equals("Buy")) OverworldAreaMenu.Instance.LoadShopBuyMenuData();
                else if(shopMenuLevel.Equals("Sell")) OverworldAreaMenu.Instance.LoadShopSellMenuData();

                // Re-Update Gradient Controllers //
                for(int i = 0; i < selectedIndexList.Count; i++) {
                    int targetItemSkillMenuRow = selectedIndexList[i];
                    if((targetItemSkillMenuRow >= shopMenuIndex)
                    && (targetItemSkillMenuRow < shopMenuIndex + OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount)) {
                        int textElementRow = targetItemSkillMenuRow - shopMenuIndex;

                        if(textElementRow >= 0 && textElementRow < OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount) {
                            if(!targetGradientControllerList.Contains(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>()))
                                targetGradientControllerList.Add(OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(textElementRow).GetChild(0).transform.Find("Text").GetComponent<TMP_AnimatedGradientController>());
                        }
                    }
                }
            }
        }
    }

    static void ReturnToBuySellScreen()
    {
        shopMenuLevel = "Buy Or Sell";

        OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(false);

        OverworldTertiaryMenu.Instance.GetComponent<Menu>().SetBorderSize(MessageMenu.MESSAGE_SUBMENU_SIZE);

        Transform menuParent = OverworldTertiaryMenu.Instance.transform.parent;
        int previousIndex = OverworldTertiaryMenu.Instance.transform.GetSiblingIndex();
        OverworldTertiaryMenu.Instance.transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);
        Vector2 menuLocation = OverworldTertiaryMenu.Instance.GetComponent<RectTransform>().anchoredPosition;
        OverworldTertiaryMenu.Instance.transform.SetParent(menuParent, true);
        OverworldTertiaryMenu.Instance.transform.SetSiblingIndex(previousIndex);

        OverworldTertiaryMenu.Instance.gameObject.SetActive(true);
        OverworldTertiaryMenu.Instance.ResizeMenu(new Vector2(MessageMenu.MESSAGE_SUBMENU_SIZE.x, 180.0f), menuLocation, false);
    }

    public static void ResetMenuInput()
    {
        currentInput = "";
        selectedIndexList.Clear();
        selectedMasterIndexList.Clear();

        foreach(TMP_AnimatedGradientController gradientController in targetGradientControllerList)
            gradientController.ApplyToSubstring(0, 0);
        targetGradientControllerList.Clear();
    }

    public void BuyItemFromShop(Item targetItem)
    {
        for(int i = 0; i < itemData.Count; i++) {
            if(itemData[i].num == targetItem.num
            && itemData[i].type.Equals(targetItem.type)) {
                itemData[i].quantity -= targetItem.quantity;

                GameLogic.player.currency -= targetItem.value * targetItem.quantity;
                GameLogic.player.AddItemToInventory(targetItem);

                if(itemData[i].quantity <= 0)
                    itemData.RemoveAt(i);

                break;
            }
        }
    }

    public void SellItemToShop(Item targetItem)
    {
        for(int i = 0; i < GameLogic.player.itemList.Count; i++) {
            if(GameLogic.player.itemList[i].num == targetItem.num
            && GameLogic.player.itemList[i].type.Equals(targetItem.type)) {
                GameLogic.player.currency += targetItem.value * targetItem.sellQuantity;
                GameLogic.player.RemoveItemFromInventory(targetItem, targetItem.sellQuantity);

                break;
            }
        }
    }
}
