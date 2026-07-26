using TMPro;
using UnityEngine;

public class MessageMenu : Menu
{
    // Responsible For Overworld Message, Attack Message AND Attack Name Menu //

    public static MessageMenu Instance;

    public static Vector2 MESSAGE_SUBMENU_LOCATION;
    public static Vector2 MESSAGE_SUBMENU_SIZE;

    public static TMP_Text attackNameText;
    public static TMP_Text messageText;

    public static bool isDialogueMessage = false;
    public static bool isAttackMessage = false;
    public static bool endBattleMessage = false;
    public static float decayTimer = 0.0f;

    void Awake()
    {
        base.Awake();

        Instance = this;

        MESSAGE_SUBMENU_LOCATION = new Vector2(1300.0f, 30.0f);
        MESSAGE_SUBMENU_SIZE = new Vector2(200.0f, 50.0f);

        attackNameText = transform.Find("Attack Name Text").GetComponent<TMP_Text>();
        messageText = transform.Find("Attack Message Text").GetComponent<TMP_Text>();
    }

    void Start()
    {
        gameObject.SetActive(false);
    }

    void Update()
    {
        base.Update();
        
        if(resizeTimer == 1.0) {

            // Dialogue Message Finished Closing //
            if(isDialogueMessage
            && currentSize.x == 50.0) {
                UI.MESSAGE_MENU.SetActive(false);
                OverworldLogic.currentActiveDialogue = null;
                OverworldInput.targetInputMoveDirections.Clear();
            }

            // Attack Message Finished Closing (End Battle) //
            else if(endBattleMessage
            && BattleLogic.endBattleCountdown <= 0.0
            && currentSize.x == 50.0) {
                BattleLogic.endBattleCheck = true;
                endBattleMessage = false;
            }

            // Attack Message Finished Closing //
            else if(BattleLogic.currentActiveBattleAction != null
            && BattleLogic.currentActiveBattleAction.attackMessage != null
            && BattleLogic.currentActiveBattleAction.attackMessage.destroyCheck) {
                UI.MESSAGE_MENU.SetActive(false);
                BattleLogic.currentActiveBattleAction = null;
            }

            // End Battle After Fleeing //
            else if (BattleLogic.currentActiveBattleAction != null
            && BattleLogic.currentActiveBattleAction.attackMessage != null
            && BattleLogic.currentActiveBattleAction.attackMessage.endBattleMessage
            && currentSize.x == 50.0)
                BattleLogic.endBattleCheck = true;
        }

        // Attack Name Decay Timer //
        if(!isAttackMessage && !isDialogueMessage && decayTimer > 0.0) {
            decayTimer -= Time.deltaTime;
            if(decayTimer <= 0.0)
                gameObject.SetActive(false);
        }
    }

    public void InitiateDialogueMessage(NPC npc)
    {
        npc.dialogueSequence.npc = npc;
        npc.dialogueSequence.currentDialogueIndex = -1;
        npc.dialogueSequence.firstUpdate = true;
        OverworldLogic.currentActiveDialogue = npc.dialogueSequence;

        OverworldInput.ResetMenuInput();

        isAttackMessage = false;
        isDialogueMessage = true;

        attackNameText.text = "";
        messageText.text = "";

        Transform menuParent = transform.parent;
        int previousIndex = transform.GetSiblingIndex();
        transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);
        SetBorderSize(new Vector2(50.0f, BattleMenu.ATTACK_MESSAGE_SIZE.y));
        gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2((Screen.width / 2.0f) - (50.0f / 2.0f), BattleMenu.ATTACK_MESSAGE_LOCATION.y - 30.0f);
        transform.SetParent(menuParent, true);
        transform.SetSiblingIndex(previousIndex);

        UI.MESSAGE_MENU.SetActive(true);
        MessageSubmenu.Instance.gameObject.SetActive(false);

        float menuPadding = 80.0f;
        messageText.GetComponent<RectTransform>().sizeDelta = new Vector2(BattleMenu.ATTACK_MESSAGE_SIZE.x - menuPadding, BattleMenu.ATTACK_MESSAGE_SIZE.y - menuPadding);
        messageText.GetComponent<RectTransform>().localPosition = new Vector3(menuPadding / 2.0f, menuPadding / 2.0f, 0);

        ResizeMenu(BattleMenu.ATTACK_MESSAGE_SIZE, new Vector2(BattleMenu.ATTACK_MESSAGE_LOCATION.x, BattleMenu.ATTACK_MESSAGE_LOCATION.y - 30.0f), false);
    }

    public void InitiateAttackMessage()
    {
        isAttackMessage = true;
        isDialogueMessage = false;

        attackNameText.text = "";
        messageText.text = "";

        Transform menuParent = transform.parent;
        int previousIndex = transform.GetSiblingIndex();
        transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);
        SetBorderSize(new Vector2(50.0f, BattleMenu.ATTACK_MESSAGE_SIZE.y));
        gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2((Screen.width / 2.0f) - (50.0f / 2.0f), BattleMenu.ATTACK_MESSAGE_LOCATION.y);
        transform.SetParent(menuParent, true);
        transform.SetSiblingIndex(previousIndex);

        UI.MESSAGE_MENU.SetActive(true);
        MessageSubmenu.Instance.gameObject.SetActive(false);

        float menuPadding = 80.0f;
        messageText.GetComponent<RectTransform>().sizeDelta = new Vector2(BattleMenu.ATTACK_MESSAGE_SIZE.x - menuPadding, BattleMenu.ATTACK_MESSAGE_SIZE.y - menuPadding);
        messageText.GetComponent<RectTransform>().localPosition = new Vector3(menuPadding / 2.0f, menuPadding / 2.0f, 0);

        ResizeMenu(BattleMenu.ATTACK_MESSAGE_SIZE, BattleMenu.ATTACK_MESSAGE_LOCATION, false);
    }

    public void InitiateAttackName(string attackNameString)
    {
        isAttackMessage = false;
        isDialogueMessage = false;

        attackNameText.text = attackNameString;
        messageText.text = "";

        Transform menuParent = transform.parent;
        int previousIndex = transform.GetSiblingIndex();
        transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);
        SetBorderSize(BattleMenu.ATTACK_NAME_SIZE);
        gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2((Screen.width / 2.0f) - (BattleMenu.ATTACK_NAME_SIZE.x / 2.0f), Screen.height - BattleMenu.ATTACK_NAME_SIZE.y - 10.0f);
        transform.SetParent(menuParent, true);
        transform.SetSiblingIndex(previousIndex);

        UI.MESSAGE_MENU.SetActive(true);
        MessageSubmenu.Instance.gameObject.SetActive(false);

        decayTimer = 1.15f;
    }
}
