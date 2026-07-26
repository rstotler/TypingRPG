using UnityEngine;

public class ItemAction
{
    public BattleAction battleAction = null;

    public Item item = null;

    public float useItemTimer = 0.0f;
    public float useItemSpeed = 1.60f;

    public float actionCountdownLength = 0.90f;
    public float actionCountdown = 0.0f;
    
    public float decayTimer = 0.0f;

    public ItemAction(Item item)
    {
        this.item = item;
    }

    public void UpdateCurrentItemAction()
    {
        if(actionCountdown > 0.0) {
            actionCountdown -= Time.deltaTime;
            if(actionCountdown <= 0.0) {
                decayTimer = 1.50f;

                // Screen Flash (Green) //
                EnemyAttackEffectController enemyAttackEffectController = BattleUI.ENEMY_ATTACK_EFFECT_RECT.GetComponent<EnemyAttackEffectController>();
                enemyAttackEffectController.StartColorFlash(0.4f, 1, 4.50f, 5.50f, 0.05f, new Color(0.0f, 1.0f, 0.0f, 0.0f));
            }
        }

        if(decayTimer > 0.0) {
            decayTimer -= Time.deltaTime;
            if(decayTimer <= 0.0)
                battleAction.destroyCheck = true;
        }
    }
}
