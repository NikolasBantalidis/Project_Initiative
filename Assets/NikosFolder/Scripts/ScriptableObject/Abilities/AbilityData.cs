using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Master Ability", menuName = "Scriptable Objects/Abilities/Master Ability")]
public  class AbilityData : ScriptableObject
{
    #region Private Variables
    [SerializeField] private string abilityName;
    [SerializeField] private string abilityDescription;
    [SerializeField] private Sprite abilityIcon;
    [SerializeField] private float abilityRange;
    [SerializeField] private TargetAligment allowedTargets;
    [SerializeField] private int actionPointCost;
    [SerializeField] private bool isRangedAbility;
    [SerializeField] private Sprite customRangeSprite;
    [SerializeField] private List<AbilityEffect> abilityEffects = new List<AbilityEffect>();
    #endregion

    #region Public Getters
    public string GetAbilityName() => abilityName;
    public string GetAbilityDescription() => abilityDescription;
    public float GetAbilityRange() => abilityRange;
    public TargetAligment GetAllowedTargets() => allowedTargets;
    public Sprite GetAbilityIcon() => abilityIcon;
    public int GetActionPointCost() => actionPointCost;
    public bool GetIsRangedAbility() => isRangedAbility;
    public Sprite GetCustomRangeSprite() => customRangeSprite;
    #endregion

    public void ExecuteAbility(HeroActor caster, HeroActor target)
    {
        foreach (AbilityEffect effect in abilityEffects)
        {
            if (effect != null)
            {
                effect.ApplyEffect(caster, target);
            }
        }
    }
}
