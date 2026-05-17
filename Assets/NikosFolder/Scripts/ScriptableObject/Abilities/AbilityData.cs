using UnityEngine;
using UnityEngine.UI;



public enum AbilityType  //If the ability is related to damage dealing , healing , or utility based like taunt
{
    Damage,
    Heal,
    Utility
}
public enum AbilityDamageType //What type of damage does the ability have
{
    Magical,
    Physical,
    None
}

public enum TargetType // How many targets does the ability effect
{
    Single,
    Multiple,
    AOE
}

public enum TargetAligment
{
    Enemy,
    Ally
}

[CreateAssetMenu(fileName = "AbilityData", menuName = "Scriptable Objects/AbilityData")]
public class AbilityData : ScriptableObject
{
    #region Private Variables
    [SerializeField] private string abilityName;
    [SerializeField] private string abilityDescription;
    [SerializeField] private AbilityType abilityType;
    [SerializeField] private TargetType targetType;
    [SerializeField] private TargetAligment allowedTargets;
    [SerializeField] private AbilityDamageType damageType;
    [SerializeField] private float abilityDamageNumber; //For priests healing it will be -abilityDamabe propably
    [SerializeField] private float abilityRange;
    [SerializeField] private float aoeRadius;
    [SerializeField] private Sprite abilityIcon;
    #endregion

    #region Public Getters
    public string GetAbilityName() => abilityName;
    public string GetAbilityDescription() => abilityDescription;
    public AbilityType GetAbilityType() => abilityType;
    public TargetType GetTargetType() => targetType;
    public AbilityDamageType GetDamageType() => damageType;
    public float GetAbilityDamageNumber() => abilityDamageNumber;
    public float GetAbilityRange() => abilityRange;
    public TargetAligment GetAllowedTargets() => allowedTargets;
    public float GetAoeRadius() => aoeRadius;
    public Sprite GetAbilityIcon() => abilityIcon;
    #endregion
}
