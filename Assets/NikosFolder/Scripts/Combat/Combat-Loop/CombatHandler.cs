using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CombatHandler : MonoBehaviour
{

    public static CombatHandler Instance;
    #region Private Variables

    [SerializeField] private Camera cam;
    private PlayerInputHandler currentInputHandler;
    private HeroActor currentActiveHero;
    private List<AbilityData> activeAbilities = new List<AbilityData>();
    private AbilityData currentSelectedAbility;
    // private int consecutiveMisses = 0;
    private bool hasAttackedThisTurn = false;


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

    // This method is called when an ability is selected from the UI. It checks if the hero has already attacked this turn and toggles the selection of the ability.
    public void SelectAbility(int index)
    {
        if (hasAttackedThisTurn)
        {
            Debug.Log("Hero already attacked!");
            return;
        }
        if (index >= 0 && index < activeAbilities.Count)
        {
            AbilityData clickedAbility = activeAbilities[index];

            if (currentSelectedAbility == clickedAbility)
            {
                currentSelectedAbility = null;
                if (currentActiveHero != null && currentActiveHero.GetHeroAnimatorManager() != null)
                {
                    currentActiveHero.GetHeroAnimatorManager().SetLoading(false);
                }
                if (RangeVisualizer.Instance != null) RangeVisualizer.Instance.HideRange();
            }
            else
            {
                currentSelectedAbility = clickedAbility;
                if (currentActiveHero != null && currentActiveHero.GetHeroAnimatorManager() != null)
                {
                    currentActiveHero.GetHeroAnimatorManager().SetLoading(true, index);
                }
                if (RangeVisualizer.Instance != null && currentActiveHero != null)
                {
                   RangeVisualizer.Instance.ShowRange( currentActiveHero.transform.position,currentSelectedAbility.GetAbilityRange(),currentSelectedAbility.GetCustomRangeSprite());
                }
            }
        }
    }
    public bool HasQueuedAbility()
    {
        return currentSelectedAbility != null;
    }

    // This method clears the currently selected ability and resets the loading state of the hero's animator.
    private void ClearAbility()
    {
        currentSelectedAbility = null;

        if (currentActiveHero != null && currentActiveHero.GetHeroAnimatorManager() != null)
        {
            currentActiveHero.GetHeroAnimatorManager().SetLoading(false);
        }
        if (RangeVisualizer.Instance != null)
        {
            RangeVisualizer.Instance.HideRange();
        }
    }


    // This method handles the combat click event, checking if an ability is selected and if the click hits a valid target.
    private void OnCombatClick()
    {
        if (currentSelectedAbility == null)  return; 
        if (currentActiveHero == null) return; 
        
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(new Vector3(mousePos.x,mousePos.y,0f));
        if (Physics.Raycast(ray, out RaycastHit hit,100f))
        {
            HeroActor targetActor = HeroRegistry.GetHeroFromCollider(hit.collider);
            if (targetActor != null)
            {
                ExecuteAbility(targetActor);
                return;
            }
            else
            {
                ClearAbility();
            }
           
        }
    }

    // This method updates the current active hero and their abilities when the turn changes.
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
        hasAttackedThisTurn = false;
    }

    // This method executes the currently selected ability on the specified target actor.
    private void ExecuteAbility(HeroActor targetActor)
    {
        int cost = currentSelectedAbility.GetActionPointCost();

        if (!currentActiveHero.HasEnoughAP(cost))
        {
            ClearAbility();
            return;
        }

        AbilityData abilityToExecute = currentSelectedAbility;
        ClearAbility();

        bool isAlly = (currentActiveHero.GetOwnerID() == targetActor.GetOwnerID());
        TargetAligment allowedTargets = abilityToExecute.GetAllowedTargets();

        if (allowedTargets == TargetAligment.Enemy && isAlly) return;
        if (allowedTargets == TargetAligment.Ally && !isAlly) return;
        if (targetActor == currentActiveHero && allowedTargets == TargetAligment.Enemy) return;

        float distanceToTarget = Vector3.Distance(currentActiveHero.transform.position, targetActor.transform.position);
        if (distanceToTarget > abilityToExecute.GetAbilityRange())
        {
            Debug.Log("Target is out of range!");
            return;
        }

        currentActiveHero.SpendActionPoints(cost);
        hasAttackedThisTurn = true;

        int abilityIndex = activeAbilities.IndexOf(abilityToExecute);
        if (currentActiveHero.GetHeroAnimatorManager() != null)
        {
            currentActiveHero.GetHeroAnimatorManager().SetLoading(false);
            currentActiveHero.GetHeroAnimatorManager().PlayAttack(abilityIndex);
        }

        abilityToExecute.ExecuteAbilityEffect(currentActiveHero, targetActor);
    }

    #endregion
}
