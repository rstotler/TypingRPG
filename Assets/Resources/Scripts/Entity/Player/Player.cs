using System.Collections.Generic;
using UnityEngine;

public class Player
{
    public string mapLevel = "";
    public Vector2Int currentCoordinates = new Vector2Int(0, 0);
    public Vector2Int targetMoveDirection = new Vector2Int(0, 0);
    public Vector2Int previousOverworldCoordinates = new Vector2Int(0, 0);
    public Vector2Int previousTownCoordinates = new Vector2Int(0, 0);

    public List<Item> itemList = new List<Item>();
    public List<Rune> runeList = new List<Rune>();
    public Dictionary<string, List<Skill>> skills = new Dictionary<string, List<Skill>>();
    public Dictionary<string, List<Spell>> spells = new Dictionary<string, List<Spell>>();
    public List<Rune> equippedRunes = new List<Rune>() { null, null, null, null, null, null, null };

    public List<string> attackInputStrings = new List<string>();

    public int maxHealth = 8000;
    public int currentHealth;
    public int maxMagic = 4000;
    public int currentMagic;
    
    public int currency = 3000; // Currency: Dramil, Drekka (?) //

    public float dodgeTime = 2.0f;
    public float parryTime = 2.0f;
    public float fleeTime = 2.0f;

    public Dictionary<string, Item> gear = new Dictionary<string, Item>() { {"Weapon", new Weapon(2)}, {"Armor", null}, {"Accessory 1", null}, {"Accessory 2", null} };

    public BattleAction currentBattleAction = null;

    public float waitTimer = 0.0f;
    public float waitSpeed = 0.85f;

    public float moveTimer = 1.0f;
    public float moveSpeed = 4.50f;
    public string facingDirection = "Right";

