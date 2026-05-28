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
            Debug.Log("Not enough AP!");
            ClearAbility();
            return;
        }
        currentActiveHero.SpendActionPoints(cost);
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
        HealthManager targetHealth = targetActor.GetMyHealth();

        if (targetHealth != null)
        {
            if (currentSelectedAbility is DamageAbilityData damageAbility)
            {
                int targetAC = targetActor.GetHeroData().GetArmourClass();
                int d20Roll = Random.Range(1, 21);
                int attackerBonus = currentActiveHero.GetHeroData().GetAttackBonus();//Here i will add for specific ability or something
                int totalHitScore = d20Roll + attackerBonus;
                float baseDamage = damageAbility.GetDamageAmount();

                float targetResistance = 0f;
                if (damageAbility.GetDamageType() == AbilityDamageType.Physical)
                {
                    targetResistance = targetActor.GetHeroData().GetPhysicalResistance();
                }
                else if (damageAbility.GetDamageType() == AbilityDamageType.Magical)
                {
                    targetResistance = targetActor.GetHeroData().GetMagicalResistance();
                }

                if (d20Roll == 20)
                {
                    float critDamage = baseDamage * 2;
                    string damageString = $"was hit for <color=#FFA500>{critDamage} damage</color> by";
                    CombatChatManagerScript.Instance.AddCombatLog(currentActiveHero.GetOwnerID(), currentActiveHero.GetHeroData().GetHeroName(),targetActor.GetOwnerID(), targetActor.GetHeroData().GetHeroName(), damageString);
                    targetHealth.TakeDamage(critDamage, damageAbility.GetDamageType());
                    int generatedAP = damageAbility.GetAPGeneratedOnHit();
                    if (generatedAP > 0)
                    {
                        currentActiveHero.GainActionPoints(generatedAP);
                        Debug.Log($"{currentActiveHero.GetHeroData().GetHeroName()} gained {generatedAP} AP from attacking!");
                    }
                }
                else if (totalHitScore >= targetAC)
                {
                    string damageString = $"was hit for <color=#FFA500>{baseDamage} damage</color> by";
                    CombatChatManagerScript.Instance.AddCombatLog(currentActiveHero.GetOwnerID(), currentActiveHero.GetHeroData().GetHeroName(), targetActor.GetOwnerID(), targetActor.GetHeroData().GetHeroName(), damageString);
                    targetHealth.TakeDamage(baseDamage, damageAbility.GetDamageType());
                    int generatedAP = damageAbility.GetAPGeneratedOnHit();
                    if (generatedAP > 0)
                    {
                        currentActiveHero.GainActionPoints(generatedAP);
                        Debug.Log($"{currentActiveHero.GetHeroData().GetHeroName()} gained {generatedAP} AP from attacking!");
                    }
                }
                else
                {
                    CombatChatManagerScript.Instance.AddCombatLog(currentActiveHero.GetOwnerID(), currentActiveHero.GetHeroData().GetHeroName(), targetActor.GetOwnerID(), targetActor.GetHeroData().GetHeroName(), "completly missed");
                }
            }
            else if (currentSelectedAbility is HealingAbilityData healAbility)
            {
                int healRoll = Random.Range(healAbility.GetMinHeal(), healAbility.GetMaxHeal() + 1);
                float finalHeal = healRoll;
                if (currentActiveHero.GetHeroData() is PriestData priest)
                {
                    finalHeal *= priest.GetHealingPowerMultiplier();
                }
                        targetHealth.HealPlayerAmount(finalHeal);

                string healString = $"was automatically healed for <color=#00FF00>{finalHeal} HP</color> by";CombatChatManagerScript.Instance.AddCombatLog(currentActiveHero.GetOwnerID(),currentActiveHero.GetHeroData().GetHeroName(),targetActor.GetOwnerID(),targetActor.GetHeroData().GetHeroName(), healString);
            }
            }
        Invoke(nameof(ClearAbility), 0.1f);
    }

    #endregion
}
