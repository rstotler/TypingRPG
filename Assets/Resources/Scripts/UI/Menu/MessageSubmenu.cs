using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MessageSubmenu : Menu
{
    public static MessageSubmenu Instance;

    public static GameObject TEXT_CONTAINER;

    public static Dialogue targetDialogue = null;
    public static int optionChoiceIndex = -1;

    void Awake()
    {
        base.Awake();

        Instance = this;

        TEXT_CONTAINER = transform.Find("Menu Options Text").gameObject;
    }

    void Update()
    {
        base.Update();

        List<string> dialogOptions = new List<string>();
        if(targetDialogue != null && targetDialogue.menuOptions != null)
            dialogOptions = targetDialogue.GetMenuOptionsAsStrings();

        // Menu Just Finished Resizing //
        if(justFinishedOpening) {

            // Just Finished Opening //
            if(currentSize.y != 50.0f) {
                TEXT_CONTAINER.SetActive(true);

                optionChoiceIndex = -1;

                for(int i = 0; i < TEXT_CONTAINER.transform.childCount; i++) {
                    if(i < dialogOptions.Count) {
                        Vector3 textGameObjectLocalPosition = new Vector3(25.0f, 0, 0);
                        textGameObjectLocalPosition.y = -currentSize.y + (TEXT_CONTAINER.transform.GetChild(i).GetComponent<RectTransform>().sizeDelta.y * (dialogOptions.Count - i));
                        TEXT_CONTAINER.transform.GetChild(i).localPosition = textGameObjectLocalPosition;

                        Vector2 newTextGameObjectSize = TEXT_CONTAINER.transform.GetChild(i).GetComponent<RectTransform>().sizeDelta;
                        newTextGameObjectSize.x = 135.0f;
                        TEXT_CONTAINER.transform.GetChild(i).GetComponent<RectTransform>().sizeDelta = newTextGameObjectSize;

                        TEXT_CONTAINER.transform.GetChild(i).GetComponent<TMP_Text>().text = dialogOptions[i];

                        if(!TEXT_CONTAINER.transform.GetChild(i).gameObject.activeInHierarchy)
                            TEXT_CONTAINER.transform.GetChild(i).gameObject.SetActive(true);

                        TEXT_CONTAINER.transform.GetChild(i).gameObject.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                    }
                    else
                        TEXT_CONTAINER.transform.GetChild(i).gameObject.SetActive(false);
                }
            }

            // Just Finished Closing //
            else {
                gameObject.SetActive(false);

                targetDialogue.dialogueSequence.SetNextMessage(optionChoiceIndex);
            }
        }
    }
}
