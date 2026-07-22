using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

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


    // Applies the AOE damage effect to all valid targets within the specified area, considering shape and alignment.
    public override void ApplyEffect(HeroActor caster, HeroActor primaryTarget, Vector3 targetPosition)
    {
        Vector3 lookDirection = targetPosition - caster.transform.position;
        lookDirection.y = 0; 
        if (lookDirection != Vector3.zero)
        {
            caster.transform.rotation = Quaternion.LookRotation(lookDirection);
        }

        Action explosionPayload = () =>
       {
           Vector3 originPoint = (shapeType == AoeShape.Cone) ? caster.transform.position : targetPosition;
           Collider[] colliders = Physics.OverlapSphere(originPoint, aoeRadiusOrLength);
           originPoint.y += 1.0f;
           Vector3 aimDirection = targetPosition - caster.transform.position;
           aimDirection.y = 0;
           if (aimDirection == Vector3.zero) aimDirection = caster.transform.forward;
           aimDirection.Normalize();

           bool hitAtLeastOneTarget = false;
           HashSet<HeroActor> alreadyHitHeroes = new HashSet<HeroActor>();

           foreach (Collider col in colliders)
           {
               HeroActor hitHero = HeroRegistry.GetHeroFromCollider(col);

               if (hitHero != null && hitHero != caster && !alreadyHitHeroes.Contains(hitHero))
               {
                   if (shapeType == AoeShape.Cone)
                   {
                       Vector3 dirToTarget = hitHero.transform.position - caster.transform.position;
                       dirToTarget.y = 0;
                       dirToTarget.Normalize();

                       float angle = Vector3.Angle(aimDirection, dirToTarget);
                       if (angle > coneAngle / 2f) continue;
                   }

                   bool isAlly = (caster.GetOwnerID() == hitHero.GetOwnerID());
                   if (allowedTargets == TargetAligment.Enemy && isAlly) continue;
                   if (allowedTargets == TargetAligment.Ally && !isAlly) continue;

                   HealthManager targetHealth = hitHero.GetMyHealth();
                   if (targetHealth != null)
                   {
                       alreadyHitHeroes.Add(hitHero);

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
               CombatChatManagerScript.Instance.AddCombatLog(caster.GetOwnerID(), caster.GetHeroData().GetHeroName(), "cast an AoE but <color=#888888>hit nothing</color>");
           }
       };
        CombatHandler.Instance.StartCoroutine(LaunchSequence(caster, targetPosition, vfxData.GetImpactVfxPrefab(), explosionPayload));
    }


    // Launches the visual effects and applies the AOE damage effect after the specified delays.
    private IEnumerator LaunchSequence(HeroActor caster, Vector3 endPos, GameObject impactVFX, Action payload)
    {
        Transform castPoint = caster.GetHandCastPoint();

        GameObject castParticle = null;
        if (vfxData.GetCastingVfx() != null)
        {
            castParticle = Instantiate(vfxData.GetCastingVfx(), castPoint.position, Quaternion.identity, castPoint);
        }

        yield return new WaitForSeconds(vfxData.GetCastDelay());


        UniversalProjectile prefabToSpawn = vfxData.GetProjectilePreafab();
        if (prefabToSpawn != null)
        {
            UniversalProjectile projScript = Instantiate(prefabToSpawn);
            projScript.Fire(castPoint.position, endPos, vfxData.GetProjectileSpeed(), impactVFX, payload);
        }
        else
        {
            if (impactVFX != null)
            {
                if (shapeType == AoeShape.Cone)
                {
                    Vector3 directionToTarget = endPos - castPoint.position;
                    directionToTarget.y = 0;
                    if (directionToTarget == Vector3.zero) directionToTarget = caster.transform.forward;
                    directionToTarget.Normalize();

                    Quaternion lookRotation = Quaternion.LookRotation(directionToTarget);
                    GameObject spawnedCone = Instantiate(impactVFX, castPoint.position, lookRotation);
                    spawnedCone.transform.localScale = new Vector3(aoeRadiusOrLength, aoeRadiusOrLength, aoeRadiusOrLength);
                }
                else
                {
                    GameObject spawnedCircle = Instantiate(impactVFX, endPos, Quaternion.identity);
                    spawnedCircle.transform.localScale = new Vector3(aoeRadiusOrLength, aoeRadiusOrLength, aoeRadiusOrLength);
                }
            }
            yield return new WaitForSeconds(vfxData.GetImpactDelay());
            payload.Invoke();
        }
    }
}
