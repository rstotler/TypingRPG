using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleMenu : Menu
{
    public static BattleMenu Instance;

    public static Vector2 MENU_SIZE;
    public static Vector2 MENU_LOCATION;
    public static Vector2 WAIT_PHASE_MENU_SIZE;
    public static Vector2 WAIT_PHASE_MENU_LOCATION;
    public static Vector2 CAST_MENU_SIZE;
    public static Vector2 CAST_MENU_LOCATION;
    public static Vector2 SKILL_AND_ITEM_MENU_SIZE;
    public static Vector2 SKILL_AND_ITEM_MENU_LOCATION;
    public static float WAIT_BAR_SIZE;

    public static Vector2 ATTACK_NAME_SIZE;
    public static Vector2 ATTACK_NAME_LOCATION;
    public static Vector2 ATTACK_MESSAGE_SIZE;
    public static Vector2 ATTACK_MESSAGE_LOCATION;

    public static Vector2 PLAYER_MENU_SIZE;
    public static Vector2 PLAYER_MENU_LOCATION;

    public static GameObject battleMenuItems;
    public static GameObject castMenuItems;
    public static GameObject skillsItemsMenuItems;
    public static GameObject waitMenuItems;

    public static GameObject attackText;
    public static GameObject castText;
    public static GameObject skillsText;
    public static GameObject itemsText;

    public static GameObject attackTextArrow;
    public static GameObject castMenuText;

    public static List<List<GameObject>> skillItemTextList;

    public static GameObject waitBar;
    public static GameObject actionText;
    public static float waitBarHeight = 20.0f;

    static float attackArrowTimer = 0.0f;
    static float attackArrowSpeed = 3.75f;
    static int attackArrowPhase = 0;

    public static float underscoreTimer = 0.0f;
    static float underscoreSpeed = 0.75f;
    public static int underscoreIndex = 0;
    public static bool underscoreIsPresent = false;

    void Awake()
    {
        base.Awake();

        Instance = this;

        MENU_SIZE = new Vector2((CORNER_SIZE * 2) + 290.0f, (CORNER_SIZE * 2) + 290.0f);
        MENU_LOCATION = new Vector2((Screen.width / 2.0f) - (MENU_SIZE.x / 2.0f), 10.0f);
        WAIT_PHASE_MENU_SIZE = new Vector2(MENU_SIZE.x, (CORNER_SIZE * 2) + 50.0f);
        WAIT_PHASE_MENU_LOCATION = new Vector2(MENU_LOCATION.x, MENU_LOCATION.y);
        CAST_MENU_SIZE = new Vector2((CORNER_SIZE * 2) + 800.0f, WAIT_PHASE_MENU_SIZE.y);
        CAST_MENU_LOCATION = new Vector2((Screen.width / 2.0f) - (CAST_MENU_SIZE.x / 2.0f), 10.0f);
        SKILL_AND_ITEM_MENU_SIZE = new Vector2((CORNER_SIZE * 2) + 1000.0f, MENU_SIZE.y);
        SKILL_AND_ITEM_MENU_LOCATION = new Vector2((Screen.width / 2.0f) - (SKILL_AND_ITEM_MENU_SIZE.x / 2.0f), 10.0f);

        ATTACK_NAME_SIZE = new Vector2((CORNER_SIZE * 2) + 1500.0f, (CORNER_SIZE * 2) + 100.0f);
        ATTACK_NAME_LOCATION = new Vector2((Screen.width / 2.0f) - (ATTACK_NAME_SIZE.x / 2.0f), Screen.height - ATTACK_NAME_SIZE.y - 10.0f);
        ATTACK_MESSAGE_SIZE = new Vector2(ATTACK_NAME_SIZE.x, ATTACK_NAME_SIZE.y * 2.50f);
        ATTACK_MESSAGE_LOCATION = new Vector2((Screen.width / 2.0f) - (ATTACK_MESSAGE_SIZE.x / 2.0f), Screen.height - ATTACK_MESSAGE_SIZE.y - 10.0f);

        PLAYER_MENU_SIZE = new Vector2(300.0f, 195.0f);
        PLAYER_MENU_LOCATION = new Vector2(MENU_LOCATION.x - PLAYER_MENU_SIZE.x - 10.0f, MENU_LOCATION.y + MENU_SIZE.y - PLAYER_MENU_SIZE.y);

        battleMenuItems = transform.Find("Battle Menu Items").gameObject;
        castMenuItems = transform.Find("Cast Menu Items").gameObject;
        skillsItemsMenuItems = transform.Find("Skills-Items Menu Items").gameObject;
        waitMenuItems = transform.Find("Wait Menu Items").gameObject;

        attackText = battleMenuItems.transform.Find("Attack Container").Find("Attack Text").gameObject;
        castText = battleMenuItems.transform.Find("Cast Container").Find("Cast Text").gameObject;
        skillsText = battleMenuItems.transform.Find("Skills Container").Find("Skills Text").gameObject;
        itemsText = battleMenuItems.transform.Find("Items Container").Find("Items Text").gameObject;

        attackTextArrow = battleMenuItems.transform.Find("Attack Container").Find("Arrow").gameObject;
        castMenuText = castMenuItems.transform.Find("Text").gameObject;

        skillItemTextList = new List<List<GameObject>>();
        for(int i = 0; i < skillsItemsMenuItems.transform.childCount; i++) {
            skillItemTextList.Add(new List<GameObject>());
            for(int ii = 0; ii < skillsItemsMenuItems.transform.GetChild(i).childCount; ii++)
                skillItemTextList[i].Add(skillsItemsMenuItems.transform.GetChild(i).GetChild(ii).transform.Find("Text").gameObject);
        }

        waitBar = waitMenuItems.transform.Find("Wait Bar").gameObject;
        actionText = waitMenuItems.transform.Find("Action Text").gameObject;
        WAIT_BAR_SIZE = waitBar.GetComponent<RectTransform>().sizeDelta.x;
    }

    void Update()
    {
        base.Update();
        
        // Menu Just Finished Opening //
        if(justFinishedOpening) {
            if(!BattleLogic.initPhase.Equals("")) {
                BattleLogic.StartCurrentPhase();
                BattleInput.InitiateGradientControllers("Main Menu");
            }

            else {
                if(BattleInput.currentMenuInputLevel.Equals("Main Menu")) {
                    battleMenuItems.SetActive(true);
                    
                    BattleInput.targetGradientControllerList.Clear();
                    BattleInput.InitiateGradientControllers("Main Menu");
                }

                else if(BattleInput.currentMenuInputLevel.Equals("Cast")) {
                    castMenuItems.SetActive(true);
                    castMenuText.GetComponent<TMP_Text>().text = "> ";

                    underscoreTimer = 0.0f;
                    underscoreIndex = 0;
                    underscoreIsPresent = false;

                    castMenuText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                }
                
                else if(BattleInput.currentMenuInputLevel.Equals("Skills")) {
                    skillsItemsMenuItems.SetActive(true);

                    BattleInput.skillsMenuIndex = 0;
                    BattleInput.selectedItemList.Clear();
                    BattleInput.selectedItemMasterList.Clear();
                    BattleInput.targetGradientControllerList.Clear();
                    LoadSkillsMenuData();
                }

                else if(BattleInput.currentMenuInputLevel.Equals("Items")) {
                    skillsItemsMenuItems.SetActive(true);

                    BattleInput.itemMenuIndex = 0;
                    BattleInput.selectedItemList.Clear();
                    BattleInput.selectedItemMasterList.Clear();
                    BattleInput.targetGradientControllerList.Clear();
                    LoadItemsMenuData();
                }
            }
        }

        // Update //
        if(BattleLogic.currentPhase.Equals("Input Command")) {
            if(BattleInput.currentMenuInputLevel.Equals("Main Menu"))
                UpdateMainMenu();
            else if(BattleInput.currentMenuInputLevel.Equals("Cast"))
                UpdateInputMenuUnderscore();
        }
    }

    void UpdateMainMenu()
    {
        attackArrowTimer += Time.deltaTime * attackArrowSpeed;
        
        if(attackArrowPhase == 0 && attackArrowTimer >= 0.50) {
            attackArrowPhase = 1;
            attackTextArrow.GetComponent<Image>().color = new Color(0.60f, 0.60f, 0.60f);
        }
        else if(attackArrowPhase == 1 && attackArrowTimer >= 1.0) {
            attackArrowPhase = 0;
            attackTextArrow.GetComponent<Image>().color = UI.menuSelectedColor;
            attackArrowTimer = 0.0f;
        }
    }

    void UpdateInputMenuUnderscore()
    {
        underscoreTimer += Time.deltaTime * underscoreSpeed;
        if(underscoreTimer >= 0.50 && underscoreIndex == 0) {
            underscoreIndex = 1;
            castMenuText.GetComponent<TMP_Text>().text += "_";
            underscoreIsPresent = true;

            castMenuText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
        }
        
        else if(underscoreTimer >= 1.0 && underscoreIndex == 1) {
            underscoreIndex = 0;
            underscoreTimer -= 1.0f;

            if(castMenuText.GetComponent<TMP_Text>().text.Length > 0
            && castMenuText.GetComponent<TMP_Text>().text[castMenuText.GetComponent<TMP_Text>().text.Length - 1].ToString().Equals("_")) {
                castMenuText.GetComponent<TMP_Text>().text = castMenuText.GetComponent<TMP_Text>().text.Substring(0, castMenuText.GetComponent<TMP_Text>().text.Length - 1);
                underscoreIsPresent = false;

                castMenuText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
            }
        }
    }

    public void LoadSkillsMenuData()
    {
        List<string> skillTypeList = new List<string>(GameLogic.player.skills.Keys);
        List<string> skillTypeListMaster = new List<string>(GameLogic.player.skills.Keys);
        int currentSkillIndex = 0;
        string currentSkillType = "";
        bool breakCheck = false;

        // Load Current Spell Data Via BattleInput.skillsMenuIndex //
        if(BattleInput.skillsMenuIndex > 0) {
            int currentItemCount = 0;

            for(int i = 0; i < skillTypeListMaster.Count; i++) {
                currentSkillType = skillTypeListMaster[i];
                skillTypeList.Remove(skillTypeListMaster[i]);

                for(int ii = 0; ii < GameLogic.player.skills[skillTypeListMaster[i]].Count; ii++) {
                    if(!GameLogic.player.skills[skillTypeListMaster[i]][ii].isPassive)
                        currentItemCount += 1;
                    currentSkillIndex = ii;
                    
                    if(currentItemCount > BattleInput.skillsMenuIndex * 2) {
                        breakCheck = true;
                        break;
                    }
                }
                if(breakCheck)
                    break;
            }
        }

        // Update GameObject Data //
        for(int i = 0; i < skillsItemsMenuItems.transform.childCount; i++) {
            for(int ii = 0; ii < skillsItemsMenuItems.transform.GetChild(i).childCount; ii++) {
                TMP_Text targetTextObject = skillsItemsMenuItems.transform.GetChild(i).GetChild(ii).transform.Find("Text").gameObject.GetComponent<TMP_Text>();
                targetTextObject.alignment = TextAlignmentOptions.Flush;
                Skill targetSkill = null;

                // Get Target Skill //
                while(targetSkill == null || targetSkill.isPassive) {
                    if(currentSkillType.Equals("") || currentSkillIndex >= GameLogic.player.skills[currentSkillType].Count) {
                        if(skillTypeList.Count > 0) {
                            currentSkillType = skillTypeList[0];
                            skillTypeList.RemoveAt(0);
                            currentSkillIndex = 0;
                        }
                    }

                    if(!currentSkillType.Equals("") && currentSkillIndex < GameLogic.player.skills[currentSkillType].Count)
                        targetSkill = GameLogic.player.skills[currentSkillType][currentSkillIndex];

                    currentSkillIndex += 1;

                    if(skillTypeList.Count == 0 && (currentSkillType.Equals("") || currentSkillIndex >= GameLogic.player.skills[currentSkillType].Count))
                        break;
                }

                // Update Text GameObject //
                if(targetSkill != null) {
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = true;
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().color = UI.menuSelectedColor;
                    targetTextObject.gameObject.GetComponent<TMP_AnimatedGradientController>().runtimeMaterial.SetColor("_FaceColor", UI.menuSelectedColor);
                    targetTextObject.text = targetSkill.name + " " + " ";
                }

                else {
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    targetTextObject.text = " ";
                }
            }
        }

        BattleInput.InitiateGradientControllers("Skills-Items Menu");
    }

    public void GetSkillsMenuSkillList()
    {
        List<string> skillTypeList = new List<string>(GameLogic.player.skills.Keys);
        
        BattleInput.targetSkillList.Clear();
        for(int i = 0; i < skillTypeList.Count; i++) {
            for(int ii = 0; ii < GameLogic.player.skills[skillTypeList[i]].Count; ii++) {
                if(!GameLogic.player.skills[skillTypeList[i]][ii].isPassive)
                    BattleInput.targetSkillList.Add(GameLogic.player.skills[skillTypeList[i]][ii]);
            }
        }
    }

    public void LoadItemsMenuData()
    {
        for(int i = 0; i < skillsItemsMenuItems.transform.childCount; i++) {
            for(int ii = 0; ii < skillsItemsMenuItems.transform.GetChild(i).childCount; ii++) {
                TMP_Text targetTextObject = skillsItemsMenuItems.transform.GetChild(i).GetChild(ii).transform.Find("Text").gameObject.GetComponent<TMP_Text>();
                targetTextObject.alignment = TextAlignmentOptions.Flush;

                int itemIndex = ((i + BattleInput.itemMenuIndex) * 2) + ii;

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
                }
                else {
                    targetTextObject.gameObject.transform.parent.Find("Icon").GetComponent<Image>().enabled = false;
                    targetTextObject.text = " ";
                }
            }
        }

        BattleInput.InitiateGradientControllers("Skills-Items Menu");
    }
}
