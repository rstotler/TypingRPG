using System.Collections.Generic;

public class Dialogue
{
    public DialogueSequence dialogueSequence;

    public string message = "";
    public List<DialogueMenuOption> menuOptions = null;

    public Dialogue(string message, List<DialogueMenuOption> menuOptions, DialogueSequence dialogueSequence)
    {
        this.dialogueSequence = dialogueSequence;

        this.message = message;
        this.menuOptions = menuOptions;
    }

    public Dialogue(string message, DialogueSequence dialogueSequence) : this(message, null, dialogueSequence) {}

    public List<string> GetMenuOptionsAsStrings()
    {
        List<string> optionsStringList = new List<string>();

        if(menuOptions  != null) {
            for(int i = 0; i < menuOptions.Count; i++)
                optionsStringList.Add(menuOptions[i].message);
        }

        return optionsStringList;
    }
}
