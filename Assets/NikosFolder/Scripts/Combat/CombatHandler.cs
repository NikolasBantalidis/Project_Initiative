using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CombatHandler : MonoBehaviour
{

    public static CombatHandler Instance;
    #region Private Variables

    [SerializeField] private Camera cam;
    //[SerializeField] private LayerMask enemyMask;

    private PlayerInputHandler currentInputHandler;
    private HeroActor currentActiveHero;
    private List<AbilityData> activeAbilities = new List<AbilityData>();
    private AbilityData currentSelectedAbility;


    #endregion


    private void Awake()
    {
        Instance = this;    
        if (cam == null) cam = Camera.main;
        Debug.Log("<b>[1] Combat Manager AWAKE and ready.</b>");
    }

    private void OnEnable()
    {
        
        TurnManager.OnTurnChanged += UpdateCurrentFighter;
    }

    private void OnDisable()
    {
       
        TurnManager.OnTurnChanged -= UpdateCurrentFighter;
    }

    #region Methods

    public void SelectAbility(int index)
    {
        Debug.Log($"<b>[4] UI told Combat Manager to equip ability at index {index}.</b>");
        if (index >= 0 && index < activeAbilities.Count)
        {
            currentSelectedAbility = activeAbilities[index];
            Debug.Log($"<color=cyan>{currentActiveHero.gameObject.name} readied ability: {currentSelectedAbility.GetAbilityName()}</color>");
        }
        else
        {
            Debug.LogError($"<color=red>FAILED:</color> Index {index} is out of bounds or abilities list is empty!");
        }
    }

    private void OnCombatClick()
    {
        Debug.Log("<b>[5] Mouse Click Detected by Combat Script!</b>");
        if (currentSelectedAbility == null) { Debug.Log("-- Aborting: No ability selected."); return; }
        if (currentActiveHero == null) { Debug.Log("-- Aborting: No active hero."); return; }
        if (cam == null || Mouse.current == null) { Debug.Log("-- Aborting: Missing Camera or Mouse."); return; }

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(new Vector3(mousePos.x,mousePos.y,0f));

        Debug.Log("-- Firing Raycast...");
        if (Physics.Raycast(ray, out RaycastHit hit,100f))
        {
            Debug.Log($"-- Raycast hit object: {hit.collider.gameObject.name} on the Enemy layer.");
            HeroActor targetActor = HeroRegistry.GetHeroFromCollider(hit.collider);

            if (targetActor != null)
            {
                Debug.Log($"-- SUCCESS! Found {targetActor.gameObject.name} in the Registry! Executing ability...");
                ExecuteAbility(targetActor);
            }
            else
            {
                Debug.Log($"<color=red>-- FAILED:</color> {hit.collider.gameObject.name} has a collider, but is NOT registered in the HeroRegistry!");
            }
            
        }
        else
        {
            Debug.Log("-- Raycast missed. Did you click the floor? (Ensure enemy is on the correct Layer)");
        }
    }

    private void UpdateCurrentFighter(HeroActor activeHero)
    {
        Debug.Log($"<b>[2] TurnManager updated Combat Manager. Active Hero is now: {activeHero.gameObject.name}</b>");
        if (currentInputHandler != null)
        {
            currentInputHandler.ClickToMoveInstatiated -= OnCombatClick;
        }
        currentActiveHero = activeHero;
        activeAbilities = currentActiveHero.GetHeroData().GetHeroAbilities();
        currentSelectedAbility = null;
        currentInputHandler = currentActiveHero.GetPlayerInputHandler();
        if (currentInputHandler != null)
        {
            currentInputHandler.ClickToMoveInstatiated += OnCombatClick;
            Debug.Log("<b>[3] Successfully wired up the mouse to the active hero!</b>");
        }
        else
        {
            Debug.LogError("<color=red>FATAL ERROR:</color> Could not find the Input Handler on the active hero!");
        }
    }

    private void ExecuteAbility(HeroActor targetActor)
    {
        if (targetActor == currentActiveHero) { Debug.Log("Target is self. Aborting."); return; }
        bool isAlly = (currentActiveHero.GetOwnerID() == targetActor.GetOwnerID());
        TargetAligment allowedTargets = currentSelectedAbility.GetAllowedTargets();
        if(allowedTargets == TargetAligment.Enemy && isAlly)
        {
            Debug.Log("<color=orange> Wrong Target dumb fk:</color> you cant use this attack on an ally stupid");
            return;
        }
        if(allowedTargets == TargetAligment.Ally && !isAlly)
        {
            Debug.Log("<color=orange> Wrong Target dumb fk:</color> you cant use this action on enemy stupid");
            return;
        }


        float distanceToTarget = Vector3.Distance(currentActiveHero.transform.position, targetActor.transform.position);
        
        if(distanceToTarget > currentSelectedAbility.GetAbilityRange())
        {
            Debug.Log($"<color=yellow>Combat:</color> Enemy is too far you fuck Range is {currentSelectedAbility.GetAbilityRange()}, but target is {distanceToTarget} units away.");
            return;
        }
        HealthManager targetHealth = targetActor.GetMyHealth();

        if (targetHealth != null)
        {
            if (currentSelectedAbility.GetAbilityType() == AbilityType.Damage)
            {
                targetHealth.TakeDamage(currentSelectedAbility.GetAbilityDamageNumber(), currentSelectedAbility.GetDamageType());
                Debug.Log($"<color=red>You actually Hit it dmb fk. you dealt {currentSelectedAbility.GetAbilityDamageNumber()} {currentSelectedAbility.GetDamageType()}");
            }
        }
    }

    #endregion
}
