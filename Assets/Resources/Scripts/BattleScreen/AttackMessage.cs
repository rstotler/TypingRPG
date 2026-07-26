using System.Collections.Generic;
using UnityEngine;

public class AttackMessage
{
    List<string> messageList;
    int messageIndex = -1;

    float charTimer = 0.0f;
    float charSpeed = 80.0f;

    public bool firstUpdate = true;
    public bool destroyCheck = false;
    public bool endBattleMessage = false;

    public AttackMessage(List<string> messageList)
    {
        this.messageList = messageList;
    }

    public void Update()
    {
        // Only Runs While AttackMessageMenu Is Fully Opened //

        if(firstUpdate) {
            SetNextMessage();
            firstUpdate = false;
        }

        if(MessageMenu.messageText.maxVisibleCharacters < messageList[messageIndex].Length) {
            charTimer += charSpeed * Time.deltaTime;
            if(charTimer >= 1.0) {
                MessageMenu.messageText.maxVisibleCharacters += 1;
                charTimer = 0.0f;
            }
        }
    }

    public void GetInput()
    {
        if(Input.anyKeyDown && messageIndex >= 0 && messageIndex < messageList.Count) {
            if(MessageMenu.messageText.maxVisibleCharacters < messageList[messageIndex].Length)
                MessageMenu.messageText.maxVisibleCharacters = messageList[messageIndex].Length;
            else if(messageIndex < messageList.Count - 1)
                SetNextMessage();
            else {
                MessageMenu.messageText.text = "";
                MessageMenu.Instance.ResizeMenu(new Vector2(50.0f, BattleMenu.ATTACK_MESSAGE_SIZE.y), new Vector2((Screen.width / 2.0f) - (50.0f / 2.0f), BattleMenu.ATTACK_MESSAGE_LOCATION.y), false);

                destroyCheck = true;
            }
        }
    }

    public void SetNextMessage()
    {
        if(messageIndex < messageList.Count - 1) {
            messageIndex += 1;
            MessageMenu.messageText.text = messageList[messageIndex];
            MessageMenu.messageText.maxVisibleCharacters = 0;
        }
    }
}
