using UnityEngine;


[CreateAssetMenu(fileName = "New Fighter", menuName = "Scriptable Objects/Heroes/Fighter")]
public class FighterData : HeroData
{
    [Header("Fighter Variables")]
    #region Private Variables

    [SerializeField] private int maxFury = 10;
    //[SerializeField] private int furyGainedOnHit = 1;

    #endregion

    #region Public Getters

    public int GetMaxFury()=> maxFury;
   // public int GetFuryGainedOnHit() => furyGainedOnHit;

    #endregion

}
