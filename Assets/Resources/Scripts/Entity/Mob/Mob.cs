using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Mob : MonoBehaviour
{
    public int num = -1;
    public string spriteName = "";
    public string spriteAction = "Idle";

    public int maxHealth = 400;
    public int currentHealth;
    public int maxMagic = 40;
    public int currentMagic;

    float waitTimer = 0.0f;
    float waitSpeed = 0.35f;
    
    public BattleAction currentBattleAction = null; // Cast Phase Is Used For Block/Parry/Dodge/Flee

    public string destructionInitiated = "";

    void Awake()
    {
        transform.Find("Image").gameObject.GetComponent<Image>().material = new Material(Resources.Load<Shader>("Shaders/FX_MultiEffect"));

        // Debug //
        //num = Random.Range(1, 5);
        num = 4;
        //waitSpeed = Random.Range(0.05f, 0.5f);
    }

    void Start()
    {
        currentHealth = maxHealth;
        currentMagic = maxMagic;

        if(num == 1) {
            spriteName = "Rat";
        }
        else if(num == 2) {
            spriteName = "Wolf";
        }
        else if(num == 3) {
            spriteName = "Knight";
        }
        else if(num == 4) {
            spriteName = "Reptilian";
        }

        transform.Find("Image").gameObject.GetComponent<Image>().sprite = Resources.Load<Sprite>("Images/Enemies/" + spriteName + "-" + spriteAction);

        transform.Find("Image").gameObject.GetComponent<Image>().preserveAspect = true;
    }

    void Update()
    {
        // Add Mob To Be Destroyed List //
        if(!destructionInitiated.Equals("") && transform.Find("Image").GetComponent<Image>().material.GetFloat("_AlphaFadeAlpha") <= 0.0) {
            BattleLogic.destroyedMobList.Add(this);

            if(destructionInitiated.Equals("Fleeing")
            && BattleLogic.selectedMob != null && BattleLogic.selectedMob == this)
                BattleLogic.ChangeSelectedMob("Right");
        }

        // Initiate Destruction //
        if(currentHealth <= 0.0
        && (destructionInitiated.Equals("") || destructionInitiated.Equals("Fleeing"))) {
            if(destructionInitiated.Equals(""))
                transform.Find("Image").GetComponent<FX_MultiEffectController>().StartAlphaFade();
            destructionInitiated = "Destroyed";
        }
    }

    public void UpdateCombatTimers()
    {
        if(currentBattleAction == null && waitTimer < 1.0)
            UpdateWaitTimers();
        else if(currentBattleAction != null) {
            if(currentBattleAction.attack != null
            && currentBattleAction.attack.castTimer < 1.0
            && BattleLogic.currentActiveBattleAction == null)
                UpdateAttackTimers();

            else if(currentBattleAction.attackMessage != null) {
                BattleLogic.actionList.Add(currentBattleAction);
                currentBattleAction = null;
            }
        }
    }

    void UpdateWaitTimers()
    {
        waitTimer += waitSpeed * Time.deltaTime;
        if(waitTimer >= 1.0) {
            waitTimer = 0.0f;

            List<string> actionList = new List<string>() { "Attack", "Block", "Parry", "Dodge" };
            //CreateNewAttackAction(actionList[Random.Range(1, 3)]);
            CreateNewAttackAction("Flee");
        }
    }

    void CreateNewAttackAction(string attackKeyName)
    {
        if(attackKeyName.Equals("Attack")) {
            List<EnemyAttackSet> attackSets = new List<EnemyAttackSet>();

            attackSets.Add(new EnemyAttackSet(2));
            //attackSets.Add(new EnemyAttackSet(7, true, "List 1", null));

            List<EnemyAttackShape> attackShapeList = new List<EnemyAttackShape>();
            attackShapeList.Add(new EnemyAttackShape("Triangle-3", 4, -1));
            attackShapeList.Add(new EnemyAttackShape("Circle-6", 6, 0));
            attackShapeList.Add(new EnemyAttackShape("Square-4", 6, 1));
            //attackSets.Add(new EnemyAttackSet(16, true, "List 2", attackShapeList));

            Attack newAttack = new Attack("Default Enemy Attack", attackSets);
            newAttack.multiEffectController = transform.Find("Image").gameObject.GetComponent<FX_MultiEffectController>();

            BattleAction battleAction = new BattleAction(this, null, newAttack);
            currentBattleAction = battleAction;
        }

        else if(attackKeyName.Equals("Block") || attackKeyName.Equals("Parry") || attackKeyName.Equals("Dodge") || attackKeyName.Equals("Flee")) {
            Attack newAttack = new Attack(attackKeyName, null);
            BattleAction battleAction = new BattleAction(this, null, newAttack);
            currentBattleAction = battleAction;

            string spriteAttackKey = attackKeyName;
            if(attackKeyName.Equals("Parry")) spriteAttackKey = "Block";
            if(!spriteAction.Equals(spriteAttackKey))
                UpdateSpriteAction(spriteAttackKey);

            // White Color Flash //
            if(attackKeyName.Equals("Block") || attackKeyName.Equals("Parry") || attackKeyName.Equals("Dodge"))
                transform.Find("Image").GetComponent<FX_MultiEffectController>().StartColorFlash(new Color(0.90f, 0.90f, 0.90f), 1, 2.50f, 2.50f, 0.0f);
        }
    }

    void CreateNewMessageAction()
    {
        AttackMessage attackMessage = new AttackMessage(new List<string>() { "Message 1", "Message 2", "Message 3" });
        BattleAction battleAction = new BattleAction(attackMessage);
        currentBattleAction = battleAction;
    }

    void UpdateAttackTimers()
    {
        currentBattleAction.attack.castTimer += currentBattleAction.attack.castSpeed * Time.deltaTime;

        if(currentBattleAction.attack.castTimer >= 1.0) {
            string keyName = currentBattleAction.attack.keyName;
            if(!keyName.Equals("Block") && !keyName.Equals("Dodge") && !keyName.Equals("Parry") && !keyName.Equals("Flee"))
                BattleLogic.actionList.Add(currentBattleAction);

            currentBattleAction = null;

            if(!spriteAction.Equals("Idle"))
                UpdateSpriteAction("Idle");

            // Flee Check //
            if(keyName.Equals("Flee")) {

                // Chance To Escape //
                if(Random.Range(0, 1) == 0) {
                    Vector3 targetWordPosition = gameObject.transform.position;
                    targetWordPosition.x -= (gameObject.transform.Find("Image").GetComponent<RectTransform>().rect.width * UI.Instance.transform.localScale.x) / 1.80f;
                    targetWordPosition.y += (gameObject.transform.Find("Image").GetComponent<RectTransform>().rect.height * UI.Instance.transform.localScale.y) * 0.05f;

                    Attack.CreateBattleWord("*Escaping*", targetWordPosition);

                    transform.Find("Image").GetComponent<FX_MultiEffectController>().StartAlphaFade();

                    destructionInitiated = "Fleeing";
                }
            }
        }
    }

    public void UpdateSpriteAction(string newAction)
    {
        spriteAction = newAction;
        
        Sprite attackSprite = Resources.Load<Sprite>("Images/Enemies/" + spriteName + "-" + spriteAction);
        Sprite idleSprite = Resources.Load<Sprite>("Images/Enemies/" + spriteName + "-Idle");

        if(attackSprite != null)
            gameObject.transform.Find("Image").GetComponent<Image>().sprite = attackSprite;
        else if(idleSprite != null && gameObject.transform.Find("Image").GetComponent<Image>().sprite != idleSprite)
            gameObject.transform.Find("Image").GetComponent<Image>().sprite = idleSprite;
    }
}
