using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    private bool hasAttackedThisTurn = false;
    private GameObject currentSpawnedVisualizer;

    private float lastAbilitySelectTime = 0f;
    private InputAction mouseMoveAction;

    #endregion



    private void Awake()
    {
        Instance = this;    
        if (cam == null) cam = Camera.main;

        mouseMoveAction = new InputAction(type: InputActionType.PassThrough, binding: "<Pointer>/position");
        mouseMoveAction.performed += OnMouseMoved;
    }

    private void OnEnable()
    {
        
        TurnManager.OnTurnChanged += UpdateCurrentFighter;
        mouseMoveAction.Enable();
    }

    private void OnDisable()
    {
       
        TurnManager.OnTurnChanged -= UpdateCurrentFighter;
        mouseMoveAction.Disable();
    }

    // This method is called when the mouse is moved. It updates the rotation of the current active hero to face the mouse position and adjusts the range visualizer if an AOE ability is selected.
    private void OnMouseMoved(InputAction.CallbackContext context)
    {
        if (currentSelectedAbility != null)
        {
            if (cam == null || currentActiveHero == null) return;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = cam.ScreenPointToRay(new Vector3(mousePos.x, mousePos.y, 0f));

            Plane groundPlane = new Plane(Vector3.up, currentActiveHero.transform.position);

            if (groundPlane.Raycast(ray, out float enterDistance))
            {
                Vector3 hitPoint = ray.GetPoint(enterDistance);
                Vector3 lookDirection = hitPoint - currentActiveHero.transform.position;
                lookDirection.y = 0;

                if (lookDirection != Vector3.zero)
                {
                    Quaternion targetRot = Quaternion.LookRotation(lookDirection);
                    currentActiveHero.transform.rotation = Quaternion.Slerp(currentActiveHero.transform.rotation, targetRot, Time.deltaTime * 15f);
                    if (currentSelectedAbility.GetTargetType() == TargetType.AOE && RangeVisualizer.Instance != null)
                    {
                        RangeVisualizer.Instance.transform.position = currentActiveHero.transform.position;
                        float targetYAngle = targetRot.eulerAngles.y;
                        RangeVisualizer.Instance.transform.rotation = Quaternion.Euler(0f, targetYAngle, 0f);
                    }
                }
            }
        }
    }

    #region Methods

    // This method is called when an ability is selected. It checks if the ability can be selected, updates the current selected ability, and shows the range visualizer if applicable.
    public void SelectAbility(int index)
    {
        if (Time.time - lastAbilitySelectTime < 0.2f) return;
        lastAbilitySelectTime = Time.time;
        if (hasAttackedThisTurn)
        {
            Debug.Log("Hero already attacked!");
            return;
        }
        if (index >= 0 && index < activeAbilities.Count)
        {
            AbilityData clickedAbility = activeAbilities[index];
            lastAbilitySelectTime = Time.time;
            if (currentSelectedAbility == clickedAbility)
            {
                ClearAbility();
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
                    RangeVisualizer.Instance.ShowRange(currentActiveHero.transform.position, currentSelectedAbility.GetAbilityRange(), currentSelectedAbility.GetCustomRangeSprite());

                    if (currentSelectedAbility.GetTargetType() == TargetType.AOE)
                    {
                        RangeVisualizer.Instance.transform.position = currentActiveHero.transform.position;
                        float heroYAngle = currentActiveHero.transform.eulerAngles.y;
                        RangeVisualizer.Instance.transform.rotation = Quaternion.Euler(0f, heroYAngle, 0f);
                    }
                    RangeVisualizer.Instance.ShowRange(currentActiveHero.transform.position, currentSelectedAbility.GetAbilityRange(), currentSelectedAbility.GetCustomRangeSprite());
                }
            }

            }
        }
    public bool HasQueuedAbility()
    {
        return currentSelectedAbility != null;
    }

    // This method clears the currently selected ability, resets the loading state of the hero's animator, and hides the range visualizer.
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
            RangeVisualizer.Instance.transform.rotation = Quaternion.identity;

        }
    }


    // This method handles the combat click event, checking if an ability is selected and if the click hits a valid target.
    private void OnCombatClick()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (Time.time - lastAbilitySelectTime < 0.2f) return;
        if (currentSelectedAbility == null)  return; 
        if (currentActiveHero == null) return;
        if (cam == null)
        {
            Debug.LogError("CRITICAL: Camera is not assigned in CombatHandler!");
            return;
        }
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(new Vector3(mousePos.x,mousePos.y,0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            HeroActor targetActor = null;
            if (hit.collider != null)
            {
                targetActor = HeroRegistry.GetHeroFromCollider(hit.collider);
            }

        Plane groundPlane = new Plane(Vector3.up, currentActiveHero.transform.position);
            Vector3 targetPos = currentActiveHero.transform.position;
            if (groundPlane.Raycast(ray, out float enterDistance))
            {
                targetPos = ray.GetPoint(enterDistance);
            }
            if (currentSelectedAbility.GetTargetType() == TargetType.AOE)
            {
                ExecuteAbility(targetActor, targetPos);
            }
            else
            {
                if (targetActor != null)
                {
                    ExecuteAbility(targetActor, targetPos);
                }
                else
                {
                    ClearAbility();
                }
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
    private void ExecuteAbility(HeroActor targetActor, Vector3 targetPos)
    {
        int cost = currentSelectedAbility.GetActionPointCost();

        if (!currentActiveHero.HasEnoughAP(cost))
        {
            ClearAbility();
            return;
        }

        AbilityData abilityToExecute = currentSelectedAbility;
        ClearAbility();

        if (targetActor != null)
        {
        bool isAlly = (currentActiveHero.GetOwnerID() == targetActor.GetOwnerID());
        TargetAligment allowedTargets = abilityToExecute.GetAllowedTargets();
              if (allowedTargets == TargetAligment.Enemy && isAlly) return;
            if (allowedTargets == TargetAligment.Ally && !isAlly) return;
            if (targetActor == currentActiveHero && allowedTargets == TargetAligment.Enemy) return;
        }
        float distanceToTarget = Vector3.Distance(currentActiveHero.transform.position, targetPos);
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

        abilityToExecute.ExecuteAbility(currentActiveHero, targetActor, targetPos);
    }

    #endregion
}
