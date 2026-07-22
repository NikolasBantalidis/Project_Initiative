using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum AbilityAnimationType { Attack, Spell, Ultimate, Heal }

[CreateAssetMenu(fileName = "New Master Ability", menuName = "Scriptable Objects/Abilities/Master Ability")]
public  class AbilityData : ScriptableObject
{
    #region Private Variables
    [SerializeField] private string abilityName;
    [SerializeField] private string abilityDescription;
    [SerializeField] private Sprite abilityIcon;
    [SerializeField] private float abilityRange;
    [SerializeField] private TargetAligment allowedTargets;
    [SerializeField] private TargetType targetType;
    [SerializeField] private int actionPointCost;
    [SerializeField] private bool isRangedAbility;
    [SerializeField] private Sprite customRangeSprite;
    [SerializeField] private AbilityAnimationType animationType = AbilityAnimationType.Attack;
    [SerializeField] private List<AbilityEffect> abilityEffects = new List<AbilityEffect>();
    [SerializeField] private int animationIndex = 0;
    #endregion

    #region Public Getters
    public string GetAbilityName() => abilityName;
    public string GetAbilityDescription() => abilityDescription;
    public float GetAbilityRange() => abilityRange;
    public TargetAligment GetAllowedTargets() => allowedTargets;
    public Sprite GetAbilityIcon() => abilityIcon;
    public TargetType GetTargetType() => targetType;
    public int GetActionPointCost() => actionPointCost;
    public bool GetIsRangedAbility() => isRangedAbility;
    public Sprite GetCustomRangeSprite() => customRangeSprite;
    #endregion

    public void ExecuteAbility(HeroActor caster, HeroActor target, Vector3 targetPosition)
    {
        foreach (AbilityEffect effect in abilityEffects)
        {
            if (effect is HealingAbilityData healEffect)
            {
                HealthManager targetHealth = target != null ? target.GetMyHealth() : null;
                if (targetHealth != null)
                {
                    bool isTargetDead = targetHealth.GetCurrentHealth() <= 0;          
                    if (healEffect.GetCanRevive() && !isTargetDead)
                    {
                        Debug.LogWarning("Target is alive. Cannot cast Revive.");
                        return; 
                    }
                }
            }
        }
        int cost = GetActionPointCost();
        caster.SpendActionPoints(cost);
        if (caster.GetHeroAnimatorManager() != null)
        {
            caster.GetHeroAnimatorManager().SetLoading(false, animationIndex);
            caster.GetHeroAnimatorManager().PlayAttack(animationIndex);
        }

        foreach (AbilityEffect effect in abilityEffects)
        {
            if (effect != null)
            {
                effect.ApplyEffect(caster, target, targetPosition);
            }
        }
    }
}

