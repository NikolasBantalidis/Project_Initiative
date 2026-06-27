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
                if (currentActiveHero != null && currentActiveHero.GetHeroAnimatorManager() != null)
                {
                    currentActiveHero.GetHeroAnimatorManager().SetLoading(false);
                }
            }
            else
            {
                currentSelectedAbility = clickedAbility;
                if (currentActiveHero != null && currentActiveHero.GetHeroAnimatorManager() != null)
                {
                    currentActiveHero.GetHeroAnimatorManager().SetLoading(true, index);
                }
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

        if (currentActiveHero != null && currentActiveHero.GetHeroAnimatorManager() != null)
        {
            currentActiveHero.GetHeroAnimatorManager().SetLoading(false);
        }
    }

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
        int cost = currentSelectedAbility.GetActionPointCost();

        if (!currentActiveHero.HasEnoughAP(cost))
        {
            ClearAbility();
            return;
        }

        currentActiveHero.SpendActionPoints(cost);
        int abilityIndex = activeAbilities.IndexOf(currentSelectedAbility);

        if (currentActiveHero.GetHeroAnimatorManager() != null)
        {
            currentActiveHero.GetHeroAnimatorManager().SetLoading(false);
            currentActiveHero.GetHeroAnimatorManager().PlayAttack(abilityIndex);
        }

        bool isAlly = (currentActiveHero.GetOwnerID() == targetActor.GetOwnerID());
        TargetAligment allowedTargets = currentSelectedAbility.GetAllowedTargets();

        if (allowedTargets == TargetAligment.Enemy && isAlly)
        {
            return;
        }

        if (allowedTargets == TargetAligment.Ally && !isAlly)
        {
            return;
        }

        if (targetActor == currentActiveHero && allowedTargets == TargetAligment.Enemy)
        {
            return;
        }

        float distanceToTarget = Vector3.Distance(currentActiveHero.transform.position, targetActor.transform.position);

        if (distanceToTarget > currentSelectedAbility.GetAbilityRange()) return;

        currentSelectedAbility.ExecuteAbilityEffect(currentActiveHero, targetActor);

        Invoke(nameof(ClearAbility), 0.1f);
    }

    #endregion
}
