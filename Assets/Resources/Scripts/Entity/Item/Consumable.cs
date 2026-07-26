public class Consumable : Item
{
    public Consumable(int num, int quantity) : base(num, quantity)
    {
        type = "Consumable";

        LoadItemData(num);
    }

    public Consumable(int num) : this(num, 1) {}

    void LoadItemData(int num)
    {
        if(num == 1) {
            name = "Blue\u00A0Crystal";
        }

        else if(num == 2) {
            name = "Red\u00A0Crystal";
        }

        else if(num == 3) {
            name = "Potion";
        }

        else if(num == 4) {
            name = "Mega-Potion";
        }

        else if(num == 5) {
            name = "Mega-Phoenix";
        }

        else if(num == 6) {
            name = "Panacea";
        }

        else if(num == 7) {
            name = "Smelling\u00A0Salts";
        }

        else if(num == 8) {
            name = "Magicite";
        }

        else if(num == 9) {
            name = "Hero\u00A0Drink";
        }

        else if(num == 10) {
            name = "Herostone";
        }

        else if(num == 11) {
            name = "Earth\u00A0Stone";
        }

        else if(num == 12) {
            name = "Ether";
        }

        else if(num == 13) {
            name = "Moonstone";
        }

        else if(num == 14) {
            name = "Turbo\u00A0Ether";
        }

        else if(num == 15) {
            name = "Megalixir";
        }

        LoadRawNameData();
    }
}
