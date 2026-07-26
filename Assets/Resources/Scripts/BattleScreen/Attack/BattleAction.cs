public class BattleAction
{
    public Player ownerPlayer = null;
    public Mob ownerMob = null;
    public Mob targetMob = null;

    public Attack attack = null;
    public ItemAction itemAction = null;
    public AttackMessage attackMessage = null;

    public bool destroyCheck = false;

    public BattleAction(Player ownerPlayer, Mob targetMob, Attack attack)
    {
        this.ownerPlayer = ownerPlayer;
        this.targetMob = targetMob;

        this.attack = attack;
        this.attack.battleAction = this;
    }

    public BattleAction(Player ownerPlayer, Mob targetMob, Item item)
    {
        this.ownerPlayer = ownerPlayer;
        this.targetMob = targetMob;

        itemAction = new ItemAction(item);
        itemAction.battleAction = this;
    }

    public BattleAction(Mob ownerMob, Mob targetMob, Attack attack)
    {
        this.ownerMob = ownerMob;
        this.targetMob = targetMob;

        this.attack = attack;
        this.attack.battleAction = this;
    }

    public BattleAction(AttackMessage attackMessage)
    {
        this.attackMessage = attackMessage;
    }

    public void InitiateItemAction()
    {
        MessageMenu.Instance.InitiateAttackName(itemAction.item.name);

        itemAction.actionCountdown = itemAction.actionCountdownLength;

        if(ownerPlayer != null) {
            ownerPlayer.RemoveItemFromInventory(itemAction.item);
            BattleMenu.actionText.SetActive(false);
        }
    }

    public void Update()
    {
        if(attack != null) {
            if(ownerPlayer != null) attack.UpdateCurrentPlayerAttack();
            else if(ownerMob != null) attack.UpdateCurrentMobAttack();
        }
        else if(itemAction != null)
            itemAction.UpdateCurrentItemAction();
        else if(attackMessage != null && MessageMenu.Instance.resizeTimer == 1.0)
            attackMessage.Update();
    }
}
