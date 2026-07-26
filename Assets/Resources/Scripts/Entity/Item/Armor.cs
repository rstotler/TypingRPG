public class Armor : Item
{
    public Armor(int num, int quantity) : base(num, quantity)
    {
        type = "Armor";

        LoadItemData(num);
    }

    public Armor(int num) : this(num, 1) {}

    void LoadItemData(int num)
    {
        if(num == 1) {
            name = "Mythril\u00A0Armor";
        }

        else if(num == 2) {
            name = "Crystal\u00A0Armor";
        }

        LoadRawNameData();
    }
}
