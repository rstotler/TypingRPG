using UnityEngine;

public class AttackSpell : Spell
{
    public AttackSpell(int num) : base(num)
    {
        type = "Attack";

        LoadSpellData();
    }

    public void LoadSpellData()
    {
        if(num == 1) {
            name = "Fire";
        }

        else if(num == 2) {
            name = "Ice";
        }

        else if(num == 3) {
            name = "Lightning";
        }

        else if(num == 4) {
            name = "Quake";
        }

        else if(num == 5) {
            name = "Water";
        }

        else if(num == 6) {
            name = "Psychic";
        }

        else if(num == 7) {
            name = "Bolt";
        }

        else if(num == 8) {
            name = "Flame";
        }

        else if(num == 9) {
            name = "Rock";
        }

        else if(num == 10) {
            name = "Blizzard";
        }

        else if(num == 11) {
            name = "Explosion";
        }

        else if(num == 12) {
            name = "Tornado";
        }

        else if(num == 13) {
            name = "Boulder";
        }

        else if(num == 14) {
            name = "Laser";
        }

        else if(num == 15) {
            name = "Molten";
        }

        else if(num == 16) {
            name = "Avalanche";
        }

        else if(num == 17) {
            name = "Tsunami";
        }

        else if(num == 18) {
            name = "Fissure";
        }

        else if(num == 19) {
            name = "Surf";
        }

        else if(num == 20) {
            name = "Bubble";
        }

        LoadRawNameData();
    }
}
