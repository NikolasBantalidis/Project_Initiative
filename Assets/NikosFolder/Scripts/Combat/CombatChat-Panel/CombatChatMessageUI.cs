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

    // Builds the log message with color-coded player names and action text
    public void BuildLogMessage(PlayerIDs attackerID , string attackerName , PlayerIDs targetID,string targetName,string actionText)
    {
        string attackerHex = GetPlayerColorHex(attackerID);
        string targetHex = GetPlayerColorHex(targetID);
        string finalMessage = $"<color={attackerHex}>[{attackerID}] {attackerName}</color> {actionText} <color={targetHex}>{targetName} [{targetID}]</color>.";
        messageText.text = finalMessage;
    }

    //overload for when there is no target
    public void BuildLogMessage(PlayerIDs attackerID, string attackerName, string actionText)
    {
        string attackerHex = GetPlayerColorHex(attackerID);
        string finalMessage = $"<color={attackerHex}>[{attackerID}] {attackerName}</color> {actionText}";
        messageText.text = finalMessage;
    }

    // Helper method to get the hex color string for a given player ID
    private string GetPlayerColorHex(PlayerIDs playerID)
    {
        Color playerColor = (playerID == PlayerIDs.Player1) ? player1MessageColor : player2MessageColor;
        return "#" + ColorUtility.ToHtmlStringRGB(playerColor);
    }

    // Highlights the specified text with the damage color
    public string HighlightText(string textToHighlight)
    {
        string colorHex = "#" + ColorUtility.ToHtmlStringRGB(damageColor);
        return $"<color={colorHex}>{textToHighlight}</color>";
    }

    
}
