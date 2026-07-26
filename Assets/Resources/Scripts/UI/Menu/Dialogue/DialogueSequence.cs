using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueSequence
{
    public Dictionary<string, List<Dialogue>> dialogueList = new Dictionary<string, List<Dialogue>>();
    public string currentDialogueLevel = "Default";
    public int currentDialogueIndex = -1;

    static List<TMP_AnimatedGradientController> menuGradientControllers = new List<TMP_AnimatedGradientController>();
    static List<TMP_AnimatedGradientController> targetGradientControllerList = new List<TMP_AnimatedGradientController>();
    static List<int> selectedItemList = new List<int>();
    static List<int> selectedItemMasterList = new List<int>();
    static string currentInput = "";
    
    float charTimer = 0.0f;
    float charSpeed = 80.0f;

    public NPC npc = null;
    public bool firstUpdate = true;

    public void Update()
    {
        // Only Runs While AttackMessageMenu Is Fully Opened //
        
        if(firstUpdate) {
            SetNextMessage();
            firstUpdate = false;
        }

        // Update Drawn Letters //
        if(MessageMenu.messageText.maxVisibleCharacters < dialogueList[currentDialogueLevel][currentDialogueIndex].message.Length) {
            charTimer += charSpeed * Time.deltaTime;
            if(charTimer >= 1.0) {
                MessageMenu.messageText.maxVisibleCharacters += 1;
                charTimer = 0.0f;

                if(MessageMenu.messageText.maxVisibleCharacters == dialogueList[currentDialogueLevel][currentDialogueIndex].message.Length
                && dialogueList[currentDialogueLevel][currentDialogueIndex].menuOptions != null)
                    InitiateSubmenu();
            }
        }
    }

    void InitiateSubmenu()
    {
        menuGradientControllers.Clear();
        targetGradientControllerList.Clear();
        currentInput = "";
        selectedItemList.Clear();
        selectedItemMasterList.Clear();

        MessageSubmenu.Instance.GetComponent<Menu>().SetBorderSize(MessageMenu.MESSAGE_SUBMENU_SIZE);
        MessageSubmenu.Instance.GetComponent<RectTransform>().anchoredPosition = MessageMenu.MESSAGE_SUBMENU_LOCATION;

        Transform menuParent = MessageSubmenu.Instance.transform.parent;
        int previousIndex = MessageSubmenu.Instance.transform.GetSiblingIndex();
        MessageSubmenu.Instance.transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);
        Vector2 submenuLocation = MessageSubmenu.Instance.GetComponent<RectTransform>().anchoredPosition;
        MessageSubmenu.Instance.transform.SetParent(menuParent, true);
        MessageSubmenu.Instance.transform.SetSiblingIndex(previousIndex);

        MessageSubmenu.Instance.gameObject.SetActive(true);
        MessageSubmenu.TEXT_CONTAINER.SetActive(false);
        MessageSubmenu.Instance.GetComponent<Menu>().ResizeMenu(new Vector2(MessageMenu.MESSAGE_SUBMENU_SIZE.x, MessageMenu.MESSAGE_SUBMENU_SIZE.y + (MessageSubmenu.TEXT_CONTAINER.transform.GetChild(0).GetComponent<RectTransform>().sizeDelta.y * dialogueList[currentDialogueLevel][currentDialogueIndex].menuOptions.Count)), submenuLocation, false);
    }

    public void GetInput()
    {
        // Draw All Characters //
        if(Input.anyKeyDown && MessageMenu.messageText.maxVisibleCharacters < dialogueList[currentDialogueLevel][currentDialogueIndex].message.Length) {
            MessageMenu.messageText.maxVisibleCharacters = dialogueList[currentDialogueLevel][currentDialogueIndex].message.Length;

            if(dialogueList[currentDialogueLevel][currentDialogueIndex].menuOptions != null)
                InitiateSubmenu();
        }

        // OR Get Menu Option Input //
        else if(dialogueList[currentDialogueLevel][currentDialogueIndex].menuOptions != null) {
            if(MessageSubmenu.Instance.gameObject.activeInHierarchy && MessageSubmenu.Instance.gameObject.GetComponent<MessageSubmenu>().resizeTimer == 1.0)
                GetDialogueInput();
        }
        
        // OR Update Current Message //
        else if(Input.anyKeyDown && currentDialogueIndex >= 0 && currentDialogueIndex < dialogueList[currentDialogueLevel].Count) {
            
            // Set Next Message //
            if(currentDialogueIndex < dialogueList[currentDialogueLevel].Count - 1)
                SetNextMessage();

            // OR End Dialogue //
            else {
                currentDialogueLevel = "Default";
                currentDialogueIndex = 0;

                MessageMenu.messageText.text = "";
                MessageMenu.Instance.ResizeMenu(new Vector2(50.0f, BattleMenu.ATTACK_MESSAGE_SIZE.y), new Vector2((Screen.width / 2.0f) - (50.0f / 2.0f), BattleMenu.ATTACK_MESSAGE_LOCATION.y - 30.0f), false);
            }
        }
    }

    void GetDialogueInput()
    {
        string previousInput = currentInput;

        // Backspace (Press) //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            GameOptions.backspaceTick = 0.0f;
        }

        // Return //
        else if(Input.GetKey(KeyCode.Return)) {
            if(currentInput.Length > 0
            && dialogueList[currentDialogueLevel][currentDialogueIndex].menuOptions != null
            && selectedItemList.Count > 0) {
                if(dialogueList[currentDialogueLevel][currentDialogueIndex].menuOptions[selectedItemList[0]].changeDialogueLevel.Equals("Open Shop") && npc.shopData != null)
                    OverworldUI.InitializeShopScreen(npc.shopData);
                else
                    ChooseDialogueOption(selectedItemList[0]);
            }
        }

        // Menu Input //
        else if(Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();
            List<string> menuOptions = dialogueList[currentDialogueLevel][currentDialogueIndex].GetMenuOptionsAsStrings();

            // First Letter Input //
            if(currentInput.Length == 0) {
                for(int i = 0; i < menuOptions.Count; i++) {
                    if(targetChar.Equals(MessageSubmenu.TEXT_CONTAINER.transform.GetChild(i).GetComponent<TMP_Text>().text[0].ToString().ToLower())) {
                        selectedItemList.Add(i);
                        selectedItemMasterList.Add(i);

                        targetGradientControllerList.Add(MessageSubmenu.TEXT_CONTAINER.transform.GetChild(i).GetComponent<TMP_AnimatedGradientController>());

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
                    if((currentInput + targetChar).Equals(menuOptions[selectedItemList[i]].Substring(0, currentInput.Length + 1).ToLower())) {
                        noMatchesCheck = false;
                        break;
                    }
                }

                // Parse Input, Add No-Longer Active Selected Items, Add Target Gradient Controllers //
                List<int> removeIndexList = new List<int>();
                bool inputAdded = false;
                bool inputMatch = false;
                for(int i = 0; i < selectedItemMasterList.Count; i++) {
                    if(selectedItemList.Contains(selectedItemMasterList[i])) {
                        int targetIndex = selectedItemMasterList[i];
                        string targetName = menuOptions[targetIndex];

                        if(currentInput.Length < targetName.Length
                        && targetChar.Equals(targetName[currentInput.Length].ToString().ToLower())) {
                            if(!inputAdded)
                                inputAdded = true;
                            if((currentInput + targetChar).Equals(targetName.ToLower())) {
                                if(dialogueList[currentDialogueLevel][currentDialogueIndex].menuOptions[targetIndex].changeDialogueLevel.Equals("Open Shop") && npc.shopData != null)
                                    OverworldUI.InitializeShopScreen(npc.shopData);
                                else
                                    ChooseDialogueOption(targetIndex);
                                
                                inputMatch = true;
                            }
                        }
                        else if(!noMatchesCheck)
                            removeIndexList.Add(targetIndex);
                    }
                }

                // Remove No-Longer Active Selected Items & Gradient Controllers //
                for(int i = removeIndexList.Count - 1; i >= 0; i--) {
                    MessageSubmenu.TEXT_CONTAINER.transform.GetChild(removeIndexList[i]).GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                    targetGradientControllerList.Remove(MessageSubmenu.TEXT_CONTAINER.transform.GetChild(removeIndexList[i]).GetComponent<TMP_AnimatedGradientController>());
                    selectedItemList.Remove(removeIndexList[i]);
                }

                if(inputAdded && !inputMatch) currentInput += targetChar;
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
                            string targetName = "";

                            if(!selectedItemList.Contains(selectedItemMasterList[i])
                            && currentInput.Length <= targetName.Length
                            && currentInput.Equals(targetName.Substring(0, currentInput.Length).ToLower())) {
                                selectedItemList.Add(selectedItemMasterList[i]);

                                if(!targetGradientControllerList.Contains(MessageSubmenu.TEXT_CONTAINER.transform.GetChild(selectedItemMasterList[i]).GetComponent<TMP_AnimatedGradientController>()))
                                    targetGradientControllerList.Add(MessageSubmenu.TEXT_CONTAINER.transform.GetChild(selectedItemMasterList[i]).GetComponent<TMP_AnimatedGradientController>());
                            }
                        }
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

    public void ChooseDialogueOption(int optionIndex)
    {
        selectedItemList.Clear();
        selectedItemMasterList.Clear();
        currentInput = "";

        MessageSubmenu.optionChoiceIndex = optionIndex;

        Transform menuParent = MessageSubmenu.Instance.transform.parent;
        int previousIndex = MessageSubmenu.Instance.transform.GetSiblingIndex();
        MessageSubmenu.Instance.transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);
        Vector2 submenuLocation = MessageSubmenu.Instance.GetComponent<RectTransform>().anchoredPosition;
        MessageSubmenu.Instance.transform.SetParent(menuParent, true);
        MessageSubmenu.Instance.transform.SetSiblingIndex(previousIndex);

        MessageSubmenu.TEXT_CONTAINER.SetActive(false);
        MessageSubmenu.Instance.ResizeMenu(MessageMenu.MESSAGE_SUBMENU_SIZE, submenuLocation, false);
    }

    public void SetNextMessage()
    {
        if(dialogueList.ContainsKey(currentDialogueLevel)
        && currentDialogueIndex < dialogueList[currentDialogueLevel].Count) {
            currentDialogueIndex += 1;
            MessageMenu.messageText.text = dialogueList[currentDialogueLevel][currentDialogueIndex].message;
            MessageMenu.messageText.maxVisibleCharacters = 0;
            MessageSubmenu.targetDialogue = dialogueList[currentDialogueLevel][currentDialogueIndex];
        }
    }
    
    public void SetNextMessage(int menuOptionIndex)
    {
        DialogueMenuOption menuOption = dialogueList[currentDialogueLevel][currentDialogueIndex].menuOptions[menuOptionIndex];
        MessageSubmenu.optionChoiceIndex = -1;

        // End Dialogue //
        if(menuOption.changeDialogueLevel.Equals("End Dialogue")) {
            currentDialogueLevel = "Default";
            currentDialogueIndex = 0;

            MessageMenu.messageText.text = "";
            MessageMenu.Instance.ResizeMenu(new Vector2(50.0f, BattleMenu.ATTACK_MESSAGE_SIZE.y), new Vector2((Screen.width / 2.0f) - (50.0f / 2.0f), BattleMenu.ATTACK_MESSAGE_LOCATION.y - 30.0f), false);
        }

        // Change Dialogue Level //
        else {
            if(dialogueList.ContainsKey(menuOption.changeDialogueLevel) && menuOption.changeDialogueIndex < dialogueList[menuOption.changeDialogueLevel].Count) {
                currentDialogueLevel = menuOption.changeDialogueLevel;
                currentDialogueIndex = menuOption.changeDialogueIndex - 1;
            }
            else {
                currentDialogueLevel = "Default";
                currentDialogueIndex = -1;
            }

            SetNextMessage();
        }
    }
}
