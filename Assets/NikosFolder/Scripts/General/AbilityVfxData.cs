using System;
using UnityEngine;

[Serializable]
public class AbilityVfxData
{
    #region Private Fields
    //VFX prefab that will play while being in the casting state.
    [SerializeField] private GameObject castingVfx;
    [SerializeField] private float castDelay = 0.3f;

    //Vfx that will be the projectile of the ability. This will be spawned and moved towards the target.
    [SerializeField] private UniversalProjectile projectilePrefab; //If ability is melee or doesnt have projectile , this will be null.
    [SerializeField] private float projectileSpeed = 10f;


    //How long to wait for the sword swing before hitting
    [SerializeField] private float impactDelay =0.5f;

    //Vfx for when ability hits or misses the target.
    [SerializeField] private GameObject impactVfxPrefab; 
    [SerializeField] private GameObject missVfxPrefab;

    #endregion

    #region Public Getters
    public GameObject GetCastingVfx() => castingVfx;
    public float GetCastDelay() => castDelay;
    public UniversalProjectile GetProjectilePreafab() => projectilePrefab;
    public float GetProjectileSpeed() => projectileSpeed;
    public float GetImpactDelay() => impactDelay;
    public GameObject GetImpactVfxPrefab() => impactVfxPrefab;
    public GameObject GetMissVfxPrefab()=> missVfxPrefab;
    #endregion
}
