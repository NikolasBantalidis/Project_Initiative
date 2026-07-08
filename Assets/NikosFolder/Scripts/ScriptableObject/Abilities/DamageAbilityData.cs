
using UnityEngine;

[CreateAssetMenu(fileName = "New Damage Effect", menuName = "Scriptable Objects/Effects/Damage Effect")]
public class DamageAbilityData : AbilityEffect
{
    [SerializeField] private int minDamage = 1;
    [SerializeField] private int maxDamage = 10;
    [SerializeField] private AbilityDamageType damageType;
    [SerializeField] private int apGeneratedOnHit = 0;

    public override void ApplyEffect(HeroActor caster, HeroActor target)
    {
        HealthManager targetHealth = target.GetMyHealth();
        if (targetHealth == null) return;

        int targetAC = target.GetHeroData().GetArmourClass();
        int d20Roll = Random.Range(1, 21);
        int attackerBonus = caster.GetHeroData().GetAttackBonus();

        int pityBonus = caster.GetConsecutiveMisses() * 3;
        int totalHitScore = d20Roll + attackerBonus + pityBonus;
        int damageRoll = Random.Range(minDamage, maxDamage + 1);
        float finalDamage = damageRoll;

        if (d20Roll == 20)
        {
            caster.ResetMisses();
            float critDamage = finalDamage * 2f;
            targetHealth.TakeDamage(critDamage, damageType);
            if (targetHealth.GetCurrentHealth() > 0)
            {
                if (target.GetHeroAnimatorManager() != null) target.GetHeroAnimatorManager().PlayTakeDamage();
            }
            if (apGeneratedOnHit > 0) caster.GainActionPoints(apGeneratedOnHit);

            string log = $"critically hit for <color=#FFA500>{critDamage} damage</color>";
            CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), target.GetOwnerID(), target.GetHeroData().GetHeroName(), log);
        }
        else if (totalHitScore >= targetAC)
        {
            caster.ResetMisses();
            targetHealth.TakeDamage(finalDamage, damageType);
            if (targetHealth.GetCurrentHealth() > 0)
            {
                if (target.GetHeroAnimatorManager() != null) target.GetHeroAnimatorManager().PlayTakeDamage();
            }
            if (apGeneratedOnHit > 0) caster.GainActionPoints(apGeneratedOnHit);
            string log = $"hit for <color=#FFA500>{finalDamage} damage</color>";
            CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), target.GetOwnerID(), target.GetHeroData().GetHeroName(), log);
        }
        else
        {
            caster.AddMiss();
            CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), target.GetOwnerID(), target.GetHeroData().GetHeroName(), "completely missed");
            if (target.GetHeroAnimatorManager() != null) target.GetHeroAnimatorManager().PlayDodge();
        }
    }
}
