using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Image healthFillImage;
    private HealthManager currentTrackedHealth;

    private void OnDisable()
    {
        TurnManager.OnTurnChanged -= HandleTurnChanged;
        if (currentTrackedHealth != null)
        {
            currentTrackedHealth.OnHealthChange -= HandleHealthChange;
        }
    }

    private void OnEnable()
    {
        TurnManager.OnTurnChanged += HandleTurnChanged;
    }

  

    private void HandleHealthChange(float currentHealth, float maxHealth)
    {
        if (healthFillImage == null) return;

        if (maxHealth <= 0f)
        {
            return;
        }
        float fillRatio = currentHealth / maxHealth;
        healthFillImage.fillAmount = Mathf.Clamp01(fillRatio);
    }

    private void HandleTurnChanged(HeroActor activeHero)
    {
        if (currentTrackedHealth != null)
        {
            currentTrackedHealth.OnHealthChange -= HandleHealthChange;
        }

        if (activeHero == null)
        {
            return;
        }
        currentTrackedHealth = activeHero.GetMyHealth();

        if (currentTrackedHealth != null)
        {
            currentTrackedHealth.OnHealthChange += HandleHealthChange;
            float currentHP = currentTrackedHealth.GetCurrentHealth();
            float maxHP = currentTrackedHealth.GetMaxHealth();
            if (maxHP > 0f)
            {
                HandleHealthChange(currentHP, maxHP);
            }
        }
    
    }
}
