using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private AbilityController abilityController;
    [SerializeField] private InputAction interactAction;
    [SerializeField] private TMP_Text inGameText;

    private bool isBear;
    private GameObject currentDestructible;

    private void OnEnable()
    {
        abilityController.AbilityChanged += OnAbilityChange;
        interactAction.Enable();
        interactAction.performed += OnInteract;
    }
    private void OnDisable()
    {
        abilityController.AbilityChanged -= OnAbilityChange;
        interactAction.Disable();
        interactAction.performed -= OnInteract;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Destructable"))
        {
            if (isBear)
                {
                  inGameText.gameObject.SetActive(true);
                  inGameText.text = "Press F to Destroy Log";
                }
          currentDestructible = other.gameObject;
        }   
    }
    private void OnAbilityChange(AbilitiesState abilityState)
    {
       isBear = (abilityState == AbilitiesState.BearTrasformation);
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if(!isBear) return;
        if(currentDestructible == null) return;
        Destroy(currentDestructible);
        currentDestructible = null;
    }
}
