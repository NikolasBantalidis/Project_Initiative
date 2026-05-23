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
        if (index >= 0 && index < activeAbilities.Count)
        {
            AbilityData clickedAbility = activeAbilities[index];

            if (currentSelectedAbility == clickedAbility)
            {
                currentSelectedAbility = null;
                Debug.Log("<color=red>TOGGLED OFF:</color> The ability was cleared!");
            }
            else
            {
                currentSelectedAbility = clickedAbility;
                Debug.Log($"<color=green>TOGGLED ON:</color> {currentSelectedAbility.name} is queued! Movement should be locked.");
            }
        }
    }
    public bool HasQueuedAbility()
    {
        return currentSelectedAbility != null;
    }

    private void ClearAbility()
    {
        currentSelectedAbility = null;
        Debug.Log("Action complete. Hands cleared, movement unlocked.");
    }

    private void OnCombatClick()
    {
        if (currentSelectedAbility == null) { Debug.Log("Aborting: No ability selected."); return; }
        if (currentActiveHero == null) { Debug.Log("Aborting: No active hero."); return; }
        if (cam == null || Mouse.current == null) { Debug.Log(" Aborting: Missing Camera or Mouse."); return; }

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(new Vector3(mousePos.x,mousePos.y,0f));
        if (Physics.Raycast(ray, out RaycastHit hit,100f))
        {
            HeroActor targetActor = HeroRegistry.GetHeroFromCollider(hit.collider);

            if (targetActor != null)
            {
                ExecuteAbility(targetActor);
            }
         
        }
        
    }

    private void UpdateCurrentFighter(HeroActor activeHero)
    {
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
        }
       
    }

    private void ExecuteAbility(HeroActor targetActor)
    {
        if (targetActor == currentActiveHero) { Debug.Log("Target is self. Aborting."); return; }
        bool isAlly = (currentActiveHero.GetOwnerID() == targetActor.GetOwnerID());
        TargetAligment allowedTargets = currentSelectedAbility.GetAllowedTargets();
        if(allowedTargets == TargetAligment.Enemy && isAlly)
        {
            return;
        }
        if(allowedTargets == TargetAligment.Ally && !isAlly)
        {
            return;
        }
        float distanceToTarget = Vector3.Distance(currentActiveHero.transform.position, targetActor.transform.position);
        if (distanceToTarget > currentSelectedAbility.GetAbilityRange())
        {
            Debug.Log($"<color=orange>Aborting:</color> Enemy is out of range! Distance: {distanceToTarget}, Max Range: {currentSelectedAbility.GetAbilityRange()}");
            return;
        }

        if (distanceToTarget > currentSelectedAbility.GetAbilityRange())
        {
            return;
        }
        HealthManager targetHealth = targetActor.GetMyHealth();

        if (targetHealth != null)
        {
            if (currentSelectedAbility.GetAbilityType() == AbilityType.Damage)
            {
                int targetAC = targetActor.GetHeroData().GetArmourClass();
                int d20Roll = Random.Range(1, 21);
                float baseDamage = currentSelectedAbility.GetAbilityDamageNumber();
                if (d20Roll == 20)
                {
                    float critDamage = baseDamage * 2; 
                    Debug.Log($"<color=yellow>NATURAL 20! CRITICAL HIT!</color> Dealt {critDamage} damage to {targetActor.gameObject.name}!");

                    targetHealth.TakeDamage(critDamage, currentSelectedAbility.GetDamageType());
                }
                else if (d20Roll >= targetAC)
                {
                    Debug.Log($"<color=green>ATTACK HIT!</color> Rolled a {d20Roll} vs AC {targetAC}.");
                    targetHealth.TakeDamage(baseDamage, currentSelectedAbility.GetDamageType());
                }
                else
                {
                    Debug.Log($"<color=red>ATTACK MISSED!</color> Rolled a {d20Roll} vs AC {targetAC}.");
                }
            }
        }
        Invoke(nameof(ClearAbility), 0.1f);
    }

    #endregion
}
