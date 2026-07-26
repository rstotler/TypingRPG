using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    public static UI Instance;

    public static GameObject OVERWORLD_UI;
    public static GameObject BATTLE_UI;

    public static GameObject MESSAGE_MENU;
    public static GameObject SCREEN_EFFECT_RECT;

    public static Color menuSelectedColor = new Color(0.90f, 0.90f, 0.90f);
    public static Color menuDeselectedColor = new Color(0.40f, 0.40f, 0.40f);

    void Awake()
    {
        Instance = this;

        OVERWORLD_UI = transform.Find("OverworldUI").gameObject;
        BATTLE_UI = transform.Find("BattleUI").gameObject;

        MESSAGE_MENU = transform.Find("Message Menu").gameObject;
        SCREEN_EFFECT_RECT = transform.Find("ScreenEffectRect").gameObject;
    }

    public void RandomizeScreenTransition()
    {
        if(Random.Range(0, 2) == 0)
            SCREEN_EFFECT_RECT.GetComponent<Image>().material.shader = Shader.Find("FX/ScreenWipeSplit");
        else
            SCREEN_EFFECT_RECT.GetComponent<Image>().material.shader = Shader.Find("FX/ScreenWipeSquare");
    }
}
