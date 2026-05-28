using UnityEngine;

[CreateAssetMenu(fileName = "New Damage Ability", menuName = "Scriptable Objects/Abilities/Damage Ability")]
public class DamageAbilityData : AbilityData
{
    [SerializeField] private float damageAmount;
    [SerializeField] private AbilityDamageType damageType;
    [SerializeField] private TargetType targetType; // Single, AOE, etc.
    [SerializeField] private float aoeRadius;
    [SerializeField] private int maxTargets;
    [SerializeField] private int apGeneratedOnHit = 0;

    public float GetDamageAmount() => damageAmount;
    public AbilityDamageType GetDamageType() => damageType;
    public TargetType GetTargetType() => targetType;
    public float GetAoeRadius() => aoeRadius;
    public int GetMaxTargets() => maxTargets;
    public int GetAPGeneratedOnHit() => apGeneratedOnHit;
}
