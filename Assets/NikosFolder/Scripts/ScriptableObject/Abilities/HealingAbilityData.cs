using UnityEngine;


[CreateAssetMenu(fileName = "New Healing Ability", menuName = "Scriptable Objects/Abilities/Heal Ability")]
public class HealingAbilityData : AbilityData
{
    #region Private Variables
    [SerializeField] private int minHeal = 1;
    [SerializeField] private int maxHeal = 12;
    #endregion

    public override void ExecuteAbilityEffect(HeroActor caster, HeroActor target)
    {
        HealthManager targetHealth = target.GetMyHealth();

        if (targetHealth != null)
        {
            int healRoll = Random.Range(minHeal, maxHeal + 1);
            float finalHeal = healRoll;

            // Check if the caster is a Priest to apply their specific bonus!
            if (caster.GetHeroData() is PriestData priest)
            {
                finalHeal = finalHeal * priest.GetHealingPowerMultiplier();
            }

            targetHealth.HealPlayerAmount(finalHeal);

            string healString = $"was automatically healed for <color=#00FF00>{finalHeal} HP</color> by";

            CombatChatManagerScript.Instance.AddCombatLog( target.GetOwnerID(),target.GetHeroData().GetHeroName() ,caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), healString );
        }
    }
}
