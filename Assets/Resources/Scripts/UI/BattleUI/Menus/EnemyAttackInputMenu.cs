using TMPro;
using UnityEngine;

public class EnemyAttackInputMenu : Menu
{
    TMP_Text textObject;
    TMP_AnimatedGradientController textGradientController;
    Color defaultFaceColor;

    public Vector2 startPosition;
    public Vector2 targetPosition;
    public Vector2 areaSize;

    public int locationIndex = -1;
    public int shapeIndex = -1;
    public bool isShape = false;

    public float moveTimer = 0.0f;
    float moveSpeed = 3.0f; // 5.0f
    float decayTimer = 14.0f; // 7.0f
    public bool destroyCheck = false;
    float colorChangeLength = 5.0f;

    static int debugStringIndex = 0;

    void Awake()
    {
        base.Awake();

        textObject = transform.Find("Input Text").gameObject.GetComponent<TMP_Text>();
        textGradientController = textObject.gameObject.GetComponent<TMP_AnimatedGradientController>();
    }

    void Start()
    {
        defaultFaceColor = textGradientController.runtimeMaterial.GetColor("_FaceColor");
    }

    void Update()
    {
        if(moveTimer < 1.0) {
            moveTimer += Time.deltaTime * moveSpeed;
            if(moveTimer > 1.0) {
                moveTimer = 1.0f;
                if(BattleLogic.currentActiveBattleAction != null && BattleLogic.currentActiveBattleAction.attack != null)
                    BattleLogic.currentActiveBattleAction.attack.InitiateInputAttackRotation(locationIndex);
            }

            gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(startPosition, targetPosition, moveTimer);
        }

        else if(decayTimer > 0.0) {
            decayTimer -= Time.deltaTime;
            if(decayTimer <= 0.0) {

                // Screen Flash (Red) //
                EnemyAttackEffectController enemyAttackEffectController = BattleUI.ENEMY_ATTACK_EFFECT_RECT.GetComponent<EnemyAttackEffectController>();
                enemyAttackEffectController.StartColorFlash(0.925f, 1, 25.0f, 20.0f, 2.0f, new Color(1.0f, 0.0f, 0.0f, 0.0f));

                PlayerMenu.Instance.InitiateShake(0.50f, 25.0f);

                destroyCheck = true;
            }

            float colorPercent = (colorChangeLength - decayTimer) / colorChangeLength;
            if(colorPercent >= 0.0) {
                Color targetColor = defaultFaceColor;
                targetColor.r += (0.45f - defaultFaceColor.r) * colorPercent;
                targetColor.g -= defaultFaceColor.g * colorPercent;
                targetColor.b -= defaultFaceColor.b * colorPercent;

                textGradientController.runtimeMaterial.SetColor("_FaceColor", targetColor);
            }
        }
    }

    public static GameObject CreateGameObject(Vector2 startPosition, Vector2 targetPosition, int locationIndex)
    {
        GameObject enemyAttackInputGameObject = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/BattleScreen/Enemy Attack Input Menu"));
        enemyAttackInputGameObject.transform.SetParent(BattleUI.ENEMY_ATTACK_INPUT_MENUS.transform.GetChild(locationIndex));
        enemyAttackInputGameObject.transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        enemyAttackInputGameObject.name = "Enemy Attack Input Menu";

        EnemyAttackInputMenu attackInputMenu = enemyAttackInputGameObject.GetComponent<EnemyAttackInputMenu>();

        //attackInputMenu.textObject.text = "" + "abcdefghijklmnopqrstuvwxyz"[Random.Range(0, 26)].ToString();
        //if(Random.Range(0, 2) == 3)//
        //    attackInputMenu.textObject.text += "abcdefghijklmnopqrstuvwxyz"[Random.Range(0, 26)].ToString();

        string debugString = "abcaaccccaa";
        if(debugStringIndex < debugString.Length)
            attackInputMenu.textObject.text = debugString[debugStringIndex++].ToString();
        else
            attackInputMenu.textObject.text += "abcdefghijklmnopqrstuvwxyz"[Random.Range(0, 26)].ToString();

        //textObject.text = "Text " + Random.Range(1, 30);
        Vector2 textAreaSize = attackInputMenu.textObject.GetPreferredValues(attackInputMenu.textObject.text);
        attackInputMenu.areaSize = attackInputMenu.textObject.GetPreferredValues(attackInputMenu.textObject.text);

        float paddingSize = 30.0f;
        attackInputMenu.areaSize.x += enemyAttackInputGameObject.GetComponent<EnemyAttackInputMenu>().CORNER_SIZE + (paddingSize * 2.0f);
        attackInputMenu.areaSize.y += enemyAttackInputGameObject.GetComponent<EnemyAttackInputMenu>().CORNER_SIZE + (paddingSize * 2.0f);
        textAreaSize.x += paddingSize * 2.0f;
        textAreaSize.y += paddingSize * 2.0f;

        enemyAttackInputGameObject.transform.localPosition = new Vector3(0, 0, 0);
        Vector3 rawPosition = enemyAttackInputGameObject.transform.localPosition;
        rawPosition.x -= attackInputMenu.areaSize.x / 2.0f;
        rawPosition.y -= attackInputMenu.areaSize.y / 2.0f;
        rawPosition.z = 0.0f;
        enemyAttackInputGameObject.transform.localPosition = rawPosition;
        enemyAttackInputGameObject.GetComponent<EnemyAttackInputMenu>().startPosition = enemyAttackInputGameObject.GetComponent<RectTransform>().anchoredPosition;

        attackInputMenu.UpdateTargetPosition(targetPosition, false);

        enemyAttackInputGameObject.GetComponent<RectTransform>().anchoredPosition = startPosition;

        enemyAttackInputGameObject.GetComponent<EnemyAttackInputMenu>().locationIndex = locationIndex;

        attackInputMenu.textObject.gameObject.GetComponent<RectTransform>().sizeDelta = textAreaSize;

        enemyAttackInputGameObject.GetComponent<EnemyAttackInputMenu>().SetBorderSize(attackInputMenu.areaSize);
        enemyAttackInputGameObject.SetActive(false);

        return enemyAttackInputGameObject;
    }

    public void UpdateTargetPosition(Vector2 newTargetPosition, bool resetPosition)
    {
        Vector3 previousPosition = gameObject.GetComponent<RectTransform>().position;

        gameObject.GetComponent<RectTransform>().position = newTargetPosition;
        Vector3 rawPosition = gameObject.transform.localPosition;
        rawPosition.x -= areaSize.x / 2.0f;
        rawPosition.y -= areaSize.y / 2.0f;
        rawPosition.z = 0.0f;
        gameObject.transform.localPosition = rawPosition;
        targetPosition = gameObject.GetComponent<RectTransform>().anchoredPosition;

        if(resetPosition)
            gameObject.GetComponent<RectTransform>().position = previousPosition;
    }
}
