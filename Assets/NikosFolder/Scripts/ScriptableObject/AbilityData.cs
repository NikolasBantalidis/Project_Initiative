using UnityEngine;

enum AbilityDamageType
{
    Magical,
    Physical,
    None
}

enum TargetType
{
    Single,
    Multiple,
    AOE
}
[CreateAssetMenu(fileName = "AbilityData", menuName = "Scriptable Objects/AbilityData")]
public class AbilityData : ScriptableObject
{
    [SerializeField] private string abilityName;
    [SerializeField] private string abilityDescription;
    [SerializeField] private AbilityDamageType damageType;
    [SerializeField] private float abilityDamage; //For priests healing it will be -abilityDamabe propably
    [SerializeField] private TargetType targetType;

}
