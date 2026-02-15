using UnityEngine;
using UnityEngine.InputSystem;

public class CombatTurn_EventSystem : MonoBehaviour
{

    [SerializeField] private InGameEvent_InputHandler startTurnBaseMode;

    //Maybe have this in mind later? maxMS? for each player round ? 
    private float speed;

    private bool keyboardStartPressed;
    private bool keyboardEndPressed;


    private void OnEnable()
    {
      startTurnBaseMode.ButtonStartPressed += OnKeyboardStartPressed;
      startTurnBaseMode.ButtonStartPressed += OnKeyboardEndPressed;
    }

    private void OnDisable()
    {
        startTurnBaseMode.ButtonStartPressed -= OnKeyboardStartPressed;
        startTurnBaseMode.ButtonStartPressed -= OnKeyboardEndPressed;
    }


    //Propably will add this later for each combat round? 
    //Will see 
    private void Update()
    {
        
    }

    private void EachTurnCycle()
    {
        if (keyboardStartPressed)
        {
            //Put The Player On Turn base mode
        }
        else if(keyboardEndPressed) 
        {
            // If he presses end button end the turn base mode for the moment this will later be replaced 
        }
    }

    private void OnKeyboardStartPressed()
    {
        keyboardStartPressed = true;
    }

    private void OnKeyboardEndPressed()
    {
        keyboardEndPressed = true;
    }
}
