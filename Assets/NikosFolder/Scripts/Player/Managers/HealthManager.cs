using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private float maxHeroHealth;
    [SerializeField] private float currentHeroHealth;
    [SerializeField] private float physicalResistance;
    [SerializeField] private float magicalResistance;
    private float damageNumber =0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //WIP Trying to make this more modular but this is the logic 
    private float CalculateDamageNumber(float physicalDamage,float magicDamage,bool isItPhysical,bool isItMagical,float physicalResistance,float magicalResistance)
    {
        if(isItPhysical)
        {
            float damageMultiplier = 100f/(100f+physicalResistance);
            damageNumber = physicalDamage*damageMultiplier;
            return damageNumber;
        }
        else if(isItMagical)
        {
            float damageMultiplier = 100f / (100f + magicalResistance);
            damageNumber = magicDamage * damageMultiplier;
            return damageNumber;
        }
        return damageNumber;
    }
    private float TakeDamage(float HeroHealth)
    {
        HeroHealth = maxHeroHealth;
        HeroHealth -= damageNumber;
        return HeroHealth;
    }

}
