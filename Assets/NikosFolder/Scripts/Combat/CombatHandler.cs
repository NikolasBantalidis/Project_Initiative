using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CombatHandler : MonoBehaviour
{

    public static CombatHandler Instance;
    #region Private Variables

    [SerializeField] private Camera cam;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private LayerMask enemyMask;


   private HeroActor currentActiveHero;
    private List<AbilityData> activeAbilities = new List<AbilityData>();
    private AbilityData currentSelectedAbility;


    #endregion

    #region Public Getters & Setters

    public void SetQueuedAbility(AbilityData abilityData)
    {
        //queuedAbilityData = abilityData;
    }
    //public void CancelAbility() => queuedAbilityData = null ;
    //public bool HasQueeuedAbility() => queuedAbilityData != null ;

    #endregion


    private void Awake()
    {
        Instance = this;    
        if (cam == null) cam = Camera.main;
    }

    private void OnEnable()
    {
        if (inputHandler != null)
        {
           inputHandler.ClickToMoveInstatiated += OnCombatClick;
        }
        TurnManager.OnTurnChanged += UpdateCurrentFighter;
    }

    private void OnDisable()
    {
        if (inputHandler != null)
        {
            inputHandler.ClickToMoveInstatiated -= OnCombatClick;
        }

        TurnManager.OnTurnChanged -= UpdateCurrentFighter;
    }

    #region Methods

    private bool isTargetValid(HeroActor target)
    {




        return false; //For now
    }

    private void OnCombatClick()
    {
        if(currentSelectedAbility != null) return;
        if(currentActiveHero == null) return;
        if(cam == null || Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(new Vector3(mousePos.x,mousePos.y,0f));

        if(Physics.Raycast(ray, out RaycastHit hit,100f,enemyMask))
        {
          // if(hit.collider.TryGetComponent)
        }
    }

    private void UpdateCurrentFighter(HeroActor activeHero)
    {
        currentActiveHero = activeHero;
        activeAbilities = currentActiveHero.GetHeroData().GetHeroAbilities();
        currentSelectedAbility = null;
    }

    #endregion
}
