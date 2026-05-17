using TMPro;
using UnityEngine;

public class TempHealthText : MonoBehaviour
{
    [SerializeField] private HealthManager healthManager;
    [SerializeField] private TextMeshProUGUI healthText;

    private void OnEnable()
    {
        if(healthManager != null)
        {
           healthManager.OnHealthChange += UpdateHealthText;
        }
    }

    private void OnDisable()
    {
        if(healthManager != null)
        {
            healthManager.OnHealthChange -= UpdateHealthText;
        }
    }

    private void UpdateHealthText(float currentHealth, float maxHealth)
    {
        healthText.text = $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
    }
}
