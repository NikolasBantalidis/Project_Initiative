using TMPro;
using UnityEngine;
using System.Collections;

public class CombatChatMessageUI : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Color player1MessageColor = Color.red;
    [SerializeField] private Color player2MessageColor = Color.blue;
    [SerializeField] private Color damageColor = Color.green;


    public TMP_Text GetMessageText() => messageText;
    public Color GetPlayer1MessageColor() => player1MessageColor;
    public Color GetPlayer2MessageColor() => player2MessageColor;
   // private string bufferedMessage = "";

    public void BuildLogMessage(PlayerIDs attackerID , string attackerName , PlayerIDs targetID,string targetName,string actionText)
    {
        string attackerHex = GetPlayerColorHex(attackerID);
        string targetHex = GetPlayerColorHex(targetID);
        string finalMessage = $"<color={attackerHex}>[{attackerID}] {attackerName}</color> {actionText} <color={targetHex}>{targetName} [{targetID}]</color>.";
        messageText.text = finalMessage;
        //messageText.ForceMeshUpdate();
        Debug.Log($"<color=cyan>CHAT DEBUG:</color> Attempting to print: {messageText.text}");
    }

    private string GetPlayerColorHex(PlayerIDs playerID)
    {
        Color playerColor = (playerID == PlayerIDs.Player1) ? player1MessageColor : player2MessageColor;
        return "#" + ColorUtility.ToHtmlStringRGB(playerColor);
    }

    public string HighlightText(string textToHighlight)
    {
        string colorHex = "#" + ColorUtility.ToHtmlStringRGB(damageColor);
        return $"<color={colorHex}>{textToHighlight}</color>";
    }

    
}
