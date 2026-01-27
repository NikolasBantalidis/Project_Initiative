using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Events;

public class GameEventListener : MonoBehaviour
{
    private GameEvent gameEvent;
    public UnityEvent response;


    /// <summary>
    /// On player spawning do the game events needed
    /// </summary>
    private void OnEnable()
    {
        gameEvent.RegisterListener(this);
    }

    /// <summary>
    /// On player despawning do the game events needed
    /// </summary>
    private void OnDisable()
    {
        gameEvent.UnregisterListener(this);
    }


    public void OnInvoke()
    {

    }
}
