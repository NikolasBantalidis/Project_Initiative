using UnityEngine;

[CreateAssetMenu(fileName = "New Damage Ability", menuName = "Scriptable Objects/Abilities/Damage Ability")]
public class DamageAbilityData : AbilityData
{
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private AbilityDamageType damageType;
    [SerializeField] private int apGeneratedOnHit = 0;

    public override void ExecuteAbilityEffect(HeroActor caster, HeroActor target)
    {
        HealthManager targetHealth = target.GetMyHealth();
        if (targetHealth == null) return;

        int targetAC = target.GetHeroData().GetArmourClass();
        int d20Roll = Random.Range(1, 21);
        int totalHitScore = d20Roll + caster.GetHeroData().GetAttackBonus();

        if (d20Roll == 20)
        {
            float critDamage = baseDamage * 2f;
            targetHealth.TakeDamage(critDamage, damageType);
            if (apGeneratedOnHit > 0) caster.GainActionPoints(apGeneratedOnHit);

            string log = $"critically hit for <color=#FFA500>{critDamage} damage</color>";
            CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), target.GetOwnerID(), target.GetHeroData().GetHeroName(), log);
        }
        else if (totalHitScore >= targetAC)
        {
            targetHealth.TakeDamage(baseDamage, damageType);
            if (apGeneratedOnHit > 0) caster.GainActionPoints(apGeneratedOnHit);
        }
        else
        {
            CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), target.GetOwnerID(), target.GetHeroData().GetHeroName(), "completely missed");
        }
    }
}
