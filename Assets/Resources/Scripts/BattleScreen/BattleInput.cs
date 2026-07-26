using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BattleInput : MonoBehaviour
{
    public static List<string> menuLevels;
    static Dictionary<string, List<TMP_AnimatedGradientController>> menuGradientControllers = new Dictionary<string, List<TMP_AnimatedGradientController>>();
    public static List<TMP_AnimatedGradientController> targetGradientControllerList = new List<TMP_AnimatedGradientController>();
    static bool updateGradientControllers = false;

    public static string currentMenuInputLevel = "Main Menu";
    public static string currentInput = "";
    public static string processMenuInput = "";

    public static int itemMenuIndex = 0;
    public static int skillsMenuIndex = 0;
    public static List<int> selectedItemList = new List<int>();
    public static List<int> selectedItemMasterList = new List<int>();
    public static List<Skill> targetSkillList = new List<Skill>();

    void Start()
    {
        menuLevels = new List<string>() { "Cast", "Skills", "Items", "Flee" };

        List<TMP_AnimatedGradientController> gradientControllers = new List<TMP_AnimatedGradientController>();
        gradientControllers.Add(BattleMenu.castText.GetComponent<TMP_AnimatedGradientController>());
        gradientControllers.Add(BattleMenu.skillsText.GetComponent<TMP_AnimatedGradientController>());
        gradientControllers.Add(BattleMenu.itemsText.GetComponent<TMP_AnimatedGradientController>());
        menuGradientControllers.Add("Main Menu", new List<TMP_AnimatedGradientController>() { gradientControllers[0], gradientControllers[1], gradientControllers[2] });

        menuGradientControllers.Add("Skills-Items Menu", new List<TMP_AnimatedGradientController>());
        for(int i = 0; i < BattleMenu.skillItemTextList.Count; i++) {
            for(int ii = 0; ii < BattleMenu.skillItemTextList[i].Count; ii++)
                menuGradientControllers["Skills-Items Menu"].Add(BattleMenu.skillItemTextList[i][ii].GetComponent<TMP_AnimatedGradientController>());
        }
    }

    void Update()
    {
        if(BattleLogic.currentActiveBattleAction != null
        && BattleLogic.currentActiveBattleAction.attackMessage != null
        && MessageMenu.Instance.resizeTimer == 1.0)
            BattleLogic.currentActiveBattleAction.attackMessage.GetInput();
        else if(BattleLogic.currentActiveBattleAction != null && BattleLogic.currentActiveBattleAction.attack != null
        && BattleLogic.currentActiveBattleAction.attack.enemyInputAttackList != null && BattleLogic.currentActiveBattleAction.attack.isInputAttack)
            BattleLogic.currentActiveBattleAction.attack.GetEnemyInputAttackInput();
        else if(BattleMenu.Instance.resizeTimer == 1.0) {
            if(BattleLogic.currentPhase.Equals("Input Command")) {
                if(currentMenuInputLevel.Equals("Main Menu"))
                    GetBattleMainMenuInput();
                else if(currentMenuInputLevel.Equals("Cast"))
                    GetCastMenuInput();
                else if(currentMenuInputLevel.Equals("Skills"))
                    GetSkillsMenuInput();
                else if(currentMenuInputLevel.Equals("Items"))
                    GetItemsMenuInput();
            }
        }
        if(!(BattleLogic.currentActiveBattleAction != null && BattleLogic.currentActiveBattleAction.attackMessage != null))
            GetMobSelectInput();

        if(!processMenuInput.Equals(""))
            ProcessMenuInput();
    }

    void GetMobSelectInput()
    {
        if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)) {
            if(BattleLogic.mobList.Count > 0
            && BattleLogic.currentPhase.Equals("Input Command") && BattleMenu.Instance.resizeTimer == 1.0) {
                string targetKey = "Left";
                if(Input.GetKeyDown(KeyCode.RightArrow)) targetKey = "Right";
                BattleLogic.ChangeSelectedMob(targetKey);
            }
        }
    }

    void GetBattleMainMenuInput()
    {
        string previousInput = currentInput;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Menu Input //
        else if(Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();

            // First Letter Input //
            if(currentInput.Length == 0) {

                // Player Attack Input (Attack/Dodge/Parry) //
                for(int i = 0; i < GameLogic.player.attackInputStrings.Count; i++) {
                    if(targetChar.Equals(GameLogic.player.attackInputStrings[i][0].ToString().ToLower())) {
                        currentInput = targetChar;

                        if(!BattleMenu.attackText.GetComponent<TMP_Text>().text.Equals(GameLogic.player.attackInputStrings[i]))
                            BattleMenu.attackText.GetComponent<TMP_Text>().text = GameLogic.player.attackInputStrings[i];

                        if(!targetGradientControllerList.Contains(BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>()))
                            targetGradientControllerList.Add(BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>());

                        break;
                    }
                }

                // Battle Menu (Other Menu Options) Input //
                for(int i = 0; i < menuLevels.Count; i++) {
                    string menuLevelOption = menuLevels[i];

                    if(targetChar.Equals(menuLevelOption[0].ToString().ToLower())) {
                        if(currentInput.Length == 0)
                            currentInput = targetChar;

                        if(menuLevelOption.Equals("Flee") && !BattleMenu.itemsText.GetComponent<TMP_Text>().text.Equals("Flee")) {
                            BattleMenu.itemsText.GetComponent<TMP_Text>().text = "Flee";
                            if(!targetGradientControllerList.Contains(menuGradientControllers[currentMenuInputLevel][2]))
                                targetGradientControllerList.Add(menuGradientControllers[currentMenuInputLevel][2]);
                        }
                        else if(i < menuGradientControllers[currentMenuInputLevel].Count && !targetGradientControllerList.Contains(menuGradientControllers[currentMenuInputLevel][i]))
                            targetGradientControllerList.Add(menuGradientControllers[currentMenuInputLevel][i]);
                    }
                }
            }

            // Not-First Letter Input //
            else {

                // Player Attack Input (Attack/Dodge/Parry) //
                bool inputAdded = false;
                for(int i = 0; i < GameLogic.player.attackInputStrings.Count; i++) {
                    if(currentInput.Length + 1 <= GameLogic.player.attackInputStrings[i].Length
                    && (currentInput + targetChar).Equals(GameLogic.player.attackInputStrings[i].Substring(0, currentInput.Length + 1).ToLower())) {
                        if(!inputAdded) {
                            currentInput += targetChar;
                            inputAdded = true;

                            string targetActionString = GameLogic.player.attackInputStrings[i];
                            if(currentInput.Equals(targetActionString.ToLower())) {
                                if(targetActionString.Equals("Dodge") || targetActionString.Equals("Parry")) {
                                    if(targetActionString.Equals("Dodge")) BattleLogic.playerActionTimer[targetActionString] = GameLogic.player.dodgeTime;
                                    else BattleLogic.playerActionTimer[targetActionString] = GameLogic.player.parryTime;
                                    BattleLogic.InitiatePhaseChange("Player Performing Action", false);
                                }
                                else {
                                    GameLogic.player.InitiateAttack(GameLogic.player.attackInputStrings[i]);
                                    BattleLogic.InitiatePhaseChange("Player Attack", false);
                                }
                            }

                            else if(!BattleMenu.attackText.GetComponent<TMP_Text>().text.Equals(GameLogic.player.attackInputStrings[i]))
                                BattleMenu.attackText.GetComponent<TMP_Text>().text = GameLogic.player.attackInputStrings[i];
                        }
                    }
                }

                // Battle Menu (Other Menu Options) Input //
                for(int i = 0; i < menuLevels.Count; i++) {
                    if(!inputAdded && currentInput.Length + 1 <= menuLevels[i].Length
                    && (currentInput + targetChar).Equals(menuLevels[i].Substring(0, currentInput.Length + 1).ToLower())) {
                        currentInput += targetChar;
                        inputAdded = true;

                        if(currentInput.Equals(menuLevels[i].ToLower())) {
                            if(menuLevels[i].Equals("Flee")) {
                                BattleLogic.playerActionTimer[menuLevels[i]] = GameLogic.player.fleeTime;
                                BattleLogic.InitiatePhaseChange("Player Performing Action", false);
                            }
                            else
                                processMenuInput = menuLevels[i];
                        }

                        if(targetGradientControllerList.Contains(BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>())) {
                            if(!BattleMenu.attackText.GetComponent<TMP_Text>().text.Equals(GameLogic.player.attackInputStrings[0]))
                                BattleMenu.attackText.GetComponent<TMP_Text>().text = GameLogic.player.attackInputStrings[0];

                            BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                            targetGradientControllerList.Remove(BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>());
                        }
                    }

                    else if(inputAdded && !(currentInput[0].ToString().Equals("f") && (i == 2 || i == 3))) {
                        TMP_AnimatedGradientController targetController = null;
                        if(i == 0) targetController = BattleMenu.castText.GetComponent<TMP_AnimatedGradientController>();
                        else if(i == 1) targetController = BattleMenu.skillsText.GetComponent<TMP_AnimatedGradientController>();
                        else if(i == 2) targetController = BattleMenu.itemsText.GetComponent<TMP_AnimatedGradientController>();

                        if(targetController != null
                        && targetGradientControllerList.Contains(targetController)) {
                            targetController.ApplyToSubstring(0, 0);
                            targetGradientControllerList.Remove(targetController);
                        }
                    }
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

                    for(int i = 0; i < GameLogic.player.attackInputStrings.Count; i++) {
                        if(currentInput.Equals(GameLogic.player.attackInputStrings[i].Substring(0, currentInput.Length).ToLower())) {
                            BattleMenu.attackText.GetComponent<TMP_Text>().text = GameLogic.player.attackInputStrings[i];
                            BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, currentInput.Length);
                            if(!targetGradientControllerList.Contains(BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>()))
                                targetGradientControllerList.Add(BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>());
                            break;
                        }
                    }
                    
                    for(int i = 0; i < 3; i++) {
                        TMP_AnimatedGradientController targetController = null;
                        if(i == 0) targetController = BattleMenu.castText.GetComponent<TMP_AnimatedGradientController>();
                        else if(i == 1) targetController = BattleMenu.skillsText.GetComponent<TMP_AnimatedGradientController>();
                        else if(i == 2) targetController = BattleMenu.itemsText.GetComponent<TMP_AnimatedGradientController>();

                        if(!targetGradientControllerList.Contains(targetController)
                        && currentInput.Equals(targetController.gameObject.GetComponent<TMP_Text>().text.Substring(0, currentInput.Length).ToLower()))
                            targetGradientControllerList.Add(targetController);
                    }

                    if(currentInput.Length == 0) {
                        if(!BattleMenu.itemsText.GetComponent<TMP_Text>().text.Equals(menuLevels[2]))
                            BattleMenu.itemsText.GetComponent<TMP_Text>().text = menuLevels[2];
                        else if(!BattleMenu.attackText.GetComponent<TMP_Text>().text.Equals(GameLogic.player.attackInputStrings[0]))
                            BattleMenu.attackText.GetComponent<TMP_Text>().text = GameLogic.player.attackInputStrings[0];
                    }
                }
            }
        }

        // Update Text Gradient //
        if(!currentInput.Equals(previousInput)) {
            for(int i = 0; i < targetGradientControllerList.Count; i++)
                targetGradientControllerList[i].ApplyToSubstring(0, currentInput.Length);

            if(currentInput.Length == 0)
                targetGradientControllerList.Clear();
        }
    } 
    
    void GetCastMenuInput()
    {
        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Return //
        else if(Input.GetKeyDown(KeyCode.Return)) {
            if(currentInput.Length > 0) {
                GameLogic.player.InitiateAttack("Cast");
                BattleLogic.InitiatePhaseChange("Player Attack", false);
            }
        }

        // Menu Input //
        else if(Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();
            if(!(Input.GetKey(KeyCode.Space) && currentInput.Length > 0 && currentInput[currentInput.Length - 1].Equals(' '))) {
                if(currentInput.Length == 0 || currentInput[currentInput.Length - 1].Equals(' '))
                    targetChar = targetChar.ToUpper();

                currentInput += targetChar;

                if(!BattleMenu.underscoreIsPresent)
                    BattleMenu.castMenuText.GetComponent<TMP_Text>().text += targetChar;
                else
                    BattleMenu.castMenuText.GetComponent<TMP_Text>().text = BattleMenu.castMenuText.GetComponent<TMP_Text>().text.Substring(0, BattleMenu.castMenuText.GetComponent<TMP_Text>().text.Length - 1) + targetChar + "_";

                BattleMenu.castMenuText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
            }
        }

        // Backspace (Hold) //
        GameOptions.backspaceTick -= Time.deltaTime * GameOptions.backspaceSpeed;
        if(Input.GetKey(KeyCode.Backspace)) {
            if(GameOptions.backspaceTick <= 0.0) {
                GameOptions.backspaceTick = 1.0f;

                if(currentInput.Length > 0) {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
                
                    if(BattleMenu.castMenuText.GetComponent<TMP_Text>().text.Length > 1) {
                        if(!BattleMenu.underscoreIsPresent)
                            BattleMenu.castMenuText.GetComponent<TMP_Text>().text = BattleMenu.castMenuText.GetComponent<TMP_Text>().text.Substring(0, BattleMenu.castMenuText.GetComponent<TMP_Text>().text.Length - 1);
                        else if(BattleMenu.castMenuText.GetComponent<TMP_Text>().text[BattleMenu.castMenuText.GetComponent<TMP_Text>().text.Length - 1].ToString().Equals("_"))
                            BattleMenu.castMenuText.GetComponent<TMP_Text>().text = BattleMenu.castMenuText.GetComponent<TMP_Text>().text.Substring(0, BattleMenu.castMenuText.GetComponent<TMP_Text>().text.Length - 2) + "_";

                        BattleMenu.castMenuText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                    }
                    else {
                        BattleMenu.castMenuText.GetComponent<TMP_Text>().text = "> ";
                        BattleMenu.castMenuText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                    }
                }

                else
                    processMenuInput = "Main Menu";
            }
        }
    }

    void GetSkillsMenuInput()
    {
        string previousInput = currentInput;
        Skill currentUseSkill = null;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Up/Down Arrows //
        else if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) {
            int previousIndex = skillsMenuIndex;
            int maxMenuItems = BattleMenu.skillsItemsMenuItems.transform.childCount * BattleMenu.skillsItemsMenuItems.transform.GetChild(0).childCount;
            int maxItemLineIndex = 0;
            
            List<string> skillTypeList = new List<string>(GameLogic.player.skills.Keys);
            int totalViewableSkillCount = 0;
            for(int i = 0; i < skillTypeList.Count; i++) {
                for(int ii = 0; ii < GameLogic.player.skills[skillTypeList[i]].Count; ii++) {
                    if(!GameLogic.player.skills[skillTypeList[i]][ii].isPassive)
                        totalViewableSkillCount += 1;
                }
            }
            if(totalViewableSkillCount > maxMenuItems)
                maxItemLineIndex = (totalViewableSkillCount - maxMenuItems + 1) / 2;

            if(Input.GetKeyDown(KeyCode.UpArrow) && skillsMenuIndex > 0)
                skillsMenuIndex -= 1;
            else if(Input.GetKeyDown(KeyCode.DownArrow) && skillsMenuIndex < maxItemLineIndex)
                skillsMenuIndex += 1;

            if(previousIndex != skillsMenuIndex) {
                targetGradientControllerList.Clear();
                BattleMenu.Instance.LoadSkillsMenuData();

                for(int i = 0; i < menuGradientControllers["Skills-Items Menu"].Count; i++) {
                    int targetSkillIndex = (skillsMenuIndex * 2) + i;

                    if(targetSkillIndex < targetSkillList.Count
                    && currentInput.Length < targetSkillList[targetSkillIndex].nameRaw.Length
                    && currentInput.Equals(targetSkillList[targetSkillIndex].nameRaw.Substring(0, currentInput.Length).ToLower())
                    && !targetGradientControllerList.Contains(menuGradientControllers["Skills-Items Menu"][i]))
                        targetGradientControllerList.Add(menuGradientControllers["Skills-Items Menu"][i]);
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
                for(int i = 0; i < targetSkillList.Count; i++) {
                    if(targetChar.Equals(targetSkillList[i].nameRaw[0].ToString().ToLower())) {
                        int targetItemSkillMenuRow = i / 2;
                        selectedItemList.Add(i);
                        selectedItemMasterList.Add(i);

                        // Do Not Move Skill Menu Index //
                        if((targetItemSkillMenuRow >= skillsMenuIndex)
                        && (targetItemSkillMenuRow < skillsMenuIndex + BattleMenu.skillsItemsMenuItems.transform.childCount)) {
                            int textElementRow = targetItemSkillMenuRow - skillsMenuIndex;
                            int textElementColumn = i % 2;

                            if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                            && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count)
                                targetGradientControllerList.Add(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
                        }

                        // Move Menu Index //
                        else if(currentInput.Length == 0) {
                            int maxMenuItems = BattleMenu.skillsItemsMenuItems.transform.childCount * BattleMenu.skillsItemsMenuItems.transform.GetChild(0).childCount;
                            int maxItemLineIndex = 0;
                            if(targetSkillList.Count > maxMenuItems)
                                maxItemLineIndex = (targetSkillList.Count - maxMenuItems + 1) / 2;

                            int newItemSkillMenuIndex = i / 2;
                            if(i >= maxMenuItems)
                                newItemSkillMenuIndex = (i + 1 - maxMenuItems + 1) / 2;
                            if(newItemSkillMenuIndex > maxItemLineIndex)
                                newItemSkillMenuIndex = maxItemLineIndex;
                            else if(newItemSkillMenuIndex < 0)
                                newItemSkillMenuIndex = 0;

                            if(newItemSkillMenuIndex != skillsMenuIndex) {
                                skillsMenuIndex = newItemSkillMenuIndex;
                                BattleMenu.Instance.LoadSkillsMenuData();

                                int textElementRow = targetItemSkillMenuRow - newItemSkillMenuIndex;
                                int textElementColumn = i % 2;

                                if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                                && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count) {
                                    BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                                    targetGradientControllerList.Add(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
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
                    if((currentInput + targetChar).Equals(targetSkillList[selectedItemList[i]].nameRaw.Substring(0, currentInput.Length + 1).ToLower())) {
                        noMatchesCheck = false;
                        break;
                    }
                }

                // Parse Input, Add No-Longer Active Selected Items, Add Target Gradient Controllers //
                List<int> removeIndexList = new List<int>();
                bool inputAdded = false;
                for(int i = 0; i < selectedItemMasterList.Count; i++) {
                    if(selectedItemList.Contains(selectedItemMasterList[i])) {
                        int targetSkillIndex = selectedItemMasterList[i];
                        string targetSkillName = targetSkillList[targetSkillIndex].nameRaw;

                        if(currentInput.Length < targetSkillName.Length
                        && targetChar.Equals(targetSkillName[currentInput.Length].ToString().ToLower())) {
                            if(!inputAdded)
                                inputAdded = true;
                            if((currentInput + targetChar).Equals(targetSkillName.ToLower()))
                                currentUseSkill = targetSkillList[targetSkillIndex];
                        }
                        else if(!noMatchesCheck)
                            removeIndexList.Add(targetSkillIndex);
                    }
                }

                // Remove No-Longer Active Selected Items & Gradient Controllers //
                for(int i = removeIndexList.Count - 1; i >= 0; i--) {
                    int targetItemSkillMenuRow = removeIndexList[i] / 2;
                    int textElementRow = targetItemSkillMenuRow - skillsMenuIndex;
                    int textElementColumn = removeIndexList[i] % 2;

                    if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                    && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count) {
                        BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        targetGradientControllerList.Remove(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
                    }

                    selectedItemList.Remove(removeIndexList[i]);
                }

                if(inputAdded) currentInput += targetChar;

                // Re-Focus To Selected Skill (If No Selected Skills Are On Screen) //
                RefocusToSelectedSkill();
            }

            // Use Skill Check //
            if(currentUseSkill != null) {
                GameLogic.player.InitiateUseSkill(currentUseSkill);
                BattleLogic.InitiatePhaseChange("Player Use Skill", false);
                return;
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
                            && currentInput.Length <= targetSkillList[selectedItemMasterList[i]].nameRaw.Length
                            && currentInput.Equals(targetSkillList[selectedItemMasterList[i]].nameRaw.Substring(0, currentInput.Length).ToLower())) {
                                selectedItemList.Add(selectedItemMasterList[i]);

                                int targetItemSkillMenuRow = selectedItemMasterList[i] / 2;
                                int textElementRow = targetItemSkillMenuRow - skillsMenuIndex;
                                int textElementColumn = selectedItemMasterList[i] % 2;

                                if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                                && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count) {
                                    if(!targetGradientControllerList.Contains(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>()))
                                        targetGradientControllerList.Add(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
                                }
                            }
                        }

                        // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                        RefocusToSelectedSkill();
                    }
                }

                else
                    processMenuInput = "Main Menu";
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

    void GetItemsMenuInput()
    {
        string previousInput = currentInput;
        Item currentUseItem = null;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Up/Down Arrows //
        else if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) {
            int previousIndex = itemMenuIndex;
            int maxMenuItems = BattleMenu.skillsItemsMenuItems.transform.childCount * BattleMenu.skillsItemsMenuItems.transform.GetChild(0).childCount;
            int maxItemLineIndex = 0;
            if(GameLogic.player.itemList.Count > maxMenuItems)
                maxItemLineIndex = (GameLogic.player.itemList.Count - maxMenuItems + 1) / BattleMenu.skillsItemsMenuItems.transform.GetChild(0).childCount;

            if(Input.GetKeyDown(KeyCode.UpArrow) && itemMenuIndex > 0)
                itemMenuIndex -= 1;
            else if(Input.GetKeyDown(KeyCode.DownArrow) && itemMenuIndex < maxItemLineIndex)
                itemMenuIndex += 1;

            if(previousIndex != itemMenuIndex) {
                targetGradientControllerList.Clear();
                BattleMenu.Instance.LoadItemsMenuData();

                for(int i = 0; i < menuGradientControllers["Skills-Items Menu"].Count; i++) {
                    int targetItemIndex = (itemMenuIndex * 2) + i;

                    if(targetItemIndex < GameLogic.player.itemList.Count
                    && GameLogic.player.itemList[targetItemIndex].IsUsable()
                    && currentInput.Length < GameLogic.player.itemList[targetItemIndex].nameRaw.Length
                    && currentInput.Equals(GameLogic.player.itemList[targetItemIndex].nameRaw.Substring(0, currentInput.Length).ToLower())
                    && !targetGradientControllerList.Contains(menuGradientControllers["Skills-Items Menu"][i]))
                        targetGradientControllerList.Add(menuGradientControllers["Skills-Items Menu"][i]);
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
                    if(GameLogic.player.itemList[i].IsUsable()
                    && targetChar.Equals(GameLogic.player.itemList[i].nameRaw[0].ToString().ToLower())) {
                        int targetItemSkillMenuRow = i / 2;
                        selectedItemList.Add(i);
                        selectedItemMasterList.Add(i);

                        // Do Not Move Item Menu Index //
                        if((targetItemSkillMenuRow >= itemMenuIndex)
                        && (targetItemSkillMenuRow < itemMenuIndex + BattleMenu.skillsItemsMenuItems.transform.childCount)) {
                            int textElementRow = targetItemSkillMenuRow - itemMenuIndex;
                            int textElementColumn = i % 2;

                            if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                            && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count)
                                targetGradientControllerList.Add(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
                        }

                        // Move Menu Index //
                        else if(currentInput.Length == 0) {
                            int maxMenuItems = BattleMenu.skillsItemsMenuItems.transform.childCount * BattleMenu.skillsItemsMenuItems.transform.GetChild(0).childCount;
                            int maxItemLineIndex = 0;
                            if(GameLogic.player.itemList.Count > maxMenuItems)
                                maxItemLineIndex = (GameLogic.player.itemList.Count - maxMenuItems + 1) / BattleMenu.skillsItemsMenuItems.transform.GetChild(0).childCount;

                            int newItemSkillMenuIndex = i / 2;
                            if(i >= maxMenuItems)
                                newItemSkillMenuIndex = (i + 1 - maxMenuItems + 1) / 2;
                            if(newItemSkillMenuIndex > maxItemLineIndex)
                                newItemSkillMenuIndex = maxItemLineIndex;
                            else if(newItemSkillMenuIndex < 0)
                                newItemSkillMenuIndex = 0;

                            if(newItemSkillMenuIndex != itemMenuIndex) {
                                itemMenuIndex = newItemSkillMenuIndex;
                                BattleMenu.Instance.LoadItemsMenuData();

                                int textElementRow = targetItemSkillMenuRow - newItemSkillMenuIndex;
                                int textElementColumn = i % 2;

                                if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                                && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count) {
                                    BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 1);
                                    targetGradientControllerList.Add(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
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

                    if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                    && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count) {
                        BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                        targetGradientControllerList.Remove(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
                    }

                    selectedItemList.Remove(removeIndexList[i]);
                }

                if(inputAdded) currentInput += targetChar;

                // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                if(inputAdded) RefocusToSelectedItem();
            }
        
            // Use Item Check //
            if(currentUseItem != null) {
                GameLogic.player.InitiateUseItem(currentUseItem);
                BattleLogic.InitiatePhaseChange("Player Use Item", false);
                return;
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
                            && currentInput.Length <= GameLogic.player.itemList[selectedItemMasterList[i]].nameRaw.Length
                            && currentInput.Equals(GameLogic.player.itemList[selectedItemMasterList[i]].nameRaw.Substring(0, currentInput.Length).ToLower())) {
                                selectedItemList.Add(selectedItemMasterList[i]);

                                int targetItemSkillMenuRow = selectedItemMasterList[i] / 2;
                                int textElementRow = targetItemSkillMenuRow - itemMenuIndex;
                                int textElementColumn = selectedItemMasterList[i] % 2;

                                if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                                && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count) {
                                    if(!targetGradientControllerList.Contains(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>()))
                                        targetGradientControllerList.Add(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
                                }
                            }
                        }

                        // Re-Focus To Selected Item (If No Selected Items Are On Screen) //
                        RefocusToSelectedItem();
                    }
                }

                else
                    processMenuInput = "Main Menu";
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

    void RefocusToSelectedItem()
    {
        // Re-Update Item Menu Index (If No Selected Items Are On Screen) //
        bool noSelectedItemsOnScreen = false;
        if(selectedItemList.Count > 0) {
            noSelectedItemsOnScreen = true;
            for(int i = 0; i < selectedItemList.Count; i++) {
                int targetItemSkillMenuRow = selectedItemList[i] / 2;

                if((targetItemSkillMenuRow >= itemMenuIndex)
                && (targetItemSkillMenuRow < itemMenuIndex + BattleMenu.skillsItemsMenuItems.transform.childCount)) {
                    noSelectedItemsOnScreen = false;
                    break;
                }
            }
        }
                
        // Re-Load Item Menu Data //
        if(noSelectedItemsOnScreen) {
            int maxMenuItems = BattleMenu.skillsItemsMenuItems.transform.childCount * BattleMenu.skillsItemsMenuItems.transform.GetChild(0).childCount;
            int maxItemLineIndex = 0;
            if(GameLogic.player.itemList.Count > maxMenuItems)
                maxItemLineIndex = (GameLogic.player.itemList.Count - maxMenuItems + 1) / BattleMenu.skillsItemsMenuItems.transform.GetChild(0).childCount;

            int newItemSkillMenuIndex = selectedItemList[0] / 2;
            if(selectedItemList[0] >= maxMenuItems)
                newItemSkillMenuIndex = (selectedItemList[0] + 1 - maxMenuItems + 1) / 2;
            if(newItemSkillMenuIndex > maxItemLineIndex)
                newItemSkillMenuIndex = maxItemLineIndex;
            else if(newItemSkillMenuIndex < 0)
                newItemSkillMenuIndex = 0;

            if(newItemSkillMenuIndex != itemMenuIndex) {
                itemMenuIndex = newItemSkillMenuIndex;
                BattleMenu.Instance.LoadItemsMenuData();

                // Re-Update Gradient Controllers //
                for(int i = 0; i < selectedItemList.Count; i++) {
                    int targetItemSkillMenuRow = selectedItemList[i] / 2;
                    if((targetItemSkillMenuRow >= itemMenuIndex)
                    && (targetItemSkillMenuRow < itemMenuIndex + BattleMenu.skillsItemsMenuItems.transform.childCount)) {
                        int textElementRow = targetItemSkillMenuRow - itemMenuIndex;
                        int textElementColumn = selectedItemList[i] % 2;

                        if(textElementRow >= 0 && textElementRow < BattleMenu.skillItemTextList.Count
                        && textElementColumn >= 0 && textElementColumn < BattleMenu.skillItemTextList[textElementRow].Count) {
                            if(!targetGradientControllerList.Contains(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>()))
                                targetGradientControllerList.Add(BattleMenu.skillItemTextList[textElementRow][textElementColumn].GetComponent<TMP_AnimatedGradientController>());
                        }
                    }
                }
            }
        }
    }

    void RefocusToSelectedSkill()
    {
        // To-Do
    }

    void ProcessMenuInput()
    {
        if(processMenuInput.Equals("Main Menu")) {
            if(currentMenuInputLevel.Equals("Cast")) {
                BattleMenu.Instance.ResizeMenu(BattleMenu.MENU_SIZE, BattleMenu.MENU_LOCATION, false);
                PlayerMenu.Instance.MoveMenu(BattleMenu.PLAYER_MENU_LOCATION, false);

                BattleMenu.castMenuItems.SetActive(false);
            }

            else if(currentMenuInputLevel.Equals("Skills")) {
                BattleMenu.Instance.ResizeMenu(BattleMenu.MENU_SIZE, BattleMenu.MENU_LOCATION, false);
                PlayerMenu.Instance.MoveMenu(BattleMenu.PLAYER_MENU_LOCATION, false);

                BattleMenu.skillsItemsMenuItems.SetActive(false);
            }

            else if(currentMenuInputLevel.Equals("Items")) {
                BattleMenu.Instance.ResizeMenu(BattleMenu.MENU_SIZE, BattleMenu.MENU_LOCATION, false);
                PlayerMenu.Instance.MoveMenu(BattleMenu.PLAYER_MENU_LOCATION, false);

                BattleMenu.skillsItemsMenuItems.SetActive(false);
            }
        }

        else if(processMenuInput.Equals("Cast")) {
            BattleMenu.underscoreIndex = 0;
            BattleMenu.underscoreTimer = 0.0f;
            BattleMenu.underscoreIsPresent = false;

            BattleMenu.battleMenuItems.SetActive(false);
            BattleMenu.Instance.ResizeMenu(BattleMenu.CAST_MENU_SIZE, BattleMenu.CAST_MENU_LOCATION, false);

            PlayerMenu.Instance.MoveMenu(new Vector2(BattleMenu.CAST_MENU_LOCATION.x - BattleMenu.PLAYER_MENU_SIZE.x - 10.0f, BattleMenu.PLAYER_MENU_LOCATION.y), false);
        }

        else if(processMenuInput.Equals("Skills")) {
            BattleMenu.battleMenuItems.SetActive(false);
            BattleMenu.Instance.ResizeMenu(BattleMenu.SKILL_AND_ITEM_MENU_SIZE, BattleMenu.SKILL_AND_ITEM_MENU_LOCATION, false);

            PlayerMenu.Instance.MoveMenu(new Vector2(BattleMenu.SKILL_AND_ITEM_MENU_LOCATION.x - BattleMenu.PLAYER_MENU_SIZE.x - 10.0f, BattleMenu.PLAYER_MENU_LOCATION.y), false);

            BattleMenu.Instance.GetSkillsMenuSkillList();
        }

        else if(processMenuInput.Equals("Items")) {
            BattleMenu.battleMenuItems.SetActive(false);
            BattleMenu.Instance.ResizeMenu(BattleMenu.SKILL_AND_ITEM_MENU_SIZE, BattleMenu.SKILL_AND_ITEM_MENU_LOCATION, false);

            PlayerMenu.Instance.MoveMenu(new Vector2(BattleMenu.SKILL_AND_ITEM_MENU_LOCATION.x - BattleMenu.PLAYER_MENU_SIZE.x - 10.0f, BattleMenu.PLAYER_MENU_LOCATION.y), false);
        }

        currentMenuInputLevel = processMenuInput;
        processMenuInput = "";
        currentInput = "";
    }

    public static void InitiateGradientControllers(string targetControllerGroup)
    {
        if(targetControllerGroup.Equals("Main Menu"))
            BattleMenu.attackText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);

        if(menuGradientControllers.ContainsKey(targetControllerGroup)) {
            for(int i = 0; i < menuGradientControllers[targetControllerGroup].Count; i++)
                menuGradientControllers[targetControllerGroup][i].ApplyToSubstring(0, 0);
        }
    }
}
