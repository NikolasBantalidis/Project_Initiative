using UnityEngine;


[CreateAssetMenu(fileName = "New Priest",menuName = "Scriptable Objects/Heroes/Priest")]
public class PriestData : HeroData
{
    [Header("Priest Variables")]
    #region Private Variables
    [SerializeField] private float healAmount;
    [SerializeField] private float bonusHealingMultiplier;



    #endregion


    #region Public Getters

    public float GetHealAmount() => healAmount;

    #endregion
}
