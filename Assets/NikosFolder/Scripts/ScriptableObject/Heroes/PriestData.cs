using UnityEngine;


[CreateAssetMenu(fileName = "New Priest",menuName = "Scriptable Objects/Heroes/Priest")]
public class PriestData : HeroData
{
    [Header("Priest Variables")]
    #region Private Variables
    [SerializeField] private int maxDevotionCounters = 10;  //Per turn for now 
    [SerializeField] private int devotionRegeneration = 1; //regeneration per turn
    [SerializeField] private float healingPowerMultiplier = 1.0f; //multiplying healing



    #endregion


    #region Public Getters

    public int GetMaxDevotionCounters() => maxDevotionCounters;
    public int GetDevotionRegeneration() => devotionRegeneration;
    public float GetHealingPowerMultiplier() => healingPowerMultiplier;

    #endregion
}
