using UnityEngine;

public class Item
{
    public int num = -1;
    public string name = "Default\u00A0Name";
    public string nameRaw = "Default Name";
    public string description = "Default item description.";

    public string type = "Item";
    public int quantity = 1;
    public int sellQuantity = 1;
    public int value = Random.Range(1, 5000);

    public Item(int num, int quantity)
    {
        this.num = num;
        this.quantity = quantity;
    }

    public Item(int num) : this(num, 1) {}

    public static Item LoadNewFromTarget(Item targetItem, int quantity)
    {
        if(targetItem.type.Equals("Consumable")) {
            Consumable newItem = new Consumable(targetItem.num, quantity);
            return newItem;
        } else if(targetItem.type.Equals("Weapon")) {
            Weapon newItem = new Weapon(targetItem.num, quantity);
            return newItem;
        } else if(targetItem.type.Equals("Armor")) {
            Armor newItem = new Armor(targetItem.num, quantity);
            return newItem;
        } else if(targetItem.type.Equals("Accessory")) {
            Accessory newItem = new Accessory(targetItem.num, quantity);
            return newItem;
        }

        return null;
    }

    public static Item LoadNewFromNumAndType(int num, string type, int quantity)
    {
        if(type.Equals("Consumable")) {
            Consumable newItem = new Consumable(num, quantity);
            return newItem;
        } else if(type.Equals("Weapon")) {
            Weapon newItem = new Weapon(num, quantity);
            return newItem;
        } else if(type.Equals("Armor")) {
            Armor newItem = new Armor(num, quantity);
            return newItem;
        } else if(type.Equals("Accessory")) {
            Accessory newItem = new Accessory(num, quantity);
            return newItem;
        }

        return null;
    }

    public void LoadRawNameData()
    {
        string newRawName = "";
        foreach(char c in name) {
            if(string.Equals(c.ToString(), "\u00A0", System.StringComparison.OrdinalIgnoreCase))
                newRawName += " ";
            else
                newRawName += c;
        }
        nameRaw = newRawName;
    }

    public bool IsUsable()
    {
        if(type.Equals("Weapon") || type.Equals("Armor") || type.Equals("Accessory"))
            return false;

        return true;
    }
}
