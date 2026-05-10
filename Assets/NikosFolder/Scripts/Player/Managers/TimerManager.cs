using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System;

public class TimerManager:MonoBehaviour
{
    public static TimerManager Instance;

    public static event Action<float> OnTimerTicked;

    #region Private Variables
    [SerializeField] private float totalTimer;
    private float currentTimer;
    //[SerializeField] private bool hasTimerEnded;
    private Coroutine startTurnTimer;
    #endregion

    #region Public Getters And Setters
    public float GetCurentTimer() => currentTimer;
    public float SetCurrentTimer(float timer)
    {
        currentTimer = timer;
        return currentTimer;
    }
    #endregion

    private void Awake()
    {
        Instance = this;

        //Here i am going to add an "override" that changes the timer from the options panel and it transfers the timer float here 

    }

    //Sets the currentTimer to the max value which is totalTimer
    //Will be used at the start of each heroes turn so the timer always resets
    public void StartTimer(float time)
    {
        StopTimer();
        totalTimer = time; // for now this is like that because i havent made the options accesiblity stuff yet :0 karkinos
        currentTimer = totalTimer;
        OnTimerTicked?.Invoke(currentTimer);
        startTurnTimer = StartCoroutine(StartTurnTimerNumerator());
    }

    public void StopTimer()
    {
        if(startTurnTimer != null)
            {
                StopCoroutine(startTurnTimer);
                startTurnTimer = null;
            }
    }

    //Calculates if the timer runs out and gives a bool for if the timer has ended
    //Will be used for each heroes turn to check if they have avaiable time for their turn (Turn Manager Possibly)
    private IEnumerator StartTurnTimerNumerator()
    {
        while(currentTimer > 0)   
        { 
            //Debug.Log($"Time Remaining For Turn : {currentTimer}");
            yield return new WaitForSeconds(1f);
            currentTimer -= 1f;
            OnTimerTicked?.Invoke(currentTimer);
        }
        Debug.Log($"Time is up for the turn to advance");
        TurnManager.Instance.AdvanceTurnOrder();
    }
}
