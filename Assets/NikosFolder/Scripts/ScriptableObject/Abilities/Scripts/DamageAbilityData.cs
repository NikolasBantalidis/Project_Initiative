
using UnityEngine;
using System;
using System.Collections;

[CreateAssetMenu(fileName = "New Damage Effect", menuName = "Scriptable Objects/Effects/Damage Effect")]
public class DamageAbilityData : AbilityEffect
{
    [SerializeField] private int minDamage = 1;
    [SerializeField] private int maxDamage = 10;
    [SerializeField] private AbilityDamageType damageType;
    [SerializeField] private int apGeneratedOnHit = 0;

    [SerializeField] private AbilityVfxData vfxData;
    [SerializeField] private bool playCastingVfxOnTarget = false;
    [SerializeField] private Vector3 targetVfxOffset = new Vector3(0, 0.5f, 0);
    [SerializeField] private float preCastVfxDelay = 0f;

    // Applies the damage effect to the target, considering hit/miss mechanics and critical hits.
    public override void ApplyEffect(HeroActor caster, HeroActor target, Vector3 targetPosition)
    {
        HealthManager targetHealth = target.GetMyHealth();
        if (targetHealth == null) return;

        int targetAC = target.GetHeroData().GetArmourClass();
        int d20Roll = UnityEngine.Random.Range(1, 21);
        int attackerBonus = caster.GetHeroData().GetAttackBonus();

        int pityBonus = caster.GetConsecutiveMisses() * 3;
        int totalHitScore = d20Roll + attackerBonus + pityBonus;
        int damageRoll = UnityEngine.Random.Range(minDamage, maxDamage + 1);
        float finalDamage = damageRoll;

        if (d20Roll == 20)
        {
            caster.ResetMisses();
            float critDamage = finalDamage * 2f;
            Action critPayload = () => {
                targetHealth.TakeDamage(critDamage, damageType);
                if (targetHealth.GetCurrentHealth() > 0 && target.GetHeroAnimatorManager() != null) target.GetHeroAnimatorManager().PlayTakeDamage();
                if (apGeneratedOnHit > 0) caster.GainActionPoints(apGeneratedOnHit);
                string log = $"critically hit for <color=#FFA500>{critDamage} damage</color>";
                CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), target.GetOwnerID(), target.GetHeroData().GetHeroName(), log);
            };
            CombatHandler.Instance.StartCoroutine(LaunchSequence(caster, target.transform.position, vfxData.GetImpactVfxPrefab(), critPayload));
        }
        else if (totalHitScore >= targetAC)
        {
            caster.ResetMisses();
            Action hitPayload = () => {

                targetHealth.TakeDamage(finalDamage, damageType);
                if (targetHealth.GetCurrentHealth() > 0 && target.GetHeroAnimatorManager() != null) target.GetHeroAnimatorManager().PlayTakeDamage();
                if (apGeneratedOnHit > 0) caster.GainActionPoints(apGeneratedOnHit);
                string log = $"hit for <color=#FFA500>{finalDamage} damage</color>";
                CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), target.GetOwnerID(), target.GetHeroData().GetHeroName(), log);
            };
            CombatHandler.Instance.StartCoroutine(LaunchSequence(caster, target.transform.position, vfxData.GetImpactVfxPrefab(), hitPayload));
        }
        else
        {
            caster.AddMiss();
            Action missPayload = () => {
                CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), target.GetOwnerID(), target.GetHeroData().GetHeroName(), "completely missed");
                if (target.GetHeroAnimatorManager() != null) target.GetHeroAnimatorManager().PlayDodge();
            };
            CombatHandler.Instance.StartCoroutine(LaunchSequence(caster, target.transform.position, vfxData.GetMissVfxPrefab(), missPayload));
        }
    }

    // Launches a projectile from the caster to the target, and executes the payload upon impact.
    private IEnumerator LaunchSequence(HeroActor caster, Vector3 endPos, GameObject impactVFX, Action payload)
    {
        Transform castPoint = caster.GetHandCastPoint();
        if (preCastVfxDelay > 0f)
        {
            yield return new WaitForSeconds(preCastVfxDelay);
        }
        if (vfxData.GetCastingVfx() != null)
        {
            if (playCastingVfxOnTarget)
            {
                Instantiate(vfxData.GetCastingVfx(), endPos + targetVfxOffset, Quaternion.identity);
            }
            else
            {

                if (impactVFX != null) Instantiate(impactVFX, endPos + targetVfxOffset, Quaternion.identity);
            }
        }
        float remainingCastDelay = Mathf.Max(0f, vfxData.GetCastDelay() - preCastVfxDelay);
        if (remainingCastDelay > 0f)
        {
            yield return new WaitForSeconds(remainingCastDelay);
        }
        UniversalProjectile prefabToSpawn = vfxData.GetProjectilePreafab();
        if (prefabToSpawn != null)
        {
            UniversalProjectile projScript = Instantiate(prefabToSpawn);
            projScript.Fire(castPoint.position, endPos, vfxData.GetProjectileSpeed(), impactVFX, payload);
        }
        else
        {
            yield return new WaitForSeconds(vfxData.GetImpactDelay());
            if (impactVFX != null) Instantiate(impactVFX, endPos + new Vector3(0, 0.5f, 0), Quaternion.identity);
            payload.Invoke();
        }
    }
}
