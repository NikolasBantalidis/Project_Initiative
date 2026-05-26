using UnityEngine;


[CreateAssetMenu(fileName = "New Fighter", menuName = "Scriptable Objects/Heroes/Fighter")]
public class FighterData : HeroData
{
    [Header("Fighter Variables")]
    #region Private Variables

    [SerializeField] private float physicalDamageTypeAmount;

    #endregion

    #region Public Getters

    public float GetPhysicalDamageTypeAmount() => physicalDamageTypeAmount;

    #endregion

}
