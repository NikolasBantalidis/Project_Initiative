using TMPro;
using UnityEngine;

public class EndGameMessage : MonoBehaviour
{
    [SerializeField] private TMP_Text winnerText;

    private void Start()
    {
        if (winnerText != null)
        {
            winnerText.text = $"{EndConditionManager.lastWinner} HAS WON THE MATCH!";
        }
    }
}
