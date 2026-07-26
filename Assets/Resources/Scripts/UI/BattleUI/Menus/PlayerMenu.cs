using TMPro;
using UnityEngine;

public class PlayerMenu : Menu
{
    public static PlayerMenu Instance;

    public static GameObject healthText;
    static GameObject healthBar;
    public static GameObject magicText;
    static GameObject magicBar;
    static Vector2 barSize;

    float numberChangeSpeedStart = 0.75f;
    float healthNumberChangeSpeed;
    float magicNumberChangeSpeed;

    int startHealth;
    int targetHealth;
    public int maxHealth;
    public int currentDisplayHealth;
    float healthChangeTimer = 1.0f;

    int startMagic;
    int targetMagic;
    public int maxMagic;
    public int currentDisplayMagic;
    float magicChangeTimer = 1.0f;

    float changeModifier = 0.998463f;

    void Awake()
    {
        base.Awake();

        Instance = this;

        healthText = transform.Find("Player Menu Items").Find("Health Container").Find("Health Text").gameObject;
        healthBar = transform.Find("Player Menu Items").Find("Health Container").Find("Bar").gameObject;
        magicText = transform.Find("Player Menu Items").Find("Magic Container").Find("Magic Text").gameObject;
        magicBar = transform.Find("Player Menu Items").Find("Magic Container").Find("Bar").gameObject;

        barSize = healthBar.GetComponent<RectTransform>().sizeDelta;
    }

    void Start()
    {
        MoveMenu(BattleMenu.PLAYER_MENU_LOCATION, true);

        healthText.GetComponent<TMP_Text>().SetText(GameLogic.player.currentHealth.ToString("N0"));
        magicText.GetComponent<TMP_Text>().SetText(GameLogic.player.currentMagic.ToString("N0"));

        currentDisplayHealth = GameLogic.player.currentHealth;
        currentDisplayMagic = GameLogic.player.currentMagic;

        maxHealth = GameLogic.player.maxHealth;
        maxMagic = GameLogic.player.maxMagic;
    }

    public void SetPlayerHealth(int newTargetHealth)
    {
        if(newTargetHealth < 0) newTargetHealth = 0;
        startHealth = currentDisplayHealth;
        targetHealth = newTargetHealth;
        healthChangeTimer = 0.0f;
        healthNumberChangeSpeed = numberChangeSpeedStart;
    }

    public void SetPlayerMana(int newTargetMagic)
    {
        if(newTargetMagic < 0) newTargetMagic = 0;
        startMagic = currentDisplayMagic;
        targetMagic = newTargetMagic;
        magicChangeTimer = 0.0f;
        magicNumberChangeSpeed = numberChangeSpeedStart;
    }

    void Update()
    {
        base.Update();

        if(healthChangeTimer < 1.0)
            UpdateHealthText();
        if(magicChangeTimer < 1.0)
            UpdateManaText();
    }

    void UpdateHealthText()
    {
        healthChangeTimer += Time.deltaTime * healthNumberChangeSpeed;
        if(healthChangeTimer > 1.0)
            healthChangeTimer = 1.0f;

        if(healthChangeTimer > .50)
            healthNumberChangeSpeed *= changeModifier;

        int healthDiff = (int) ((targetHealth - startHealth) * healthChangeTimer);
        int currentHealth = startHealth + healthDiff;
        healthText.GetComponent<TMP_Text>().SetText(currentHealth.ToString("N0"));

        currentDisplayHealth = currentHealth;

        Vector2 newBarSize = barSize;
        newBarSize.x = ((currentHealth + 0.0f) / maxHealth) * barSize.x;
        healthBar.GetComponent<RectTransform>().sizeDelta = newBarSize;
    }

    void UpdateManaText()
    {
        magicChangeTimer += Time.deltaTime * magicNumberChangeSpeed;
        if(magicChangeTimer > 1.0)
            magicChangeTimer = 1.0f;

        if(magicChangeTimer > .50)
            magicNumberChangeSpeed *= changeModifier;

        int magicDiff = (int) ((targetMagic - startMagic) * magicChangeTimer);
        int currentMagic = startMagic + magicDiff;
        magicText.GetComponent<TMP_Text>().SetText(currentMagic.ToString("N0"));

        currentDisplayMagic = currentMagic;

        Vector2 newBarSize = barSize;
        newBarSize.x = (currentMagic / maxMagic) * barSize.x;
        magicBar.GetComponent<RectTransform>().sizeDelta = newBarSize;
    }
}
