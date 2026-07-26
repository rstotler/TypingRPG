using System.Collections.Generic;

public class Weapon : Item
{
    public List<string> attackKeyList = new List<string>();

    public Weapon(int num, int quantity) : base(num, quantity)
    {
        type = "Weapon";

        LoadItemData(num);
    }

    public Weapon(int num) : this(num, 1) {}

    void LoadItemData(int num)
    {
        if(num == 1) {
            name = "Mythril\u00A0Spear";
            attackKeyList.Add("Stab");
        }

        else if(num == 2) {
            name = "Crystal\u00A0Sword";
            attackKeyList.Add("Stab");
            attackKeyList.Add("Slash");
        }

        else if(num == 3) {
            name = "Lancelet";
            attackKeyList.Add("Stab");
        }

        else if(num == 4) {
            name = "Pistol";
            attackKeyList.Add("Shoot");
        }

        LoadRawNameData();
    }
}
