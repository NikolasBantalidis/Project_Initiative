using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshSwitcher : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private NavMeshObstacle obstacle;


    public void EnableObstacle()
    {
        Debug.Log($"{gameObject.name} switching to obstacle mode");
        StartCoroutine(SwitchToObstacle());
    }

    private IEnumerator SwitchToObstacle()
    {
        if (agent != null) agent.enabled = false;
        yield return null;
        if (obstacle != null) obstacle.enabled = true;
    }

    public void EnableAgent()
    {
        Debug.Log($"{gameObject.name} switching to agent mode");
        StartCoroutine(SwitchToAgent());
    }

    private IEnumerator SwitchToAgent()
    {
        if (obstacle != null) obstacle.enabled = false;
        yield return null; 
        if (agent != null) agent.enabled = true;
    }
    
}
