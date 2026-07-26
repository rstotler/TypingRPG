
using UnityEngine;

public class Rune
{
    public int num;
    public string name = "Default\u00A0Name";
    public string nameRaw = "Default Name";

    public Rune(int num)
    {
        this.num = num;

        name = "Rune\u00A0" + num;
        nameRaw = "Rune " + num;

        // Debug Name //
        if(num > 6 && num < 12) {
            name = "";
            nameRaw = "";

            for(int i = 0; i < Random.Range(4, 9); i++) {
                name += "abcd"[Random.Range(0, 4)];
                if(name.Length == 1) name = name.ToUpper();
            }
            nameRaw = name;
        }
    }
}
