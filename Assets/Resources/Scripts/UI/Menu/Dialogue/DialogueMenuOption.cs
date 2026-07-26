public class DialogueMenuOption
{
    public string message = "";
    public string changeDialogueLevel = "";
    public int changeDialogueIndex = -1;

    public DialogueMenuOption(string message, string changeDialogueLevel, int changeDialogueIndex)
    {
        this.message = message;
        this.changeDialogueLevel = changeDialogueLevel;
        this.changeDialogueIndex = changeDialogueIndex;
    }
}
