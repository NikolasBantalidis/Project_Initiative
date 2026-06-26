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
    private int consecutiveMisses = 0;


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
        if (targetActor == currentActiveHero && !(currentSelectedAbility is HealingAbilityData)) return;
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
        if (distanceToTarget > currentSelectedAbility.GetAbilityRange()) return;
        
        HealthManager targetHealth = targetActor.GetMyHealth();

        if (targetHealth != null)
        {
            if (currentSelectedAbility is DamageAbilityData damageAbility)
            {
                int targetAC = targetActor.GetHeroData().GetArmourClass();
                int d20Roll = Random.Range(1, 21);
                int attackerBonus = currentActiveHero.GetHeroData().GetAttackBonus();
                int pityBonus = currentActiveHero.GetConsecutiveMisses() * 3;
                int totalHitScore = d20Roll + attackerBonus + pityBonus;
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
                    currentActiveHero.ResetMisses();
                    float critDamage = baseDamage * 2;
                    string damageString = $"was hit for <color=#FFA500>{critDamage} damage</color> by";
                    CombatChatManagerScript.Instance.AddCombatLog(currentActiveHero.GetOwnerID(), currentActiveHero.GetHeroData().GetHeroName(),targetActor.GetOwnerID(), targetActor.GetHeroData().GetHeroName(), damageString);
                    targetHealth.TakeDamage(critDamage, damageAbility.GetDamageType());
                    int generatedAP = damageAbility.GetAPGeneratedOnHit();
                    if (generatedAP > 0)
                    {
                        currentActiveHero.GainActionPoints(generatedAP);
                    }
                }
                else if (totalHitScore >= targetAC)
                {
                    currentActiveHero.ResetMisses();
                    string damageString = $"was hit for <color=#FFA500>{baseDamage} damage</color> by";
                    CombatChatManagerScript.Instance.AddCombatLog(currentActiveHero.GetOwnerID(), currentActiveHero.GetHeroData().GetHeroName(), targetActor.GetOwnerID(), targetActor.GetHeroData().GetHeroName(), damageString);

                    if (targetActor.GetHeroAnimatorManager() != null) targetActor.GetHeroAnimatorManager().PlayTakeDamage();
                    targetHealth.TakeDamage(baseDamage, damageAbility.GetDamageType());

                    if (targetActor.GetHeroAnimatorManager() != null) targetActor.GetHeroAnimatorManager().PlayTakeDamage();
                    int generatedAP = damageAbility.GetAPGeneratedOnHit();
                    if (generatedAP > 0)
                    {
                        currentActiveHero.GainActionPoints(generatedAP);        
                    }
                }
                else
                {
                    currentActiveHero.AddMiss();
                    CombatChatManagerScript.Instance.AddCombatLog(currentActiveHero.GetOwnerID(), currentActiveHero.GetHeroData().GetHeroName(), targetActor.GetOwnerID(), targetActor.GetHeroData().GetHeroName(), "completly missed");
                    if (targetActor.GetHeroAnimatorManager() != null) targetActor.GetHeroAnimatorManager().PlayDodge();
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

                string healString = $"was automatically healed for <color=#00FF00>{finalHeal} HP</color> by";
                CombatChatManagerScript.Instance.AddCombatLog(currentActiveHero.GetOwnerID(),currentActiveHero.GetHeroData().GetHeroName(),targetActor.GetOwnerID(),targetActor.GetHeroData().GetHeroName(), healString);
            }
            }
        Invoke(nameof(ClearAbility), 0.1f);
    }

    #endregion
}
