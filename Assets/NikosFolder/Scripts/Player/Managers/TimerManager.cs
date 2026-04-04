using Unity.VisualScripting;
using UnityEngine;

public class TimerManager:MonoBehaviour
{
    [SerializeField] private float totalTimer;
    private float currentTimer;
    [SerializeField] private bool hasTimerEnded;

    //Sets the currentTimer to the max value which is totalTimer
    //Will be used at the start of each heroes turn so the timer always resets
    public float SetTimer()
    {
        currentTimer = totalTimer;
        return currentTimer;
    }

    //Calculates if the timer runs out and gives a bool for if the timer has ended
    //Will be used for each heroes turn to check if they have avaiable time for their turn (Turn Manager Possibly)
    public bool CheckTimer()
    {
        currentTimer -= Time.deltaTime;
        if(currentTimer <= 0)
        {
            currentTimer = 0;
            return hasTimerEnded = true;
        }
        else return hasTimerEnded = false;      
    }
}
