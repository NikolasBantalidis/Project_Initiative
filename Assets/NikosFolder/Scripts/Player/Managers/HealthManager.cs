using System;
using System.Collections.Generic;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public event Action<float,float> OnHealthChange;
    public event Action OnDeath;

    private Dictionary<AbilityDamageType,float> resistances = new Dictionary<AbilityDamageType,float>();

    [SerializeField] private float maxHeroHealth;
    [SerializeField] private float currentHeroHealth;
  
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
   public void TakeDamage(float baseDamage,AbilityDamageType incomingDamageType)
    {

       float baseResistanceValue = 0f;
        
        if(resistances.ContainsKey(incomingDamageType))
        {
            baseResistanceValue = resistances[incomingDamageType];
        }

        float damageMultiplier = 100f/(100f + baseResistanceValue);

        float finalDamage = baseDamage * damageMultiplier;

        currentHeroHealth -= finalDamage;

        currentHeroHealth = Mathf.Max(currentHeroHealth, 0f);

        OnHealthChange?.Invoke(currentHeroHealth,maxHeroHealth);
        Debug.Log($"{gameObject.name} took {finalDamage} {incomingDamageType} damage , current health {currentHeroHealth}");
         if(currentHeroHealth ==  0f)
        {
            Die();
        }
    }

    //Invokes the OnDeath event
    private void Die()
    {
        OnDeath?.Invoke();
    }

    ////This is possibly revartable because its just minus damage
    //public void Heal(float healAmount)
    //{
    //    currentHeroHealth += healAmount;

    //    currentHeroHealth = MathF.Min(currentHeroHealth,maxHeroHealth);

    //    OnHealthChange?.Invoke(currentHeroHealth,maxHeroHealth);
    //    Debug.Log($"{gameObject.name} healed for {healAmount} hp : {currentHeroHealth}");
    //}

}
