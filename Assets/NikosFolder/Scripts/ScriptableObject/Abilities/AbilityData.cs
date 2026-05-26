using UnityEngine;
using UnityEngine.UI;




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
    [SerializeField] private Sprite abilityIcon;
    [SerializeField] private float abilityRange;
    [SerializeField] private TargetAligment allowedTargets;
    [SerializeField] private int resourceCost;
    #endregion

    #region Public Getters
    public string GetAbilityName() => abilityName;
    public string GetAbilityDescription() => abilityDescription;
    public float GetAbilityRange() => abilityRange;
    public TargetAligment GetAllowedTargets() => allowedTargets;
    public Sprite GetAbilityIcon() => abilityIcon;
    public int GetResourceCost() => resourceCost;
    #endregion
}
