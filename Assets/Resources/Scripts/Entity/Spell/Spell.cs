public class Spell
{
    public int num = -1;
    public string name = "Default\u00A0Name";
    public string nameRaw = "Default Name";
    public string description = "Default description.";
    public string type = "";

    public Spell(int num)
    {
        this.num = num;
    }
    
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
