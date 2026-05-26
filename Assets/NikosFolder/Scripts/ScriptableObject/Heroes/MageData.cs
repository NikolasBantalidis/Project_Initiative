using UnityEngine;

[CreateAssetMenu(fileName = "New Mage", menuName = "Scriptable Objects/Heroes/Mage")]
public class MageData : HeroData
{
    [Header("Mage Variables")]
    #region Private Variables

    [SerializeField] private float magicalDamageTypeAmount;





    #endregion

    #region Public Getters

    public float GetMagicalDamageTypeAmount() => magicalDamageTypeAmount;

    #endregion
}