    public Player()
    {
        currentHealth = maxHealth;
        currentMagic = maxMagic;

        // Load Spells //
        if(true) {
            spells.Add("Attack", new List<Spell>());
            for(int i = 0; i < 20; i++)
                spells["Attack"].Add(new AttackSpell(i + 1));
            spells.Add("Healing", new List<Spell>());
            for(int i = 0; i < 7; i++)
                spells["Healing"].Add(new HealingSpell(i + 1));
            spells.Add("Status", new List<Spell>());
            for(int i = 0; i < 5; i++)
                spells["Status"].Add(new StatusSpell(i + 1));
        }

        // Load Skills //
        if(true) {
            skills.Add("Weapons", new List<Skill>());
            skills["Weapons"].Add(new Skill("Swords", true));
            skills["Weapons"].Add(new Skill("Daggers", true));
            skills["Weapons"].Add(new Skill("Polearms", true));
            skills["Weapons"].Add(new Skill("Blunt", true));
            skills["Weapons"].Add(new Skill("Guns", true));
            skills["Weapons"].Add(new Skill("Unarmed", true));

            skills.Add("Basic Skills", new List<Skill>());
            skills["Basic Skills"].Add(new Skill("Accumulate"));
            skills["Basic Skills"].Add(new Skill("Rock\u00A0Throw"));
            skills["Basic Skills"].Add(new Skill("Meditate"));
            skills["Basic Skills"].Add(new Skill("Bash"));
            skills["Basic Skills"].Add(new Skill("Focus"));
            skills["Basic Skills"].Add(new Skill("Arm\u00A0Shot"));
            skills["Basic Skills"].Add(new Skill("Holy\u00A0Strike"));
            skills["Basic Skills"].Add(new Skill("Shield\u00A0Break"));
            skills["Basic Skills"].Add(new Skill("Roulette\u00A0Spin"));
            skills["Basic Skills"].Add(new Skill("Sense"));
            skills["Basic Skills"].Add(new Skill("Steal"));
            skills["Basic Skills"].Add(new Skill("Royal\u00A0Shock"));
            skills["Basic Skills"].Add(new Skill("Mogger"));
            //skills.Add("Debug Catagory 2", new List<Skill>());
            //skills["Debug Catagory 2"].Add(new Skill("D\u00A02"));
            //skills["Debug Catagory 2"].Add(new Skill("D\u00A022"));
            //skills["Debug Catagory 2"].Add(new Skill("D\u00A0222"));
            //skills.Add("Debug Catagory 3", new List<Skill>());
            //skills["Debug Catagory 3"].Add(new Skill("D\u00A04"));
            //skills["Debug Catagory 3"].Add(new Skill("D\u00A044"));
            //skills["Debug Catagory 3"].Add(new Skill("D\u00A0444"));
            //skills.Add("Debug Catagory 4", new List<Skill>());
            //skills["Debug Catagory 4"].Add(new Skill("D\u00A05"));
            //skills.Add("Debug Catagory 5", new List<Skill>());
            //skills["Debug Catagory 5"].Add(new Skill("D\u00A06"));
            //skills.Add("Debug Catagory 6", new List<Skill>());
            //skills["Debug Catagory 6"].Add(new Skill("D\u00A07"));
            //skills["Debug Catagory 6"].Add(new Skill("D\u00A07"));
            //skills.Add("Debug Catagory 7", new List<Skill>());
            //skills["Debug Catagory 7"].Add(new Skill("D\u00A08"));
            //skills.Add("Debug Catagory 8", new List<Skill>());
            //skills["Debug Catagory 8"].Add(new Skill("D\u00A09"));
            //skills["Debug Catagory 8"].Add(new Skill("D\u00A099"));
            //skills["Debug Catagory 8"].Add(new Skill("D\u00A0999"));
            //skills["Debug Catagory 8"].Add(new Skill("D\u00A09999"));
            //skills["Debug Catagory 8"].Add(new Skill("D\u00A099999"));
            //skills.Add("Debug Catagory 9", new List<Skill>());
            //skills["Debug Catagory 9"].Add(new Skill("D\u00A010"));
            //skills["Debug Catagory 9"].Add(new Skill("D\u00A01010"));
            //skills["Debug Catagory 9"].Add(new Skill("D\u00A0101010"));
            //skills.Add("Debug Catagory 10", new List<Skill>());
            //skills["Debug Catagory 10"].Add(new Skill("D\u00A011"));
            //skills["Debug Catagory 10"].Add(new Skill("D\u00A01111"));
            //skills.Add("Debug Catagory 11", new List<Skill>());
            //skills["Debug Catagory 11"].Add(new Skill("D\u00A012"));
            //skills["Debug Catagory 11"].Add(new Skill("D\u00A01212"));
            //skills["Debug Catagory 11"].Add(new Skill("D\u00A0121212"));
            //skills["Debug Catagory 11"].Add(new Skill("D\u00A012121212"));
        }

        // Load Items //
        if(true) {
            itemList.Add(new Consumable(1));
            itemList.Add(new Consumable(2, 23));
            itemList.Add(new Consumable(3, 2));
            itemList.Add(new Consumable(4, 4));
            itemList.Add(new Consumable(5, 11));
            itemList.Add(new Consumable(6, 99));
            itemList.Add(new Consumable(7, 47));
            itemList.Add(new Consumable(8, 1));
            itemList.Add(new Consumable(9, 1));
            itemList.Add(new Consumable(10, 1));
            itemList.Add(new Consumable(11, 1));
            itemList.Add(new Consumable(12, 1));
            itemList.Add(new Consumable(13, 1));
            itemList.Add(new Consumable(14, 1));
            itemList.Add(new Consumable(15, 1));
            itemList.Add(new Weapon(1, 1));
            itemList.Add(new Weapon(2, 1));
            itemList.Add(new Weapon(3, 1));
            itemList.Add(new Weapon(4, 1));
            itemList.Add(new Armor(1, 1));
            itemList.Add(new Armor(2, 2));
            itemList.Add(new Accessory(1, 1));
            itemList.Add(new Accessory(2, 2));
            itemList.Add(new Accessory(3, 1));
            itemList.Add(new Accessory(4, 5));
            itemList.Add(new Accessory(5, 1));
            itemList.Add(new Accessory(6, 1));
            itemList.Add(new Accessory(7, 1));
            itemList.Add(new Accessory(8, 1));
            itemList.Add(new Accessory(9, 1));
            itemList.Add(new Accessory(10, 1));
            itemList.Add(new Accessory(11, 1));
            itemList.Add(new Accessory(12, 1));
            itemList.Add(new Accessory(13, 1));
            itemList.Add(new Accessory(14, 1));
            itemList.Add(new Accessory(15, 1));
            itemList.Add(new Accessory(16, 1));
            itemList.Add(new Accessory(17, 1));
            itemList.Add(new Accessory(18, 1));
            itemList.Add(new Accessory(19, 1));
        }

        // Load Runes //
        if(true) {
            runeList.Add(new Rune(1));
            runeList.Add(new Rune(2));
            runeList.Add(new Rune(3));
            runeList.Add(new Rune(4));
            runeList.Add(new Rune(5));
            runeList.Add(new Rune(6));
            runeList.Add(new Rune(7));
            runeList.Add(new Rune(8));
            runeList.Add(new Rune(9));
            runeList.Add(new Rune(10));
            runeList.Add(new Rune(11));
            runeList.Add(new Rune(12));
            runeList.Add(new Rune(13));
            runeList.Add(new Rune(14));
            runeList.Add(new Rune(15));
            runeList.Add(new Rune(16));
        }
    }

    public void InitiateAttack(string attackKeyName)
    {
        Mob targetMob = null;
        if(BattleLogic.selectedMob != null)
            targetMob = BattleLogic.selectedMob.GetComponent<Mob>();

        Attack newAttack = new Attack(attackKeyName);

        currentBattleAction = new BattleAction(this, targetMob, newAttack);
    }

    public void InitiateUseSkill(Skill targetSkill)
    {
        // To-Do
    }

    public void InitiateUseItem(Item targetItem)
    {
        currentBattleAction = new BattleAction(this, null, targetItem);
    }

