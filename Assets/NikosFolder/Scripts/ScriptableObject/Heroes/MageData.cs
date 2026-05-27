using UnityEngine;

[CreateAssetMenu(fileName = "New Mage", menuName = "Scriptable Objects/Heroes/Mage")]
public class MageData : HeroData
{
    [Header("Mage Variables")]
    #region Private Variables
    [SerializeField] private int maxManaAvaiable = 8;
    [SerializeField] private int manaRegeneration = 2;

   // [SerializeField] private float 

    #endregion

    #region Public Getters

    public int GetMaxManaAvaiable() => maxManaAvaiable;
    public int GetManaRegeneration() => manaRegeneration;


    #endregion

}
