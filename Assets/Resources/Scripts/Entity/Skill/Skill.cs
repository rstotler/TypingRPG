using UnityEngine;

public class Skill
{
    public string name;
    public string nameRaw;
    public float learnedPercent = 0.0f;
    public bool isPassive = false;

    public Skill(string name, bool isPassive)
    {
        this.name = name;
        this.isPassive = isPassive;

        if(Random.Range(0, 4) == 0) learnedPercent = 100.0f;
        else learnedPercent = Random.Range(1.0f, 20.0f);

        LoadRawNameData();
    }

    public Skill(string name) : this(name, false) {}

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

}
