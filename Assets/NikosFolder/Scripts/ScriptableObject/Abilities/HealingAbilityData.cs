using UnityEngine;

[CreateAssetMenu(fileName = "New Healing Effect", menuName = "Scriptable Objects/Effects/Heal Effect")]
public class HealingAbilityData : AbilityEffect
{
    #region Private Variables
    [SerializeField] private int minHeal = 1;
    [SerializeField] private int maxHeal = 12;
    [SerializeField] private bool canRevive = false;
    #endregion

    public override void ApplyEffect(HeroActor caster, HeroActor target)
    {
        HealthManager targetHealth = target.GetMyHealth();
        if (targetHealth != null)
        {
            bool isTargetDead = targetHealth.GetCurrentHealth() <= 0;
            if (isTargetDead && !canRevive) return;

            int healRoll = Random.Range(minHeal, maxHeal + 1);
            float finalHeal = healRoll;

            if (caster.GetHeroData() is PriestData priest)
            {
                finalHeal = finalHeal * priest.GetHealingPowerMultiplier();
            }

            if (isTargetDead && canRevive)
            {
                targetHealth.RevivePlayerAmount(finalHeal);
                CombatChatManagerScript.Instance.AddCombatLog(target.GetOwnerID(), target.GetHeroData().GetHeroName(), caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), $"was <color=#00FFFF>revived for {finalHeal} HP</color> by");
            }
            else
            {
                targetHealth.HealPlayerAmount(finalHeal);
                string healString = $"was automatically healed for <color=#00FF00>{finalHeal} HP</color> by";
                CombatChatManagerScript.Instance.AddCombatLog(target.GetOwnerID(), target.GetHeroData().GetHeroName(), caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), healString);
            }
        }
    }
}
