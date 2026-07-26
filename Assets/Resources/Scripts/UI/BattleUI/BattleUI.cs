using UnityEngine;

public class BattleUI : MonoBehaviour
{
    public static GameObject BATTLE_MENU;

    public static GameObject ENEMY_LOCATIONS;
    public static GameObject ENEMY_LIST;
    public static GameObject ENEMY_ATTACK_INPUT_LOCATIONS;
    public static GameObject IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS;
    public static GameObject ENEMY_ATTACK_INPUT_MENUS;
    public static GameObject ENEMY_SELECT_RETICLE;
    public static GameObject ENEMY_DAMAGE_NUMBERS_AND_WORDS;
    public static GameObject ENEMY_ATTACK_EFFECT_RECT;

    void Awake()
    {
        BATTLE_MENU = transform.Find("Battle Menu").gameObject;

        ENEMY_LOCATIONS = transform.Find("Enemy Data").Find("Enemy Locations").gameObject;
        ENEMY_LIST = transform.Find("Enemy Data").Find("Enemy List").gameObject;
        ENEMY_ATTACK_INPUT_LOCATIONS = transform.Find("Enemy Data").Find("Enemy Attack Input Locations").gameObject;
        IN_GAME_ENEMY_ATTACK_INPUT_LOCATIONS = transform.Find("Enemy Data").Find("Enemy Attack Input Locations").Find("In-Game Locations").gameObject;
        ENEMY_ATTACK_INPUT_MENUS = transform.Find("Enemy Data").Find("Enemy Attack Input Menus").gameObject;
        ENEMY_SELECT_RETICLE = transform.Find("Enemy Data").Find("Select Reticle").gameObject;
        ENEMY_DAMAGE_NUMBERS_AND_WORDS = transform.Find("Enemy Data").Find("Damage Numbers And Words").gameObject;
        ENEMY_ATTACK_EFFECT_RECT = transform.Find("EnemyAttackEffectRect").gameObject;
    }
}