    public void UpdateAttackPhase()
    {
        if(currentBattleAction != null
        && currentBattleAction.attack != null
        && BattleLogic.currentActiveBattleAction == null
        && currentBattleAction.attack.castTimer < 1.0) {
            currentBattleAction.attack.castTimer += currentBattleAction.attack.castSpeed * Time.deltaTime;

            Vector2 waitBarSize = BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta;
            waitBarSize.x = BattleMenu.WAIT_BAR_SIZE * (1.0f - currentBattleAction.attack.castTimer);
            BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta = waitBarSize;

            if(currentBattleAction.attack.castTimer >= 1.0) {
                BattleLogic.actionList.Add(currentBattleAction);
                currentBattleAction = null;
            }
        }
    }

    public void UpdateUseItemPhase()
    {
        if(currentBattleAction != null
        && currentBattleAction.itemAction != null
        && BattleLogic.currentActiveBattleAction == null
        && currentBattleAction.itemAction.useItemTimer < 1.0) {
            currentBattleAction.itemAction.useItemTimer += currentBattleAction.itemAction.useItemSpeed * Time.deltaTime;

            Vector2 waitBarSize = BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta;
            waitBarSize.x = BattleMenu.WAIT_BAR_SIZE * (1.0f - currentBattleAction.itemAction.useItemTimer);
            BattleMenu.waitBar.GetComponent<RectTransform>().sizeDelta = waitBarSize;

            if(currentBattleAction.itemAction.useItemTimer >= 1.0) {
                BattleLogic.actionList.Add(currentBattleAction);
                currentBattleAction = null;
            }
        }
    }

    public void AddItemToInventory(Item targetItem, int targetQuantity)
    {
        bool itemFound = false;
        for(int i = 0; i < itemList.Count; i++) {
            if(itemList[i].num == targetItem.num && itemList[i].type.Equals(targetItem.type)) {
                itemList[i].quantity += targetQuantity;
                itemFound = true;
                break;
            }
        }

        if(!itemFound) {
            Item newItem = Item.LoadNewFromTarget(targetItem, targetQuantity);
            itemList.Add(newItem);
        }
    }

    public void AddItemToInventory(Item targetItem)
    {
        AddItemToInventory(targetItem, targetItem.quantity);
    }

    public void RemoveItemFromInventory(Item targetItem, int targetCount)
    {
        for(int i = itemList.Count - 1; i >= 0; i--) {
            if(itemList[i].num == targetItem.num && itemList[i].type.Equals(targetItem.type)) {
                if(itemList[i].quantity > targetCount)
                    itemList[i].quantity -= targetCount;
                else
                    itemList.RemoveAt(i);

                break;
            }
        }
    }

    public void RemoveItemFromInventory(Item targetItem)
    {
        RemoveItemFromInventory(targetItem, 1);
    }

    public void EquipTargetItemFromInventory(Item targetItem)
    {
        string targetSlot = targetItem.type;
        if(targetItem.type.Equals("Accessory")) {
            if(OverworldInput.equipMenuSelectionIndex == 2) targetSlot = "Accessory 1";
            else targetSlot = "Accessory 2";
        }

        Item previousSlotItem = gear[targetSlot];
        if(previousSlotItem != null)
            AddItemToInventory(previousSlotItem);

        gear[targetSlot] = Item.LoadNewFromTarget(targetItem, 1);

        RemoveItemFromInventory(targetItem, 1);
    }

    public void RemoveEquipmentFromSlot(int slotIndex)
    {
        string targetSlot = new List<string>(gear.Keys)[slotIndex];
        Item previousItem = gear[targetSlot];
        if(previousItem != null)
            AddItemToInventory(previousItem);

        gear[targetSlot] = null;
    }

    public void EquipTargetRuneFromInventory(Rune targetRune, int targetSlot)
    {
        if(equippedRunes[targetSlot] != null)
            runeList.Add(equippedRunes[targetSlot]);

        equippedRunes[targetSlot] = targetRune;

        runeList.Remove(targetRune);
    }

    public void RemoveRuneFromSlot(int targetSlot)
    {
        runeList.Add(equippedRunes[targetSlot]);
        equippedRunes[targetSlot] = null;
    }

    public void GenerateAttackInputStrings()
    {
        attackInputStrings.Clear();

        if(gear["Weapon"] != null) {
            Weapon targetWeapon = (Weapon) gear["Weapon"];
            foreach(string attackKey in targetWeapon.attackKeyList)
                attackInputStrings.Add(attackKey);
        }

        else
            attackInputStrings.Add("Punch");

        attackInputStrings.Add("Dodge");
        attackInputStrings.Add("Parry");
    }

    public List<Item> GetItemList(List<string> typeList)
    {
        List<Item> newItemList = new List<Item>();

        for(int i = 0; i < itemList.Count; i++) {
            if(typeList.Contains(itemList[i].type)
            || (typeList.Contains("Usable") && itemList[i].IsUsable()))
                newItemList.Add(itemList[i]);
        }

        return newItemList;
    }
}
