using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OverworldAreaMenu : Menu
{
    public static OverworldAreaMenu Instance;

    public static GameObject OVERWORLD_SCREEN_OBJECTS;
    public static Vector2 TEXT_AREA_SIZE;
    public static Vector3 COLUMN_2_LOCATION;

    static float defaultFontSize = 42.0f;

    void Awake()
    {
        base.Awake();

        Instance = this;

        OVERWORLD_SCREEN_OBJECTS = transform.Find("Overworld Screen Objects").gameObject;
        TEXT_AREA_SIZE = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).GetChild(0).Find("Text").GetComponent<RectTransform>().sizeDelta;
        COLUMN_2_LOCATION = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(0).GetChild(1).transform.localPosition;

        OVERWORLD_SCREEN_OBJECTS.SetActive(false);
    }

    void Update()
    {
        base.Update();
    }

    public void LoadItemMenuData()
    {
        for(int i = 0; i < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
            for(int ii = 0; ii < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).childCount; ii++) {
                TMP_Text targetTextObject = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<TMP_Text>();
                if(ii == 1) {
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.localPosition = COLUMN_2_LOCATION;
                }

                int itemIndex = ((i + OverworldInput.itemMenuIndex) * 2) + ii;

                // Update Location //
                if(ii == 0) {
                    Vector3 defaultPosition = OverworldInput.menuDefaultPositions["Overworld Area Menu Rows"][i];
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = defaultPosition;
                    Vector3 localPosition = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition;
                    localPosition.x = 35.0f;
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = localPosition;
                }

                // Update Text GameObject //
                Item targetItem = null;
                if(itemIndex < GameLogic.player.itemList.Count)
                    targetItem = GameLogic.player.itemList[itemIndex];

                if(targetItem != null) {
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = true;
                    targetTextObject.text = targetItem.name + " " + targetItem.quantity;

                    if(!targetItem.IsUsable()) {
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuDeselectedColor;
                        targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                    }
                    else {
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuSelectedColor;
                        targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                    }

                    // Reset Text Component Properties //
                    targetTextObject.fontSize = defaultFontSize;
                    targetTextObject.alignment = TextAlignmentOptions.Flush;
                    if(ii == 0 && targetTextObject.gameObject.GetComponent<RectTransform>().sizeDelta != TEXT_AREA_SIZE)
                        targetTextObject.gameObject.GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
                }

                else {
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    targetTextObject.text = " ";
                }
            }
        }

        OverworldInput.InitiateGradientControllers("Overworld Area Menu Items");
    }

    public void LoadEquipMenuData()
    {
        for(int i = 0; i < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
            for(int ii = 0; ii < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).childCount; ii++) {
                TMP_Text targetTextObject = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<TMP_Text>();
                if(ii == 1) {
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.localPosition = COLUMN_2_LOCATION;
                }

                int itemIndex = ((i + OverworldInput.equipMenuItemIndex) * 2) + ii - 8;

                // Gear Slots //
                if(i < GameLogic.player.gear.Count) {
                    string gearSlotString = new List<string>(GameLogic.player.gear.Keys)[i];

                    if(ii == 0) {
                        if(gearSlotString.Length >= 9 && gearSlotString.Substring(0, 9).Equals("Accessory")) gearSlotString = "Accessory";
                        targetTextObject.text = gearSlotString + ":";
                        targetTextObject.alignment = TextAlignmentOptions.Right;
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                        if(OverworldInput.equipMenuSelectionIndex == i)
                            targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                        else
                            targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                    }

                    else if(ii == 1) {
                        targetTextObject.alignment = TextAlignmentOptions.Left;
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;

                        if(GameLogic.player.gear.ContainsKey(gearSlotString)
                        && GameLogic.player.gear[gearSlotString] != null) {
                            targetTextObject.text = GameLogic.player.gear[gearSlotString].name;
                            targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = true;
                            if(OverworldInput.equipMenuSelectionIndex == i)
                                targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuSelectedColor;
                            else
                                targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuDeselectedColor;
                        }
                        else {
                            targetTextObject.text = "None";
                            targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                        }

                        if(OverworldInput.equipMenuSelectionIndex == i)
                            targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                        else
                            targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                    }
                }

                // Inventory Slots //
                else {

                    // Update Y-Location //
                    if(ii == 0) {
                        Vector3 defaultPosition = OverworldInput.menuDefaultPositions["Overworld Area Menu Rows"][i];
                        defaultPosition.y -= 65.0f;
                        OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = defaultPosition;
                        Vector3 localPosition = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition;
                        localPosition.x = 35.0f;
                        OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = localPosition;
                    }

                    // Update Text GameObject //
                    if(itemIndex < OverworldInput.targetItemList.Count) {
                        Item targetItem = OverworldInput.targetItemList[itemIndex];
                        targetTextObject.text = targetItem.name + " " + targetItem.quantity;
                        targetTextObject.alignment = TextAlignmentOptions.Flush;
                        targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = true;
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuSelectedColor;
                    }

                    else {
                        targetTextObject.text = " ";
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    }
                }

                targetTextObject.fontSize = defaultFontSize;
                if(ii == 0 && targetTextObject.gameObject.GetComponent<RectTransform>().sizeDelta != TEXT_AREA_SIZE)
                    targetTextObject.gameObject.GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
            }
        }

        OverworldInput.InitiateGradientControllers("Overworld Area Menu Items");
    }

    public void GetEquipMenuItemList()
    {
        string targetType = new List<string>(GameLogic.player.gear.Keys)[OverworldInput.equipMenuSelectionIndex];
        if(targetType.Equals("Accessory 1") || targetType.Equals("Accessory 2"))
            targetType = "Accessory";

        List<string> itemTypeList = new List<string>() { targetType };
        OverworldInput.targetItemList = GameLogic.player.GetItemList(itemTypeList);
    }

    public void LoadSkillsMenuData()
    {
        // Load Data Via Skills Menu Index //
        List<string> skillTypeListRaw = new List<string>(GameLogic.player.skills.Keys);
        List<string> skillTypeList = new List<string>(GameLogic.player.skills.Keys);
        int skillIndex = 0;
        bool headerCheck = false;
        string currentSkillType = "";
        bool continuedSkillsCheck = false;

        if(OverworldInput.skillMenuIndex > 0) {
            int totalLinesOnPage = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
            int currentLineCount = 0;
            int currentPageLine = 0;
            bool breakCheck = false;
            int currentPage = 0;

            for(int skillTypeIndex = 0; skillTypeIndex < skillTypeListRaw.Count; skillTypeIndex++) {
                currentLineCount += 1; // Header
                currentPageLine += 1;

                for(int i = 0; i < GameLogic.player.skills[skillTypeListRaw[skillTypeIndex]].Count; i++) {
                    if(i % 2 == 1 || i == GameLogic.player.skills[skillTypeListRaw[skillTypeIndex]].Count - 1) {
                        currentLineCount += 1; // Skill Name
                        currentPageLine += 1;
                    }

                    if(i == GameLogic.player.skills[skillTypeListRaw[skillTypeIndex]].Count - 1
                    && skillTypeIndex < skillTypeListRaw.Count - 1
                    && currentPageLine < totalLinesOnPage - 2) {
                        currentLineCount += 1; // Blank Line
                        currentPageLine += 1;
                    }

                    else if(currentPageLine >= totalLinesOnPage
                    || (i == GameLogic.player.skills[skillTypeListRaw[skillTypeIndex]].Count - 1 && currentPageLine >= totalLinesOnPage - 2)) {
                        currentLineCount += totalLinesOnPage - currentPageLine;
                        currentPageLine = 0; // New Page
                        currentPage += 1;

                        if(i < GameLogic.player.skills[skillTypeListRaw[skillTypeIndex]].Count - 1) {
                            currentLineCount += 1; // Header (Continued On First Line Of Next Page)
                            currentPageLine = 1;
                        }

                        if(currentPage >= OverworldInput.skillMenuIndex) {
                            if(i < GameLogic.player.skills[skillTypeListRaw[skillTypeIndex]].Count - 1) {
                                skillIndex = i + 1;
                                currentSkillType = skillTypeListRaw[skillTypeIndex];
                                headerCheck = true;
                                continuedSkillsCheck = true;
                            }

                            skillTypeList.Remove(skillTypeListRaw[skillTypeIndex]);
                            breakCheck = true;
                            break;
                        }
                    }

                    if(i == GameLogic.player.skills[skillTypeListRaw[skillTypeIndex]].Count - 1) {
                        skillTypeList.Remove(skillTypeListRaw[skillTypeIndex]);
                    }
                }
                if(breakCheck)
                    break;
            }
        }

        // Load Skills Menu Data //
        bool blankLine = false;
        for(int i = 0; i < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
            for(int ii = 0; ii < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).childCount; ii++) {
                TMP_Text targetTextObject = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<TMP_Text>();
                if(ii == 1) {
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.localPosition = COLUMN_2_LOCATION;
                }

                // Update Location //
                if(ii == 0) {
                    Vector3 defaultPosition = OverworldInput.menuDefaultPositions["Overworld Area Menu Rows"][i];
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = defaultPosition;
                    Vector3 localPosition = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition;
                    localPosition.x = 35.0f;
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = localPosition;
                }

                // Update Text GameObject //
                while(skillTypeList.Count > 0 && (currentSkillType.Equals("") || skillIndex >= GameLogic.player.skills[currentSkillType].Count)) {
                    currentSkillType = skillTypeList[0];
                    skillTypeList.RemoveAt(0);
                    skillIndex = 0;
                    headerCheck = true;
                    if(ii == 0) ii = 1;
                }

                if(currentSkillType.Equals("") || skillIndex >= GameLogic.player.skills[currentSkillType].Count) {
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    targetTextObject.text = " ";
                }

                else if(blankLine) {
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    targetTextObject.text = " ";
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text = " ";

                    if(i < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount - 2)
                        blankLine = false;
                }

                else if(headerCheck) {
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text = " ";
                    targetTextObject.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(820.0f, 70.0f);
                    targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);

                    targetTextObject.text = "- " + currentSkillType + " -";
                    if(continuedSkillsCheck) {
                        targetTextObject.text = "- " + currentSkillType + " (Continued) -";
                        continuedSkillsCheck = false;
                    }
                    targetTextObject.fontSize = 37.50f;
                    targetTextObject.alignment = TextAlignmentOptions.Center;

                    headerCheck = false;
                    ii = 1;
                }

                else if(skillIndex < GameLogic.player.skills[currentSkillType].Count) {
                    Skill targetSkill = GameLogic.player.skills[currentSkillType][skillIndex];
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = true;
                    targetTextObject.gameObject.GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
                    targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);

                    string percentString = ((int) targetSkill.learnedPercent).ToString();
                    if(percentString.Length == 1) percentString = "0" + percentString;
                    targetTextObject.text = targetSkill.name + " " + percentString + "%";
                    targetTextObject.fontSize = 42.0f;
                    targetTextObject.alignment = TextAlignmentOptions.Flush;

                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuSelectedColor;
                    targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);

                    if(ii == 1 && skillIndex == GameLogic.player.skills[currentSkillType].Count - 1)
                        blankLine = true;
                    else if(ii == 0 && skillIndex >= GameLogic.player.skills[currentSkillType].Count - 1) {
                        OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                        OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>().text = " ";
                        ii = 1;
                        blankLine = true;
                    }

                    skillIndex += 1;
                }
            }
        }

        OverworldInput.InitiateGradientControllers("Overworld Area Menu Items");
    }

    public void InitializeRunesMenuRuneList()
    {
        foreach(Transform runeSlotTransform in OverworldUI.EQUIPPED_RUNES.transform)
            GameObject.Destroy(runeSlotTransform.gameObject);

        for(int i = 0; i < GameLogic.player.equippedRunes.Count; i++) {
            GameObject runeSlotGameObject = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/OverworldScreen/Rune Slot"));
            runeSlotGameObject.name = "Rune Slot";
            runeSlotGameObject.transform.SetParent(OverworldUI.EQUIPPED_RUNES.transform, false);
            runeSlotGameObject.transform.localPosition = new Vector2(110.0f + (130.0f * i), 810.0f);
        }
    }

    public void LoadRunesMenuData(bool loadRuneSlots, bool loadRuneList)
    {
        // Rune Slots (Top Menu) //
        if(loadRuneSlots) {
            for(int i = 0; i < OverworldUI.EQUIPPED_RUNES.transform.childCount; i++) {
                GameObject runeSlotGameObject = OverworldUI.EQUIPPED_RUNES.transform.GetChild(i).gameObject;

                if(i == OverworldInput.runeMenuSlotIndex) {
                    runeSlotGameObject.GetComponent<MenuRuneSlot>().imageComponent.color = UI.menuSelectedColor;
                    runeSlotGameObject.GetComponent<MenuRuneSlot>().textComponent.fontMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                }
                else {
                    runeSlotGameObject.GetComponent<MenuRuneSlot>().imageComponent.color = UI.menuDeselectedColor;
                    runeSlotGameObject.GetComponent<MenuRuneSlot>().textComponent.fontMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                }

                runeSlotGameObject.GetComponent<MenuRuneSlot>().LoadSlotData(GameLogic.player.equippedRunes[i]);
            }
        }

        // Rune List (Bottom Menu) //
        if(loadRuneList) {
            for(int i = 0; i < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
                for(int ii = 0; ii < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).childCount; ii++) {
                    TMP_Text targetTextObject = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<TMP_Text>();
                    if(ii == 1) {
                        OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.Find("Text").GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
                        OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(ii).transform.localPosition = COLUMN_2_LOCATION;
                    }

                    int runeIndex = ((i + OverworldInput.runeMenuIndex) * 2) + ii - 8;

                    // Update Location //
                    if(ii == 0) {
                        Vector3 defaultPosition = OverworldInput.menuDefaultPositions["Overworld Area Menu Rows"][i];
                        defaultPosition.y -= 10.0f;
                        OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = defaultPosition;
                        Vector3 localPosition = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition;
                        localPosition.x = 35.0f;
                        OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = localPosition;
                    }

                    // Update Text GameObject //
                    if(i > 3 && runeIndex < GameLogic.player.runeList.Count) {
                        Rune targetRune = GameLogic.player.runeList[runeIndex];

                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = true;
                        targetTextObject.text = targetRune.name;
                        
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuSelectedColor;
                        targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                        targetTextObject.alignment = TextAlignmentOptions.Left;
                        targetTextObject.fontSize = defaultFontSize;
                    }
                    else {
                        targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                        targetTextObject.text = " ";
                    }
                }
            }

            OverworldInput.InitiateGradientControllers("Overworld Area Menu Items");
        }
    }

    public void LoadShopBuyMenuData()
    {
        for(int i = 0; i < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
            TMP_Text targetTextObject1 = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(0).transform.Find("Text").GetComponent<TMP_Text>();
            TMP_Text targetTextObject2 = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>();

            int itemIndex = i + Shop.shopMenuIndex;

            // Update Location //
            Vector3 defaultPosition = OverworldInput.menuDefaultPositions["Overworld Area Menu Rows"][i];
            OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = defaultPosition;
            Vector3 localPosition = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition;
            localPosition.x = 35.0f;
            OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = localPosition;

            // Update Text GameObject //
            ShopItem targetItem = null;
            if(itemIndex < OverworldLogic.currentActiveShop.itemData.Count)
                targetItem = OverworldLogic.currentActiveShop.itemData[itemIndex];

            if(targetItem != null) {
                targetTextObject1.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = true;
                targetTextObject2.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                targetTextObject1.text = targetItem.name + " " + targetItem.quantity;

                if(!Shop.selectedIndexList.Contains(itemIndex)) {
                    targetTextObject2.text = targetItem.value.ToString("N0") + "\u00A0Dram";
                    targetTextObject2.alignment = TextAlignmentOptions.Right;
                }
                else {
                    targetTextObject2.text = "(" + targetItem.buyQuantity + ") " + (targetItem.value * targetItem.buyQuantity).ToString("N0") + "\u00A0Dram";
                    targetTextObject2.alignment = TextAlignmentOptions.Flush;
                }

                if(targetItem.value > GameLogic.player.currency) {
                    targetTextObject1.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuDeselectedColor;
                    targetTextObject1.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                    targetTextObject2.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuDeselectedColor);
                }
                else {
                    targetTextObject1.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuSelectedColor;
                    targetTextObject1.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                    targetTextObject2.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                }

                // Set Text Component Properties //
                targetTextObject1.fontSize = defaultFontSize;
                targetTextObject2.fontSize = defaultFontSize;
                targetTextObject1.alignment = TextAlignmentOptions.Flush;
                if(targetTextObject1.gameObject.GetComponent<RectTransform>().sizeDelta != TEXT_AREA_SIZE)
                    targetTextObject1.gameObject.GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
                targetTextObject2.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(TEXT_AREA_SIZE.x + 60.0f, TEXT_AREA_SIZE.y);

                Vector3 localText2Position = targetTextObject2.transform.parent.localPosition;
                localText2Position.x = 425.0f;
                targetTextObject2.transform.parent.localPosition = localText2Position;
            }

            else {
                targetTextObject1.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                targetTextObject1.text = " ";
                targetTextObject2.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                targetTextObject2.text = " ";
            }
        }

        OverworldInput.InitiateGradientControllers("Overworld Area Menu Items");
    }

    public void LoadShopSellMenuData()
    {
        for(int i = 0; i < OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount; i++) {
            TMP_Text targetTextObject1 = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(0).transform.Find("Text").GetComponent<TMP_Text>();
            TMP_Text targetTextObject2 = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetChild(1).transform.Find("Text").GetComponent<TMP_Text>();

            int itemIndex = i + Shop.shopMenuIndex;

            // Update Location //
            Vector3 defaultPosition = OverworldInput.menuDefaultPositions["Overworld Area Menu Rows"][i];
            OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = defaultPosition;
            Vector3 localPosition = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition;
            localPosition.x = 35.0f;
            OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").GetChild(i).GetComponent<RectTransform>().localPosition = localPosition;

            // Update Text GameObject //
            Item targetItem = null;
            if(itemIndex < GameLogic.player.itemList.Count)
                targetItem = GameLogic.player.itemList[itemIndex];

            if(targetItem != null) {
                targetTextObject1.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = true;
                targetTextObject2.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                targetTextObject1.text = targetItem.name + " " + targetItem.quantity;

                if(!Shop.selectedIndexList.Contains(itemIndex)) {
                    targetTextObject2.text = targetItem.value.ToString("N0") + "\u00A0Dram";
                    targetTextObject2.alignment = TextAlignmentOptions.Right;
                }
                else {
                    targetTextObject2.text = "(" + targetItem.sellQuantity + ") " + (targetItem.value * targetItem.sellQuantity).ToString("N0") + "\u00A0Dram";
                    targetTextObject2.alignment = TextAlignmentOptions.Flush;
                }

                targetTextObject1.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuSelectedColor;
                targetTextObject1.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                targetTextObject2.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);

                // Set Text Component Properties //
                targetTextObject1.fontSize = defaultFontSize;
                targetTextObject2.fontSize = defaultFontSize;
                targetTextObject1.alignment = TextAlignmentOptions.Flush;
                if(targetTextObject1.gameObject.GetComponent<RectTransform>().sizeDelta != TEXT_AREA_SIZE)
                    targetTextObject1.gameObject.GetComponent<RectTransform>().sizeDelta = TEXT_AREA_SIZE;
                targetTextObject2.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(TEXT_AREA_SIZE.x + 60.0f, TEXT_AREA_SIZE.y);

                Vector3 localText2Position = targetTextObject2.transform.parent.localPosition;
                localText2Position.x = 425.0f;
                targetTextObject2.transform.parent.localPosition = localText2Position;
            }

            else {
                targetTextObject1.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                targetTextObject1.text = " ";
                targetTextObject2.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                targetTextObject2.text = " ";
            }
        }

        OverworldInput.InitiateGradientControllers("Overworld Area Menu Items");
    }

    public static int CalculateMaxSkillMenuIndex()
    {
        if(GameLogic.player.skills.Count == 0)
            return 0;

        List<string> skillTypeList = new List<string>(GameLogic.player.skills.Keys);
        int totalLinesOnPage = OVERWORLD_SCREEN_OBJECTS.transform.Find("Text Items").childCount;
        int currentLineCount = 0;
        int currentPageLine = 0;

        for(int skillTypeIndex = 0; skillTypeIndex < skillTypeList.Count; skillTypeIndex++) {
            currentLineCount += 1; // Header
            currentPageLine += 1;

            for(int i = 0; i < GameLogic.player.skills[skillTypeList[skillTypeIndex]].Count; i++) {
                if(i % 2 == 1 || i == GameLogic.player.skills[skillTypeList[skillTypeIndex]].Count - 1) {
                    currentLineCount += 1; // Skill Name
                    currentPageLine += 1;
                }

                if(i == GameLogic.player.skills[skillTypeList[skillTypeIndex]].Count - 1
                && skillTypeIndex < skillTypeList.Count - 1
                && currentPageLine < totalLinesOnPage - 2) {
                    currentLineCount += 1; // Blank Line
                    currentPageLine += 1;
                }

                else if(currentPageLine >= totalLinesOnPage
                || (i == GameLogic.player.skills[skillTypeList[skillTypeIndex]].Count - 1 && currentPageLine >= totalLinesOnPage - 2)) {
                    currentLineCount += totalLinesOnPage - currentPageLine;
                    currentPageLine = 0; // New Page

                    if(i < GameLogic.player.skills[skillTypeList[skillTypeIndex]].Count - 1) {
                        currentLineCount += 1; // Header (Cont.)
                        currentPageLine = 1;
                    }
                }
            }
        }

        return (currentLineCount - 1) / totalLinesOnPage;
    }
}
