public class ShopItem
{
    public int num;
    public string name;
    public string nameRaw;
    public string type;
    public int quantity;
    public int buyQuantity;
    public int value;

    public ShopItem(int num, string type, int quantity)
    {
        this.num = num;
        this.type = type;
        this.quantity = quantity;

        Item item = Item.LoadNewFromNumAndType(num, type, 1);
        name = item.name;
        nameRaw = item.nameRaw;
        value = item.value;
    }
}
