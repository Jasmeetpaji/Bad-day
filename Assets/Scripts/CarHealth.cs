using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class CarHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth = 0f;
    [Header("UI References")]
    public Slider healthSlider;
    public TMP_Text healthText;
    void Start()
    {
        currentHealth = 0f;
        UpdateHealthUI();
    }
    public void AddHealth(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        UpdateHealthUI();
        Debug.Log("Car Health: " + currentHealth + "%");
    }
    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        if (healthText != null)
        {
            healthText.text = "Car Health: " +
                Mathf.RoundToInt(currentHealth) + "%";
        }
    }
}