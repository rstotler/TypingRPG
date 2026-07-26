using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleLogic : MonoBehaviour
{
    public static GameObject BATTLE_EFFECTS;

    public static string initPhase = "";
    public static string currentPhase = "Player Wait";

    public static Dictionary<string, float> playerActionTimer = new Dictionary<string, float>();

    public static List<Mob> mobList = new List<Mob>();
    public static GameObject selectedMob = null;
    public static List<Mob> destroyedMobList = new List<Mob>();

    public static List<BattleAction> actionList = new List<BattleAction>();
    public static BattleAction currentActiveBattleAction = null;

    public static List<string> initialAttackMessage = null;
    public static float endBattleCountdown = 0.0f;
    public static bool endBattleCheck = false;
    public static string endBattleType = "Default";

    void Awake()
    {
        BATTLE_EFFECTS = transform.Find("Battle Effects").gameObject;
    }

    public static void StartBattleData()
    {
        GameLogic.player.GenerateAttackInputStrings();

        currentPhase = "Player Wait";
        actionList.Clear();
        currentActiveBattleAction = null;
        endBattleCheck = false;
        playerActionTimer.Clear();

        MessageMenu.Instance.gameObject.SetActive(false);
        
        BattleMenu.itemsText.GetComponent<TMP_Text>().text = BattleInput.menuLevels[2];

        BattleInput.targetGradientControllerList.Clear();
        BattleInput.InitiateGradientControllers("Main Menu");

        PlayerMenu.Instance.currentDisplayHealth = GameLogic.player.currentHealth;
        PlayerMenu.Instance.currentDisplayMagic = GameLogic.player.currentMagic;
        PlayerMenu.Instance.SetPlayerHealth(GameLogic.player.currentHealth);
        PlayerMenu.Instance.SetPlayerMana(GameLogic.player.currentMagic);

        //string mobLocationList = new List<string>() {"List 1", "List 2"}[Random.Range(0, 2)];
        string mobLocationList = "List 1"; // Debug
        LoadMobs(mobLocationList);
        ChangeSelectedMob("Right");

        EnemySelectReticle.Instance.gameObject.SetActive(false);
        
        InitiatePhaseChange("Player Wait", true);

        if(initialAttackMessage != null)
            actionList.Add(new BattleAction(new AttackMessage(initialAttackMessage)));
    }

    static void LoadMobs(string targetLocationList)
    {
        // Destroy Previous Mobs //
        for(int i = 0; i < BattleUI.ENEMY_LIST.transform.childCount; i++)
            Destroy(BattleUI.ENEMY_LIST.transform.GetChild(i).gameObject);
        mobList.Clear();

        // Load New Mobs //
        for(int i = 0; i < BattleUI.ENEMY_LOCATIONS.transform.Find(targetLocationList).childCount; i++) {
            Vector3 targetPosition = BattleUI.ENEMY_LOCATIONS.transform.Find(targetLocationList).GetChild(i).position;

            GameObject mob = Instantiate(Resources.Load<GameObject>("Prefabs/BattleScreen/Mob"));
            mob.name = "Mob";
            mob.transform.Find("Image").gameObject.GetComponent<Image>().sprite = Resources.Load<Sprite>("Images/Enemies/Wolf");
            mob.transform.parent = BattleUI.ENEMY_LIST.transform;
            mob.transform.position = targetPosition;
            mob.transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);

            mobList.Add(mob.GetComponent<Mob>());
        }
    }

    void Update()
    {
        DestroyedMobsCheck();

        if(BattleMenu.Instance.resizeTimer == 1.0
        && currentActiveBattleAction == null)
            UpdatePlayerTurn();

        if(currentActiveBattleAction == null)
            UpdateMobCombatTimers();

        if(currentActiveBattleAction != null || actionList.Count > 0)
            UpdateCurrentBattleAction();

        UpdatePlayerActionTimers();
        EndBattleCheck();
    }

    void DestroyedMobsCheck()
    {
        if(currentActiveBattleAction == null) {
            foreach(Mob mob in destroyedMobList) {
                if(mobList.Contains(mob)) {
                    if(selectedMob != null && selectedMob.GetComponent<Mob>() == mob) {
                        if(mobList.Count > 1)
                            ChangeSelectedMob("Right");
                        else {
                            selectedMob = null;
                            BattleUI.ENEMY_SELECT_RETICLE.SetActive(false);
                        }
                    }

                    if(mobList.Count == 1) {
                        endBattleCountdown = 1.0f;
                        if(mobList[0].destructionInitiated.Equals("Fleeing"))
                            endBattleType = "Enemies Flee";
                    }

                    mobList.Remove(mob);
                    GameObject.Destroy(mob.gameObject);
                }
            }

            if(destroyedMobList.Count > 0)
                destroyedMobList.Clear();
        }
    }

    void UpdatePlayerActionTimers()
    {
        if(playerActionTimer.Count > 0) {
            List<string> keyList = new List<string>(playerActionTimer.Keys);
            bool runAwayCheck = false;

            for(int i = 0; i < keyList.Count; i++) {
                // Do Not Reduce Flee Timer While There Is An Active Combat Action //
                if(!(keyList[i].Equals("Flee") && currentActiveBattleAction != null)) {
                    playerActionTimer[keyList[i]] -= Time.deltaTime;
                    if(playerActionTimer[keyList[i]] <= 0.0) {
                        playerActionTimer.Remove(keyList[i]);
                        
                        if(keyList[i].Equals("Flee"))
                            runAwayCheck = FleeCheck();
                    }
                }
            }
            if(playerActionTimer.Count == 0) {
                BattleMenu.actionText.SetActive(false);

                initPhase = "Player Wait";
                if(!runAwayCheck) StartCurrentPhase();
            }
        }
    }

    bool FleeCheck()
    {
        bool runAwayCheck = false;

        // Failed To Run Away //
        if(Random.Range(0, 3) == 0) {
            AttackMessage attackMessage = new AttackMessage(new List<string>() { "You couldn't get away!" });
            actionList.Insert(0, new BattleAction(attackMessage));
        }

        // Successfully Ran Away //
        else {
            AttackMessage attackMessage = new AttackMessage(new List<string>() { "You got away safely!" });
            actionList.Insert(0, new BattleAction(attackMessage));
            attackMessage.endBattleMessage = true;
            runAwayCheck = true;
        }

        return runAwayCheck;
    }

    void EndBattleCheck()
    {
        if(endBattleCountdown > 0.0) {
            endBattleCountdown -= Time.deltaTime;
            if(endBattleCountdown <= 0.0) {
                AttackMessage attackMessage = null;

                if(endBattleType.Equals("Enemies Flee"))
                    attackMessage = new AttackMessage(new List<string>() { "The enemy got away!" });
                else
                    attackMessage = new AttackMessage(new List<string>() { "Yaa! You won da fight!!", "Gained some experience points!" });

                attackMessage.endBattleMessage = true;
                BattleAction endBattleBattleMessage = new BattleAction(attackMessage);
                actionList.Insert(0, endBattleBattleMessage);
            }
        }

        else if(int.Parse(PlayerMenu.healthText.GetComponent<TMP_Text>().text, NumberStyles.AllowThousands) <= 0) {
            AttackMessage attackMessage = new AttackMessage(new List<string>() { "You collapse due to blood loss.." });
            attackMessage.endBattleMessage = true;
            BattleAction endBattleBattleMessage = new BattleAction(attackMessage);
            actionList.Insert(0, endBattleBattleMessage);
        }

        if(endBattleCheck) {
            for(int i = 0; i < mobList.Count; i++)
                GameObject.Destroy(mobList[i].gameObject);
            mobList.Clear();
            destroyedMobList.Clear();

            GameLogic.ReturnToOverworldFromBattle();
        }
    }

    public static void InitiatePhaseChange(string targetPhase, bool instantResize)
    {
        initPhase = targetPhase;

        if(targetPhase.Equals("Player Attack")) {
            BattleMenu.battleMenuItems.SetActive(false);
            BattleMenu.Instance.ResizeMenu(BattleMenu.WAIT_PHASE_MENU_SIZE, BattleMenu.WAIT_PHASE_MENU_LOCATION, instantResize);
            
            if(GameLogic.player.currentBattleAction != null
            && GameLogic.player.currentBattleAction.attack != null
            && GameLogic.player.currentBattleAction.attack.keyName.Equals("Cast")) {
                BattleMenu.castMenuItems.SetActive(false);
                PlayerMenu.Instance.MoveMenu(BattleMenu.PLAYER_MENU_LOCATION, false);
            }

            BattleUI.ENEMY_SELECT_RETICLE.SetActive(false);
        }

        else if(targetPhase.Equals("Player Use Item")) {
            BattleMenu.skillsItemsMenuItems.SetActive(false);
            BattleMenu.Instance.ResizeMenu(BattleMenu.WAIT_PHASE_MENU_SIZE, BattleMenu.WAIT_PHASE_MENU_LOCATION, instantResize);
            PlayerMenu.Instance.MoveMenu(new Vector2(BattleMenu.WAIT_PHASE_MENU_LOCATION.x - BattleMenu.PLAYER_MENU_SIZE.x - 10.0f, BattleMenu.PLAYER_MENU_LOCATION.y), false);

            BattleUI.ENEMY_SELECT_RETICLE.SetActive(false);
        }

        else if(targetPhase.Equals("Player Use Skill")) {
            
        }

        else if(targetPhase.Equals("Player Performing Action")) {
            BattleMenu.battleMenuItems.SetActive(false);
            BattleMenu.Instance.ResizeMenu(BattleMenu.WAIT_PHASE_MENU_SIZE, BattleMenu.WAIT_PHASE_MENU_LOCATION, instantResize);

            BattleUI.ENEMY_SELECT_RETICLE.SetActive(false);
        }

        else if (targetPhase.Equals("Player Wait")) {
            BattleMenu.battleMenuItems.SetActive(false);
            BattleMenu.Instance.ResizeMenu(BattleMenu.WAIT_PHASE_MENU_SIZE, BattleMenu.WAIT_PHASE_MENU_LOCATION, instantResize);
        }

        else if (targetPhase.Equals("Input Command")) {
            BattleMenu.waitMenuItems.SetActive(false);
            BattleMenu.Instance.ResizeMenu(BattleMenu.MENU_SIZE, BattleMenu.MENU_LOCATION, instantResize);

            BattleInput.currentMenuInputLevel = "Main Menu";
            BattleInput.processMenuInput = "";
            BattleInput.currentInput = "";

            BattleMenu.attackText.GetComponent<TMP_Text>().text = GameLogic.player.attackInputStrings[0];
            BattleMenu.itemsText.GetComponent<TMP_Text>().text = BattleInput.menuLevels[2];
        }
    }

    public static void StartCurrentPhase()
    {
        // Occurs After Menu Finishes Opening //

        currentPhase = initPhase;
        initPhase = "";

        if(currentPhase.Equals("Player Attack")) {
            GameLogic.player.waitTimer = 0.0f;

            BattleMenu.waitMenuItems.SetActive(true);

            Vector2 waitBarSize = BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta;
            waitBarSize.x = BattleMenu.WAIT_BAR_SIZE * 1.0f;
            BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta = waitBarSize;

            string actionTextString = "Preparing..";
            if(GameLogic.player.currentBattleAction != null && GameLogic.player.currentBattleAction.attack != null
            && GameLogic.player.currentBattleAction.attack.keyName.Equals("Cast"))
                actionTextString = "Casting..";
            BattleMenu.actionText.SetActive(true);
            BattleMenu.actionText.GetComponent<TMP_Text>().text = actionTextString;
            BattleMenu.actionText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
        }

        else if(currentPhase.Equals("Player Use Item")) {
            GameLogic.player.waitTimer = 0.0f;

            BattleMenu.waitMenuItems.SetActive(true);

            Vector2 waitBarSize = BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta;
            waitBarSize.x = BattleMenu.WAIT_BAR_SIZE;
            BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta = waitBarSize;

            BattleMenu.actionText.SetActive(true);
            BattleMenu.actionText.GetComponent<TMP_Text>().text = "Preparing..";
            BattleMenu.actionText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
        }

        else if(currentPhase.Equals("Player Performing Action")) { // Block, Dodge, Parry, Flee
            BattleMenu.waitMenuItems.SetActive(true);
            BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta = new Vector2(BattleMenu.WAIT_BAR_SIZE, BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta.y);

            string actionStringRaw = new List<string>(playerActionTimer.Keys)[0];
            string actionString = "";
            if(actionStringRaw.Equals("Dodge")) actionString = "Dodging..";
            else actionString = actionStringRaw + "ing..";
            
            if(!BattleMenu.actionText.activeInHierarchy) BattleMenu.actionText.SetActive(true);
            BattleMenu.actionText.GetComponent<TMP_Text>().text = actionString;
            BattleMenu.actionText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
        }

        else if(currentPhase.Equals("Player Wait")) {
            GameLogic.player.waitTimer = 0.0f;

            BattleMenu.waitMenuItems.SetActive(true);
            BattleMenu.actionText.SetActive(false);

            Vector2 waitBarSize = BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta;
            waitBarSize.x = BattleMenu.WAIT_BAR_SIZE * 0.01f;
            BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta = waitBarSize;
        }

        else if(currentPhase.Equals("Input Command")) {
            BattleMenu.battleMenuItems.SetActive(true);
            BattleInput.targetGradientControllerList.Clear();

            BattleInput.InitiateGradientControllers("Main Menu");

            if(mobList.Count > 0)
                BattleUI.ENEMY_SELECT_RETICLE.SetActive(true);
        }
    }
     
    void UpdatePlayerTurn()
    {
        // Function Is Only Active While BattleMenu Is Fully Resized //

        if(currentPhase.Equals("Player Attack"))
            GameLogic.player.UpdateAttackPhase();

        else if(currentPhase.Equals("Player Use Item"))
            GameLogic.player.UpdateUseItemPhase();

        else if(currentPhase.Equals("Player Performing Action")) {
            if(playerActionTimer.Count > 0) {
                string actionString = new List<string>(playerActionTimer.Keys)[0];
                float actionPercent = playerActionTimer[actionString];
                float actionPercentTotal = 1.0f;
                if(actionString.Equals("Dodge")) actionPercentTotal = GameLogic.player.dodgeTime;
                else if(actionString.Equals("Parry")) actionPercentTotal = GameLogic.player.parryTime;
                else if(actionString.Equals("Flee")) actionPercentTotal = GameLogic.player.fleeTime;

                Vector2 waitBarSize = BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta;
                waitBarSize.x = BattleMenu.WAIT_BAR_SIZE * (actionPercent / actionPercentTotal);
                BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta = waitBarSize;
            }
        }

        else if (currentPhase.Equals("Player Wait")) {
            GameLogic.player.waitTimer += GameLogic.player.waitSpeed * Time.deltaTime;
            if(GameLogic.player.waitTimer > 1.0) GameLogic.player.waitTimer = 1.0f;

            Vector2 waitBarSize = BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta;
            waitBarSize.x = BattleMenu.WAIT_BAR_SIZE * GameLogic.player.waitTimer;
            BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta = waitBarSize;

            if(GameLogic.player.waitTimer == 1.0)
                InitiatePhaseChange("Input Command", false);
        }
    }

    void UpdateMobCombatTimers()
    {
        foreach(Mob mob in mobList)
            if(mob.destructionInitiated.Equals(""))
                mob.UpdateCombatTimers();
    }

    void UpdateCurrentBattleAction()
    {
        // Initiate New Battle Action //
        if(currentActiveBattleAction == null && actionList.Count > 0 && mobList.Count > 0 && (actionList[0].attack != null || actionList[0].itemAction != null)) {
            currentActiveBattleAction = actionList[0];
            actionList.RemoveAt(0);

            // Attack //
            if(currentActiveBattleAction.attack != null) {
                if(currentActiveBattleAction.ownerPlayer != null) currentActiveBattleAction.attack.InitiatePlayerAttack();
                else if(currentActiveBattleAction.ownerMob != null) currentActiveBattleAction.attack.InitiateMobAttack();
            }

            // Item //
            else if(currentActiveBattleAction.itemAction != null)
                currentActiveBattleAction.InitiateItemAction();
        }

        // Attack Message //
        else if(currentActiveBattleAction == null && actionList.Count > 0 && actionList[0].attackMessage != null) {
            currentActiveBattleAction = actionList[0];
            actionList.RemoveAt(0);

            MessageMenu.Instance.InitiateAttackMessage();
            MessageMenu.endBattleMessage = currentActiveBattleAction.attackMessage.endBattleMessage;
        }

        // Update Action //
        else if(currentActiveBattleAction != null) {
            currentActiveBattleAction.Update();

            // Change Turn Phase (Player) //
            if(currentActiveBattleAction != null
            && currentActiveBattleAction.destroyCheck
            && currentActiveBattleAction.ownerPlayer != null) {
                if(currentActiveBattleAction.attack != null)
                    GameObject.Destroy(currentActiveBattleAction.attack.attackEffectGameObject);
                currentActiveBattleAction = null;

                InitiatePhaseChange("Player Wait", true);
            }

            // Change Turn Phase (Mob) //
            else if(currentActiveBattleAction != null
            && currentActiveBattleAction.destroyCheck
            && currentActiveBattleAction.ownerMob != null) {
                currentActiveBattleAction = null;
            }
        }
    }

    public static void ChangeSelectedMob(string targetKey)
    {
        // Get Next Target Mob // 
        int selectedMobIndex;
        if(selectedMob != null && mobList.Contains(selectedMob.GetComponent<Mob>()))
            selectedMobIndex = mobList.IndexOf(selectedMob.GetComponent<Mob>());
        else selectedMobIndex = 0;

        for(int i = 0; i < mobList.Count; i++) {
            if(targetKey.Equals("Left")) selectedMobIndex -= 1;
            else if(targetKey.Equals("Right")) selectedMobIndex += 1;
            if(selectedMobIndex < 0) selectedMobIndex = mobList.Count - 1;
            else if(selectedMobIndex >= mobList.Count) selectedMobIndex = 0;

            if(!(mobList[selectedMobIndex].destructionInitiated.Equals("Fleeing")
            && mobList[selectedMobIndex].gameObject.transform.Find("Image").GetComponent<Image>().material.GetFloat("_AlphaFadeAlpha") <= 0.0))
                break;
        }

        // Update Reticle //
        if(selectedMobIndex >= 0 && selectedMobIndex < mobList.Count && selectedMob != mobList[selectedMobIndex].gameObject) {
            selectedMob = mobList[selectedMobIndex].gameObject;
            BattleUI.ENEMY_SELECT_RETICLE.transform.position = selectedMob.transform.position;
        }
    }
}
