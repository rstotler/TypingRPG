using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Attack
{
    public BattleAction battleAction = null;

    public bool isInitiated = false;

    public FX_MultiEffectController multiEffectController = null;
    public GameObject attackEffectGameObject = null;

    List<EnemyAttackSet> enemyAttackSets = null;
    bool attackSetFinished = false;
    bool isFirstSet = true;
    public bool isInputAttack;
    bool isSimultaneousAttack;

    GameObject attackInputLocations = null;
    public List<GameObject> enemyInputAttackList = null;
    public List<int> enemyInputAttackPositionIndexList = null;
    public List<EnemyAttackShape> attackShapeList = null;

    string currentInput = "";
    List<GameObject> currentInputAttacksWithInput = null;

    public string keyName = "";

    string attackName = "Default Attack Name";

    public float castTimer = 0.0f;
    public float castSpeed = 0.70f;

    float attackCountdownLength = 0.90f;
    float attackCountdown;
    float attackCooldownLength = 1.25f;
    float attackCooldown = 0.0f;
    int attackCountMax;
    int attackGeneratedCount = 0;

    public bool destroyCheck = false;

    public Attack(string keyName)
    {
        this.keyName = keyName;
    }

    public Attack(string keyName, List<EnemyAttackSet> attackSets)
    {
        this.keyName = keyName;

        enemyAttackSets = attackSets;
        enemyInputAttackList = new List<GameObject>();
        currentInputAttacksWithInput = new List<GameObject>();
        enemyInputAttackPositionIndexList = new List<int>();
    }

    public void InitiatePlayerAttack()
    {
        if(keyName.Equals("Bash") || keyName.Equals("Slash") || keyName.Equals("Stab") || keyName.Equals("Shoot")) {
            attackEffectGameObject = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/BattleScreen/AttackEffects/Sword Slash"));
            attackEffectGameObject.transform.parent = BattleLogic.BATTLE_EFFECTS.transform;
            attackEffectGameObject.name = "Sword Slash";
            attackEffectGameObject.GetComponent<AttackEffectSwordSlash>().InitiateAttackEffect(this, battleAction.targetMob);
        }

        else if(keyName.Equals("Cast")) {
            attackCooldown = 1.25f;
        }

        BattleMenu.actionText.SetActive(false);
    }

    public void InitiateMobAttack()
    {
        attackCountdown = attackCountdownLength;

        MessageMenu.Instance.InitiateAttackName(attackName);

        if(enemyAttackSets.Count > 0)
            attackCountMax = enemyAttackSets[0].attackCountMax;

        // White Color Flash (Pre-Attack) //
        multiEffectController.StartColorFlash(new Color(1.0f, 1.0f, 1.0f), 2);
    }
    
    public void UpdateCurrentPlayerAttack()
    {
        if(attackCooldown > 0.0) {
            attackCooldown -= Time.deltaTime;
            if(attackCooldown <= 0.0) {
                destroyCheck = true;
            }
        }

        if(destroyCheck)
            battleAction.destroyCheck = true;
    }

    public void UpdateCurrentMobAttack()
    {
        if(multiEffectController.colorFlashCount != multiEffectController.colorFlashMaxCount)
            return;

        int attackShapeIndex = -1;
        if(enemyInputAttackPositionIndexList.Count > 0)
            attackShapeIndex = enemyInputAttackPositionIndexList[0];

        // Update Pre-Attack //
        if(attackCountdown > 0.0) {

            if(attackCountdown <= attackCountdownLength / 2
            && !battleAction.ownerMob.spriteAction.Equals("Attack"))
                battleAction.ownerMob.UpdateSpriteAction("Attack");

            attackCountdown -= Time.deltaTime;
            if(attackCountdown <= 0.0) {

                // White Color Flash (Pre-Attack) //
                if(!isFirstSet)
                    multiEffectController.StartColorFlash(new Color(0.90f, 0.90f, 0.90f), 2);

                // Set Next Enemy Attack Set //
                if(enemyAttackSets.Count > 0) {
                    isInputAttack = enemyAttackSets[0].isInputAttack;
                    attackCountMax = enemyAttackSets[0].attackCountMax;
                    isSimultaneousAttack = enemyAttackSets[0].isSimultaneousAttack;
                    attackInputLocations = BattleUI.ENEMY_ATTACK_INPUT_LOCATIONS.transform.Find(enemyAttackSets[0].locationPatternName).gameObject;

                    attackShapeList = enemyAttackSets[0].attackShapeList;

                    if(attackShapeIndex != -1) {
                        attackShapeList[attackShapeIndex].enemyShapeAttackPositionIndexList.Clear();
                        for(int i = 0; i < attackShapeList[attackShapeIndex].shapeCoordinates.Count; i++)
                            attackShapeList[attackShapeIndex].enemyShapeAttackPositionIndexList.Add(i);
                    }

                    // Reset In-Game Location GameObjects //
                    for(int i = BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.childCount - 1; i >= 0; i--) {
                        for(int ii = BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).childCount - 1; ii >= 0; ii--) {
                            GameObject.Destroy(BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).GetChild(ii).gameObject);
                        }
                        GameObject.Destroy(BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).gameObject);
                    }

                    // Initialize In-Game Locations (For Rotational Movement) //
                    if(attackShapeList != null) {
                        enemyInputAttackPositionIndexList.Clear();
                        for(int i = 0; i < attackInputLocations.transform.childCount; i++) {
                            enemyInputAttackPositionIndexList.Add(i);

                            GameObject attackGroup = new GameObject("Attack Group");
                            attackGroup.AddComponent<RectTransform>();
                            attackGroup.transform.SetParent(BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform, false);
                            attackGroup.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 0);
                            attackGroup.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
                            attackGroup.GetComponent<RectTransform>().anchoredPosition = attackInputLocations.transform.GetChild(i).gameObject.GetComponent<RectTransform>().anchoredPosition;

                            GameObject locationGroup = new GameObject("Location Group");
                            locationGroup.AddComponent<RectTransform>();
                            locationGroup.transform.SetParent(BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform, false);
                            locationGroup.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 0);
                            locationGroup.GetComponent<RectTransform>().anchoredPosition = attackInputLocations.transform.GetChild(i).gameObject.GetComponent<RectTransform>().anchoredPosition;

                            for(int ii = 0; ii < attackShapeList[i].shapeCoordinates.Count; ii++) {
                                GameObject location = new GameObject("Location");
                                location.AddComponent<RectTransform>();
                                location.transform.SetParent(locationGroup.transform, false);
                                location.GetComponent<RectTransform>().anchoredPosition = attackShapeList[i].shapeCoordinates[ii] * attackShapeList[i].shapeScale;
                            }
                        }
                    }

                    attackGeneratedCount = 0;

                    if(isFirstSet)
                        attackCooldown = 0.000001f;
                    else
                        attackCooldown = attackCooldownLength;
                    
                    enemyAttackSets.RemoveAt(0);

                    if(isFirstSet)
                        isFirstSet = false;
                }
            }
        }

        // Update Attack //
        else {

            // InputAttack //
            if(isInputAttack) {

                // Update/Remove Decayed InputAttacks //
                for(int i = enemyInputAttackList.Count - 1; i >= 0; i--) {

                    // Update Input Attack //
                    if(!enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().destroyCheck) {
                        int updateAttackIndex = enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().locationIndex;
                        
                        if(enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().moveTimer < 1.0
                        && attackShapeList[updateAttackIndex].rotateDirection != 0
                        && attackShapeList[updateAttackIndex].startedPopulating) {
                            int shapeIndex = enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().shapeIndex;
                            if(updateAttackIndex < BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.childCount
                            && shapeIndex < BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(updateAttackIndex).childCount) {
                                Vector2 targetPosition = BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(updateAttackIndex).GetChild(shapeIndex).gameObject.GetComponent<RectTransform>().position;
                                enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().UpdateTargetPosition(targetPosition, true);
                            }
                        }
                    }

                    // Remove Input Attack //
                    else {
                        GameObject.Destroy(enemyInputAttackList[i]);

                        if(currentInputAttacksWithInput.Contains(enemyInputAttackList[i]))
                            currentInputAttacksWithInput.Remove(enemyInputAttackList[i]);

                        if(!enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().isShape) {
                            enemyInputAttackPositionIndexList.Add(enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().locationIndex);
                            enemyInputAttackPositionIndexList.Sort();
                        }
                        else {
                            int targetShapeLocationIndex = enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().locationIndex;
                            if(attackShapeList != null && attackShapeList[targetShapeLocationIndex] != null) {
                                attackShapeList[targetShapeLocationIndex].enemyShapeAttackPositionIndexList.Add(enemyInputAttackList[i].GetComponent<EnemyAttackInputMenu>().shapeIndex);
                                attackShapeList[targetShapeLocationIndex].enemyShapeAttackPositionIndexList.Sort();

                                if(!enemyInputAttackPositionIndexList.Contains(targetShapeLocationIndex)
                                && attackShapeList[targetShapeLocationIndex].attackGeneratedCount < attackShapeList[targetShapeLocationIndex].attackCountMax) {
                                    enemyInputAttackPositionIndexList.Add(targetShapeLocationIndex);
                                    enemyInputAttackPositionIndexList.Sort();
                                }
                            }
                        }

                        enemyInputAttackList.RemoveAt(i);

                        GameLogic.player.currentHealth -= Random.Range(50, 200);
                        PlayerMenu.Instance.SetPlayerHealth(GameLogic.player.currentHealth);
                        PlayerMenu.Instance.InitiateShake(0.50f, 25.0f);
                    }
                }

                if(attackGeneratedCount >= attackCountMax && enemyInputAttackList.Count == 0)
                    attackSetFinished = true;

                if(!currentInput.Equals("") && currentInputAttacksWithInput.Count == 0)
                    currentInput = "";

                // Rotate Input Attacks //
                for(int i = 0; i < BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.childCount; i++) {
                    if(attackShapeList != null && attackShapeList[i].rotateDirection != 0 && attackShapeList[i].startedPopulating) {
                        Vector3 rotation = BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(i).localEulerAngles;
                        rotation.z += attackShapeList[i].rotateSpeed * attackShapeList[i].rotateDirection;
                        BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(i).localEulerAngles = rotation;

                        for(int ii = 0; ii < BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).childCount; ii++) {
                            int shapeIndex = BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).GetChild(ii).gameObject.GetComponent<EnemyAttackInputMenu>().shapeIndex;
                            BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).GetChild(ii).position = BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(i).GetChild(shapeIndex).position;

                            Vector3 rawPosition = BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).GetChild(ii).gameObject.GetComponent<RectTransform>().localPosition;
                            rawPosition.x -= BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).GetChild(ii).gameObject.GetComponent<EnemyAttackInputMenu>().currentSize.x / 2.0f;
                            rawPosition.y -= BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).GetChild(ii).gameObject.GetComponent<EnemyAttackInputMenu>().currentSize.y / 2.0f;
                            BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).GetChild(ii).gameObject.GetComponent<RectTransform>().localPosition = rawPosition;
                        }
                    }
                }

                // Update InputAttacks //
                int inputAttackCreateCount = 1;
                if(isSimultaneousAttack) {
                    if(attackShapeList != null && attackShapeIndex != -1 && attackShapeList[attackShapeIndex] != null) {
                        inputAttackCreateCount = attackShapeList[attackShapeIndex].enemyShapeAttackPositionIndexList.Count;
                        if(inputAttackCreateCount > attackShapeList[attackShapeIndex].attackCountMax - attackShapeList[attackShapeIndex].attackGeneratedCount)
                            inputAttackCreateCount = attackShapeList[attackShapeIndex].attackCountMax - attackShapeList[attackShapeIndex].attackGeneratedCount;
                    }
                    else
                        inputAttackCreateCount = enemyInputAttackPositionIndexList.Count;
                }

                for(int i = 0; i < inputAttackCreateCount; i++) {
                    if(attackGeneratedCount < attackCountMax) {
                        if((enemyInputAttackList.Count < attackInputLocations.transform.childCount && (attackShapeList == null || (attackShapeIndex != -1 && attackShapeList[attackShapeIndex] == null)))
                        || (attackShapeList != null && attackShapeIndex != -1 && attackShapeList[attackShapeIndex] != null && attackShapeList[attackShapeIndex].enemyShapeAttackPositionIndexList.Count > 0 && attackShapeList[attackShapeIndex].attackGeneratedCount < attackShapeList[attackShapeIndex].attackCountMax)) {
                            if(i == 0) attackCooldown -= Time.deltaTime;
                            if(attackCooldown <= 0.0) {

                                // Normal Position Indexing (No Shape) //
                                if(attackShapeList == null && enemyInputAttackPositionIndexList.Count > 0) {
                                    Vector2 targetPosition = attackInputLocations.transform.GetChild(enemyInputAttackPositionIndexList[0]).gameObject.GetComponent<RectTransform>().anchoredPosition;

                                    GameObject inputAttackGameObject = EnemyAttackInputMenu.CreateGameObject(battleAction.ownerMob.GetComponent<RectTransform>().anchoredPosition, targetPosition, enemyInputAttackPositionIndexList[0]);
                                    enemyInputAttackList.Add(inputAttackGameObject);
                                    inputAttackGameObject.SetActive(true);
                                    inputAttackGameObject.transform.Find("Input Text").gameObject.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);

                                    enemyInputAttackPositionIndexList.RemoveAt(0);

                                    if(i == inputAttackCreateCount - 1)
                                        attackCooldown = attackCooldownLength;
                                    
                                    attackGeneratedCount += 1;
                                }

                                // Shape-Based Position Indexing //
                                else if(attackShapeList != null && attackShapeIndex != -1 && attackShapeList[attackShapeIndex] != null
                                && attackShapeList[attackShapeIndex].enemyShapeAttackPositionIndexList.Count > 0 && enemyInputAttackPositionIndexList.Count > 0
                                && attackShapeList[attackShapeIndex].attackGeneratedCount < attackShapeList[attackShapeIndex].attackCountMax) {
                                    int currentShapeCoordinateIndex = attackShapeList[attackShapeIndex].enemyShapeAttackPositionIndexList[0];

                                    Vector2 targetPosition = BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(attackShapeIndex).GetChild(currentShapeCoordinateIndex).gameObject.GetComponent<RectTransform>().position;

                                    GameObject inputAttackGameObject = EnemyAttackInputMenu.CreateGameObject(battleAction.ownerMob.GetComponent<RectTransform>().anchoredPosition, targetPosition, enemyInputAttackPositionIndexList[0]);
                                    inputAttackGameObject.GetComponent<EnemyAttackInputMenu>().isShape = true;
                                    inputAttackGameObject.GetComponent<EnemyAttackInputMenu>().shapeIndex = currentShapeCoordinateIndex;
                                    enemyInputAttackList.Add(inputAttackGameObject);
                                    inputAttackGameObject.SetActive(true);
                                    inputAttackGameObject.transform.Find("Input Text").gameObject.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);

                                    attackGeneratedCount += 1;
                                    attackShapeList[attackShapeIndex].attackGeneratedCount += 1;

                                    attackShapeList[attackShapeIndex].enemyShapeAttackPositionIndexList.RemoveAt(0);

                                    // Start Next Shape/Position //
                                    if(attackShapeList[attackShapeIndex].attackGeneratedCount >= attackShapeList[attackShapeIndex].attackCountMax
                                    || attackShapeList[attackShapeIndex].enemyShapeAttackPositionIndexList.Count == 0) {
                                        enemyInputAttackPositionIndexList.RemoveAt(0);
                                        if(enemyInputAttackPositionIndexList.Count > 0)
                                            attackShapeIndex = enemyInputAttackPositionIndexList[0];
                                    }

                                    if(i == inputAttackCreateCount - 1)
                                        attackCooldown = attackCooldownLength;
                                }
                            }
                        }
                    }
                }
            }

            // Basic Attack //
            else if(attackGeneratedCount < attackCountMax) {
                attackCooldown -= Time.deltaTime;

                if(attackCooldown <= attackCooldownLength / 2
                && !battleAction.ownerMob.spriteAction.Equals("Attack"))
                    battleAction.ownerMob.UpdateSpriteAction("Attack");

                if(attackCooldown <= 0.0) {
                    attackCooldown = attackCooldownLength;
                    attackGeneratedCount += 1;

                    if(attackGeneratedCount >= attackCountMax)
                        attackSetFinished = true;

                    Vector3 targetWordPosition = battleAction.ownerMob.gameObject.transform.position;
                    targetWordPosition.x -= (battleAction.ownerMob.gameObject.transform.Find("Image").GetComponent<RectTransform>().rect.width * UI.Instance.transform.localScale.x) / 1.80f;
                    targetWordPosition.y += (battleAction.ownerMob.gameObject.transform.Find("Image").GetComponent<RectTransform>().rect.height * UI.Instance.transform.localScale.y) * 0.05f;

                    // Player Dodge Attack //
                    if(BattleLogic.playerActionTimer.ContainsKey("Dodge"))
                        CreateBattleWord("*Attack Dodged*", targetWordPosition);
                    
                    // Attack Miss Player //
                    else if(Random.Range(0, 2) == 0)
                        CreateBattleWord("*Attack Missed*", targetWordPosition);

                    // Attack Hit Player //
                    else {

                        // Screen Flash (Red) //
                        EnemyAttackEffectController enemyAttackEffectController = BattleUI.ENEMY_ATTACK_EFFECT_RECT.GetComponent<EnemyAttackEffectController>();
                        enemyAttackEffectController.StartColorFlash(0.925f, 1, 25.0f, 20.0f, 2.0f, new Color(1.0f, 0.0f, 0.0f, 0.0f));

                        GameLogic.player.currentHealth -= Random.Range(50, 200);
                        PlayerMenu.Instance.SetPlayerHealth(GameLogic.player.currentHealth);
                        PlayerMenu.Instance.InitiateShake(0.50f, 25.0f);
                    }

                    if(!battleAction.ownerMob.spriteAction.Equals("Idle"))
                        battleAction.ownerMob.UpdateSpriteAction("Idle");
                }
            }

            // Attack Is Finished //
            if(attackSetFinished) {
                if(enemyAttackSets.Count > 0)
                    attackCountdown = attackCountdownLength;
                else
                    battleAction.destroyCheck = true;

                attackSetFinished = false;

                for(int i = BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.childCount - 1; i >= 0; i--)
                    GameObject.Destroy(BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(i).gameObject);

                for(int i = BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.childCount - 1; i >= 0; i--) {
                    for(int ii = BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(i).childCount - 1; ii >= 0; ii--)
                        GameObject.Destroy(BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(i).GetChild(ii).gameObject);
                    GameObject.Destroy(BattleUI.IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS.transform.GetChild(i).gameObject);
                }
            }
        }
    }

    public void GetEnemyInputAttackInput()
    {
        int inputLength = currentInput.Length;
        List<GameObject> deleteInputAttackList = new List<GameObject>();

        // Backspace //
        if(Input.GetKeyDown(KeyCode.Backspace)) {
            if(currentInput.Length > 0)
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
        }

        // Menu Input //
        else if(Input.anyKeyDown
        && Input.inputString.Length > 0) {
            string targetChar = Input.inputString[0].ToString().ToLower();
            bool updatedInputString = false;

            // First Letter Input //
            if(currentInput.Length == 0) {
                if(enemyInputAttackList != null) {
                    for(int i = 0; i < enemyInputAttackList.Count; i++) {
                        string inputAttackText = enemyInputAttackList[i].transform.Find("Input Text").GetComponent<TMP_Text>().text;
                        if(inputAttackText.Length > 0 && targetChar.Equals(inputAttackText[0].ToString().ToLower())) {
                            if(currentInput.Length == 0) {
                                currentInput = targetChar;
                                updatedInputString = true;
                            }
                                
                            if(!currentInputAttacksWithInput.Contains(enemyInputAttackList[i]))
                                currentInputAttacksWithInput.Add(enemyInputAttackList[i]);

                            if(inputAttackText.ToLower().Equals(currentInput))
                                deleteInputAttackList.Add(enemyInputAttackList[i]);
                        }
                    }
                }
            }

            // Not-First Letter Input //
            else {
                List<GameObject> deleteCurrentInputList = new List<GameObject>();

                for(int i = 0; i < currentInputAttacksWithInput.Count; i++) {
                    string inputAttackText = currentInputAttacksWithInput[i].transform.Find("Input Text").GetComponent<TMP_Text>().text;

                    if(targetChar.Equals(inputAttackText[currentInput.Length].ToString().ToLower())) {
                        if(!updatedInputString)
                            updatedInputString = true;

                        if(inputAttackText.ToLower().Equals(currentInput + targetChar))
                            deleteInputAttackList.Add(currentInputAttacksWithInput[i]);
                    }

                    else
                        deleteCurrentInputList.Add(currentInputAttacksWithInput[i]);
                }
                if(updatedInputString)
                    currentInput += targetChar;

                if(updatedInputString) {
                    for(int i = 0; i < deleteCurrentInputList.Count; i++) {
                        TMP_AnimatedGradientController gradientController = deleteCurrentInputList[i].transform.Find("Input Text").gameObject.GetComponent<TMP_AnimatedGradientController>();
                        gradientController.ApplyToSubstring(0, 0);

                        currentInputAttacksWithInput.Remove(deleteCurrentInputList[i]);
                    }
                }
            }

            // Remove Finished Input Attack Menus //
            for(int i = 0; i < deleteInputAttackList.Count; i++) {
                GameObject.Destroy(deleteInputAttackList[i]);

                if(currentInputAttacksWithInput.Contains(deleteInputAttackList[i]))
                    currentInputAttacksWithInput.Remove(deleteInputAttackList[i]);

                if(enemyInputAttackList.Contains(deleteInputAttackList[i]))
                    enemyInputAttackList.Remove(deleteInputAttackList[i]);

                if(!deleteInputAttackList[i].GetComponent<EnemyAttackInputMenu>().isShape) {
                    enemyInputAttackPositionIndexList.Add(deleteInputAttackList[i].GetComponent<EnemyAttackInputMenu>().locationIndex);
                    enemyInputAttackPositionIndexList.Sort();
                }
                else {
                    int targetShapeLocationIndex = deleteInputAttackList[i].GetComponent<EnemyAttackInputMenu>().locationIndex;
                    if(attackShapeList != null && attackShapeList[targetShapeLocationIndex] != null) {
                        attackShapeList[targetShapeLocationIndex].enemyShapeAttackPositionIndexList.Add(deleteInputAttackList[i].GetComponent<EnemyAttackInputMenu>().shapeIndex);
                        attackShapeList[targetShapeLocationIndex].enemyShapeAttackPositionIndexList.Sort();

                        if(!enemyInputAttackPositionIndexList.Contains(targetShapeLocationIndex)
                        && attackShapeList[targetShapeLocationIndex].attackGeneratedCount < attackShapeList[targetShapeLocationIndex].attackCountMax) {
                            enemyInputAttackPositionIndexList.Add(targetShapeLocationIndex);
                            enemyInputAttackPositionIndexList.Sort();
                        }
                    }
                }
            }

            if(attackGeneratedCount >= attackCountMax && enemyInputAttackList.Count == 0)
                attackSetFinished = true;

            if(!currentInput.Equals("") && currentInputAttacksWithInput.Count == 0)
                currentInput = "";
        }

        // Update Text Gradient //
        if(currentInput.Length != inputLength
        && currentInputAttacksWithInput != null) {
            for(int i = 0; i < currentInputAttacksWithInput.Count; i++) {
                TMP_AnimatedGradientController gradientController = currentInputAttacksWithInput[i].transform.Find("Input Text").gameObject.GetComponent<TMP_AnimatedGradientController>();
                gradientController.ApplyToSubstring(0, currentInput.Length);
            }

            if(currentInput.Length == 0)
                currentInputAttacksWithInput.Clear();
        }
    }

    public void InitiateInputAttackRotation(int attackShapeIndex)
    {
        if(attackShapeIndex >= 0 && attackShapeList != null && attackShapeIndex < attackShapeList.Count
        && !attackShapeList[attackShapeIndex].startedPopulating)
            attackShapeList[attackShapeIndex].startedPopulating = true;
    }

    public void CreateDamageNumber(int damageAmount)
    {
        GameObject damageNumberGameObject = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/BattleScreen/Damage Number"));
        damageNumberGameObject.name = "Damage Number";
        damageNumberGameObject.transform.SetParent(BattleUI.ENEMY_DAMAGE_NUMBERS_AND_WORDS.transform, false);
        damageNumberGameObject.gameObject.GetComponent<RectTransform>().anchoredPosition = battleAction.targetMob.gameObject.GetComponent<RectTransform>().anchoredPosition;
        damageNumberGameObject.transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);

        damageNumberGameObject.GetComponent<TMP_Text>().text = damageAmount.ToString("N0");

        damageNumberGameObject.GetComponent<FX_Bounce>().bounceXDirection = 0.175f;
        if(Random.Range(0, 2) == 0) damageNumberGameObject.GetComponent<FX_Bounce>().bounceXDirection *= -1;
    }

    public static void CreateBattleWord(string text, Vector3 wordPosition)
    {
        GameObject battleWordGameObject = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/BattleScreen/Battle Word"));
        battleWordGameObject.name = "Battle Word";

        battleWordGameObject.transform.SetParent(BattleUI.ENEMY_DAMAGE_NUMBERS_AND_WORDS.transform, false);
        battleWordGameObject.transform.position = wordPosition;

        battleWordGameObject.GetComponent<TMP_Text>().text = text;

        battleWordGameObject.GetComponent<FX_Bounce>().countdownTimer = 0.999999999999f;
        battleWordGameObject.GetComponent<FX_Bounce>().bounceAmplitude = 0.50f;
        battleWordGameObject.GetComponent<FX_Bounce>().bounceSpeed = 2.50f;
        battleWordGameObject.GetComponent<FX_Bounce>().maxBounces = 1;
        battleWordGameObject.GetComponent<FX_Bounce>().bounceXDirection = -0.075f;
    }
}
