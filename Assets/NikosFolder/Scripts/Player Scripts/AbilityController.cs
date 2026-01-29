using UnityEngine;
using UnityEngine.InputSystem;

public class AbilityController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("Input Actions")]
    [SerializeField] private InputAction transformBearAction;
    [SerializeField] private InputAction transformCatAction;
    [SerializeField] private InputAction transformHumanAction;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Scales")]
    [SerializeField] private Vector3 humanScale = Vector3.one;
    [SerializeField] private Vector3 bearScale = new Vector3(1.4f,1.4f,1.4f);
    [SerializeField] private Vector3 catScale = new Vector3(0.3f,0.3f,0.3f);
    
    private AbilitiesState currentAbility = AbilitiesState.HumanTransformation;
    public event System.Action<AbilitiesState> AbilityChanged;

    private void Awake()
    {

    }
    void Start()
    {
        Debug.Log($"Current State {currentAbility}");
    }

    private void OnEnable()
    {
        transformHumanAction.Enable();
        transformCatAction.Enable();
        transformBearAction.Enable();

        transformBearAction.performed += OnTransformBear;
        transformHumanAction.performed += OnTransformHuman;
        transformCatAction.performed += OnTransformCat;
    }

    private void OnDisable()
    {
        transformHumanAction.Disable();
        transformCatAction.Disable();
        transformBearAction.Disable();

        transformBearAction.performed -= OnTransformBear;
        transformHumanAction.performed -= OnTransformHuman;
        transformCatAction.performed -= OnTransformCat;

    }


    private void OnTransformBear(InputAction.CallbackContext context)
    {
        SetAbility(AbilitiesState.BearTrasformation);
    }

    private void OnTransformCat(InputAction.CallbackContext context)
    {
        SetAbility(AbilitiesState.CatTransformation);
    }
    private void OnTransformHuman(InputAction.CallbackContext context)
    {
        SetAbility(AbilitiesState.HumanTransformation);
    }

    private void SetAbility(AbilitiesState  newAbility)
    {
        if(currentAbility == newAbility) return;

        currentAbility = newAbility;
        AbilityChanged?.Invoke(currentAbility);
        ApplyAbility(currentAbility);
    }

    private void ApplyAbility(AbilitiesState ability)
    {
        if(ability == AbilitiesState.HumanTransformation)
        {
            player.localScale = humanScale;
        }
        else if (ability == AbilitiesState.BearTrasformation)
        {
            player.localScale = bearScale;
        }
        else if(ability == AbilitiesState.CatTransformation)
        {
            player.localScale = catScale;
        }
    }

}

public enum AbilitiesState
{
    HumanTransformation,
    BearTrasformation,
    CatTransformation
}
