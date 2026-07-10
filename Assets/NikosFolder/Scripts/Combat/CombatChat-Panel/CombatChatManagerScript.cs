using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class CombatChatManagerScript : MonoBehaviour
{

    public static CombatChatManagerScript Instance;
    [SerializeField] private Transform chatContainer;
    [SerializeField] private CombatChatMessageUI chatMessagePrefab;
    [SerializeField] private ScrollRect chatScrollRect;
    private int maxMessages = 1000;

    private Queue<CombatChatMessageUI> messageQueue = new Queue<CombatChatMessageUI>(); //First in First Out 

    private void Awake()
    {
       Instance = this;
    }

    // Add a combat log message to the chat panel
    public void AddCombatLog(PlayerIDs attackerID, string attackerName, PlayerIDs targetID, string targetName, string actionText)
    {
        CombatChatMessageUI newMessage = Instantiate(chatMessagePrefab, chatContainer);
        newMessage.BuildLogMessage(attackerID, attackerName, targetID, targetName, actionText);
        messageQueue.Enqueue(newMessage);

        if(messageQueue.Count > maxMessages )
        {
            CombatChatMessageUI oldestMessage = messageQueue.Dequeue();
            Destroy(oldestMessage.gameObject);
        }
        Canvas.ForceUpdateCanvases(); 
        if (chatScrollRect != null)
        {
            chatScrollRect.verticalNormalizedPosition = 0f; 
        }
    }

    // Overloaded method for logs without a target
    public void AddCombatLog(PlayerIDs attackerID, string attackerName, string actionText)
    {
        CombatChatMessageUI newMessage = Instantiate(chatMessagePrefab, chatContainer);
        newMessage.BuildLogMessage(attackerID, attackerName,actionText);
        messageQueue.Enqueue(newMessage);

        if (messageQueue.Count > maxMessages)
        {
            CombatChatMessageUI oldestMessage = messageQueue.Dequeue();
            Destroy(oldestMessage.gameObject);
        }
        Canvas.ForceUpdateCanvases();
        if (chatScrollRect != null)
        {
            chatScrollRect.verticalNormalizedPosition = 0f;
        }
    }

}
