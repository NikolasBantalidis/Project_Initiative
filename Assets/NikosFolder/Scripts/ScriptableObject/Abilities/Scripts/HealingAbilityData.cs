using UnityEngine;
using System;
using System.Collections;

[CreateAssetMenu(fileName = "New Healing Effect", menuName = "Scriptable Objects/Effects/Heal Effect")]
public class HealingAbilityData : AbilityEffect
{
    #region Private Variables
    [SerializeField] private int minHeal = 1;
    [SerializeField] private int maxHeal = 12;
    [SerializeField] private bool canRevive = false;
    [SerializeField] private AbilityVfxData vfxData;
    #endregion

    #region Public Getters
    public bool GetCanRevive() => canRevive;
    #endregion


    #region Methods
    //Applies the healing effect to the target, considering whether the target is dead and if revival is allowed.
    public override void ApplyEffect(HeroActor caster, HeroActor target, Vector3 targetPosition)
    {
        HealthManager targetHealth = target.GetMyHealth();
        if (targetHealth != null)
        {
            bool isTargetDead = targetHealth.GetCurrentHealth() <= 0;
            if (isTargetDead && !canRevive) return;
            int healRoll = UnityEngine.Random.Range(minHeal, maxHeal + 1);
            float finalHeal = healRoll;

            if (caster.GetHeroData() is PriestData priest)
            {
                finalHeal = finalHeal * priest.GetHealingPowerMultiplier();
            }

            Action healPayload = () =>
            {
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
            };
            Vector3 floorPosition = target.transform.position - new Vector3(0, 1f, 0);
            CombatHandler.Instance.StartCoroutine(LaunchSequence(caster, floorPosition, vfxData.GetImpactVfxPrefab(), healPayload));
        }
    }

    /// Coroutine to handle the casting and projectile sequence, including visual effects and payload execution.
    private IEnumerator LaunchSequence(HeroActor caster, Vector3 endPos, GameObject impactVFX, Action payload)
    {
        Transform castPoint = caster.GetHandCastPoint();
        GameObject castParticle = null;

        if (vfxData.GetCastingVfx() != null)
        {
            castParticle = Instantiate(vfxData.GetCastingVfx(), castPoint.position, Quaternion.identity, castPoint);
        }

        yield return new WaitForSeconds(vfxData.GetCastDelay());

        if (castParticle != null) Destroy(castParticle);

        UniversalProjectile prefabToSpawn = vfxData.GetProjectilePreafab();
        if (prefabToSpawn != null)
        {
            UniversalProjectile projScript = Instantiate(prefabToSpawn);
            projScript.Fire(castPoint.position, endPos, vfxData.GetProjectileSpeed(), impactVFX, payload);
        }
        else
        {
            yield return new WaitForSeconds(vfxData.GetImpactDelay());            
            if (impactVFX != null) Instantiate(impactVFX, endPos, Quaternion.identity);
            payload.Invoke();
        }
    }
    #endregion
}
