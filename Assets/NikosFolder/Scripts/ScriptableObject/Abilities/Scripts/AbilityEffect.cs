
using UnityEngine;

public abstract class AbilityEffect : ScriptableObject
{
    public abstract void ApplyEffect(HeroActor caster, HeroActor target, Vector3 targetPosition);
}
