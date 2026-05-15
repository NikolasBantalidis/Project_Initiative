using UnityEngine;

public class CombatHandler : MonoBehaviour
{
    #region Private Variables

    [SerializeField] private HeroActor thisActor;
    [SerializeField] private LayerMask obstacleLayerMask;
    private AbilityData queuedAbilityData = null;


    #endregion

    #region Public Getters & Setters



    public void SetQueuedAbility(AbilityData abilityData)
    {
        queuedAbilityData = abilityData;
    }
    public void CancelAbility() => queuedAbilityData = null ;
    public bool HasQueeuedAbility() => queuedAbilityData != null ;

    #endregion

    #region Methods

    private bool isTargetValid(HeroActor target)
    {




        return false; //For now
    }





    #endregion
}
