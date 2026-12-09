using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image slider;

    private void OnEnable() => health.OnHealthChanged += UpdateBar;
    private void OnDisable() => health.OnHealthChanged -= UpdateBar;

    private void Start()
    {
        slider.fillAmount = health.maxHealth;
        slider.fillAmount = health.health;
    }

    private void UpdateBar(int current, int max)
    {
        slider.fillAmount = current;
    }
}