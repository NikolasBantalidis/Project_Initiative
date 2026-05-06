using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    private void OnEnable()
    {
       TimerManager.OnTimerTicked += UpdateTimerTextUI;
    }

    private void OnDisable()
    {
        TimerManager.OnTimerTicked -= UpdateTimerTextUI;
    }


    private void UpdateTimerTextUI(float timeRemaining)
    {
        if(timerText != null)
        {
            timerText.text = timeRemaining.ToString();
            if(timeRemaining <= 5f)
            {
                timerText.color = Color.red;
            }
            else
            {
                timerText.color = Color.black;
            }
        }
    }
}
