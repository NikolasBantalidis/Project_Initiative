using UnityEngine;

public class WorldEventTrigger : MonoBehaviour
{
    private float internalTimer = 0f;
    private bool hasTimerStarted = false;

    public float GetInternalTimer() => internalTimer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hasTimerStarted = true;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if(hasTimerStarted)
        {
            internalTimer += Time.deltaTime;
           
        }
    }
}
