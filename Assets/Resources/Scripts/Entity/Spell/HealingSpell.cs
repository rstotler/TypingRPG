public class HealingSpell : Spell
{
    public HealingSpell(int num) : base(num)
    {
        type = "Healing";

        LoadSpellData();
    }

    public void LoadSpellData()
    {
        if(num == 1) {
            name = "Heal";
        }

        else if(num == 2) {
            name = "Pray";
        }

        else if(num == 3) {
            name = "Peace";
        }

        else if(num == 4) {
            name = "Regen";
        }

        else if(num == 5) {
            name = "Restore";
        }

        else if(num == 6) {
            name = "Cure";
        }

        else if(num == 7) {
            name = "Cleanse";
        }

        LoadRawNameData();
    }
}
