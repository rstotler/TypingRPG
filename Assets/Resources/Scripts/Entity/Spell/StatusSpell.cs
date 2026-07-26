public class StatusSpell : Spell
{
    public StatusSpell(int num) : base(num)
    {
        type = "Status";

        LoadSpellData();
    }

    public void LoadSpellData()
    {
        if(num == 1) {
            name = "Slow";
        }

        else if(num == 2) {
            name = "Haste";
        }

        else if(num == 3) {
            name = "Bind";
        }

        else if(num == 4) {
            name = "Esuna";
        }

        else if(num == 5) {
            name = "Scan";
        }

        LoadRawNameData();
    }
}
