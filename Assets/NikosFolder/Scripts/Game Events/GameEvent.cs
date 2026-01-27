using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GameEvent", menuName = "Scriptable Objects/GameEvent")]
public class GameEvent : ScriptableObject
{
    public List<GameEventListener> listeners = new List<GameEventListener>();

    /// <summary>
    /// Raise Events through different methods
    /// </summary>
    private void Raise()
    {

    }

    #region Listener Manager

    /// <summary>
    /// Register listener from GameEventListener
    /// </summary>
    /// <param name="listener"></param>
    private void RegisterListener(GameEventListener listener) 
    {   
        if(listeners.Contains(listener))
        {
                listeners.Add(listener);
        }
    }

    /// <summary>
    /// Unregister listener (remove) from GameEventListener
    /// </summary>
    /// <param name="listener"></param>
    private void UnregisterListener(GameEventListener listener)
    {
        if(listeners.Contains(listener))
        {
            listeners.Remove(listener);
        }
    }

    #endregion
}
