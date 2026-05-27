using UnityEngine;


[CreateAssetMenu(fileName = "New Healing Ability", menuName = "Scriptable Objects/Abilities/Heal Ability")]
public class HealingAbilityData : AbilityData
{
    #region Private Variables
    [SerializeField] private int minHeal = 1;
    [SerializeField] private int maxHeal = 12;
    #endregion

    #region Public Getters
    public int GetMinHeal() => minHeal;
    public int GetMaxHeal() => maxHeal;
    #endregion
}
