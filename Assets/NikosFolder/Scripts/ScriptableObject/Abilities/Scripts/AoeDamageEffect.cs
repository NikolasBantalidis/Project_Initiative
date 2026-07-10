using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using System;
using System.Collections;

public enum AoeShape { Circle, Cone }

[CreateAssetMenu(fileName = "New AOE Damage Effect", menuName = "Scriptable Objects/Effects/AOE Damage Effect")]
public class AoeDamageEffect : AbilityEffect
{
    [SerializeField] private AoeShape shapeType = AoeShape.Circle;
    [SerializeField] private float aoeRadiusOrLength = 5f;
    [SerializeField] private float coneAngle = 90f;
    [SerializeField] private int minDamageAmount = 10;
    [SerializeField] private int maxDamageAmount = 30;
    [SerializeField] private TargetAligment allowedTargets = TargetAligment.Enemy;
    [SerializeField] private AbilityDamageType abilityDamageType;

    [SerializeField] private AbilityVfxData vfxData;
    // Applies the AOE damage effect to all valid targets within the specified area of effect.
    public override void ApplyEffect(HeroActor caster, HeroActor primaryTarget, Vector3 targetPosition)
    {
        if (caster.GetHeroAnimatorManager() != null)
        {
            caster.GetHeroAnimatorManager().SetLoading(false);
            caster.GetHeroAnimatorManager().PlayAttack();
        }
        Action explosionPayload = () =>
       { 
            Vector3 originPoint = (shapeType == AoeShape.Cone) ? caster.transform.position : targetPosition;
            Collider[] colliders = Physics.OverlapSphere(originPoint, aoeRadiusOrLength);
            Vector3 aimDirection = Vector3.zero;
                if (shapeType == AoeShape.Cone)
                {
                    aimDirection = (targetPosition - caster.transform.position).normalized;
                    aimDirection.y = 0;
                    if (aimDirection == Vector3.zero) aimDirection = caster.transform.forward;
                }
                 bool hitAtLeastOneTarget = false;
            foreach (Collider col in colliders)
            {
                HeroActor hitHero = HeroRegistry.GetHeroFromCollider(col);

                if (hitHero!=null && hitHero != caster)
                {
                        if (shapeType == AoeShape.Cone)
                        {
                            Vector3 dirToTarget = (hitHero.transform.position - caster.transform.position).normalized;
                            dirToTarget.y = 0;
                            float angle = Vector3.Angle(aimDirection, dirToTarget);
                            if (angle > coneAngle / 2f) continue;
                         }
                        bool isAlly = (caster.GetOwnerID() == hitHero.GetOwnerID());
                        if (allowedTargets == TargetAligment.Enemy && isAlly) continue;
                        if (allowedTargets == TargetAligment.Ally && !isAlly) continue;

                    HealthManager targetHealth = hitHero.GetMyHealth();
                        if (targetHealth != null)
                        {
                            int damageRoll = UnityEngine.Random.Range(minDamageAmount, maxDamageAmount + 1);
                            float finalDamage = damageRoll;
                            targetHealth.TakeDamage(finalDamage, abilityDamageType);
                       if (targetHealth.GetCurrentHealth() > 0 && hitHero.GetHeroAnimatorManager() != null)
                       {
                           hitHero.GetHeroAnimatorManager().PlayTakeDamage();
                       }
                       string logMessage = $"hit with an AoE for <color=#FFA500>{finalDamage} damage</color>";
                            CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), hitHero.GetOwnerID(), hitHero.GetHeroData().GetHeroName(), logMessage);
                            hitAtLeastOneTarget = true;
                        }

                }
            }
            if (!hitAtLeastOneTarget)
            {
                CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(),"cast an AoE but <color=#888888>hit nothing</color>");
            }
       };
        CombatHandler.Instance.StartCoroutine(LaunchSequence(caster, targetPosition, vfxData.GetImpactVfxPrefab(), explosionPayload));
    }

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
}
