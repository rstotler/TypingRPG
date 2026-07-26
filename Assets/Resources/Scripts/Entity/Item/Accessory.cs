public class Accessory : Item
{
    public Accessory(int num, int quantity) : base(num, quantity)
    {
        type = "Accessory";

        LoadItemData(num);
    }

    public Accessory(int num) : this(num, 1) {}

    void LoadItemData(int num)
    {
        if(num == 1) {
            name = "Sprint\u00A0Shoes";
        }

        else if(num == 2) {
            name = "Power\u00A0Glove";
        }

        else if(num == 3) {
            name = "Power\u00A0Wrist";
        }

        else if(num == 4) {
            name = "Talisman";
        }

        else if(num == 5) {
            name = "Crystal\u00A0Necklace";
        }

        else if(num == 6) {
            name = "Water\u00A0Ring";
        }

        else if(num == 7) {
            name = "Jade\u00A0Pendant";
        }

        else if(num == 8) {
            name = "Star\u00A0Pendant";
        }

        else if(num == 9) {
            name = "Dino\u00A0Bone";
        }

        else if(num == 10) {
            name = "Power\u00A0Soul";
        }

        else if(num == 11) {
            name = "Relic\u00A0Ring";
        }

        else if(num == 12) {
            name = "White\u00A0Cape";
        }

        else if(num == 13) {
            name = "Goggles";
        }

        else if(num == 14) {
            name = "Black\u00A0Belt";
        }

        else if(num == 15) {
            name = "Genji\u00A0Glove";
        }

        else if(num == 16) {
            name = "Sneak\u00A0Ring";
        }

        else if(num == 17) {
            name = "Gem\u00A0Box";
        }

        else if(num == 18) {
            name = "Tintinibar";
        }

        else if(num == 19) {
            name = "Charm\u00A0Bangle";
        }

        LoadRawNameData();
    }
}
