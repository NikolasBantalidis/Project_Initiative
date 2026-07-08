using System;
using System.Collections.Generic;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public event Action<float,float> OnHealthChange;
    public event Action OnDeath;
    public event Action OnRevive;

    #region Private Variables
    private Dictionary<AbilityDamageType,float> resistances = new Dictionary<AbilityDamageType,float>();
    [SerializeField] private float maxHeroHealth;
    [SerializeField] private float currentHeroHealth;
    #endregion

    #region Public Getters

    public float GetCurrentHealth() => currentHeroHealth;
    public float GetMaxHealth() => maxHeroHealth;
    #endregion


    //Sets the health and adds the resistances
    public void InitializeHealth(float maxHealth,float physResistance,float magResistnace)
    {
        maxHeroHealth = maxHealth;
        currentHeroHealth = maxHeroHealth;
        resistances.Clear();
        resistances.Add(AbilityDamageType.Physical, physResistance);
        resistances.Add(AbilityDamageType.Magical, magResistnace);
       OnHealthChange?.Invoke(currentHeroHealth,maxHeroHealth); //Something like this propalby
      
    }

    //Calculates the basDdamage alongside the resistances to give a final damage number if that number reaches lower or 0 it forces it to be 0 and calls the Die method
   public void TakeDamage(float amount, AbilityDamageType damageType)
    {

        currentHeroHealth -= amount;

        if (currentHeroHealth <= 0)
        {
            currentHeroHealth = 0;
            Die();
        }
        OnHealthChange?.Invoke(currentHeroHealth, maxHeroHealth);
    }

    //Invokes the OnDeath event
    private void Die()
    {
        OnDeath?.Invoke();
    }

    public void HealPlayerAmount(float amount)
    {
        currentHeroHealth += amount;
        if (currentHeroHealth > maxHeroHealth)
        {
            currentHeroHealth = maxHeroHealth;
        }
        OnHealthChange?.Invoke(currentHeroHealth, maxHeroHealth);
    }

    public void RevivePlayerAmount(float amount)
    {
        if (currentHeroHealth > 0) return;

        currentHeroHealth = amount;
        if (currentHeroHealth > maxHeroHealth)
        {
            currentHeroHealth = maxHeroHealth;
        }

        OnHealthChange?.Invoke(currentHeroHealth, maxHeroHealth);

        OnRevive?.Invoke();
    }

}
