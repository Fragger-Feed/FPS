using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerState : MonoBehaviour
{
    // == Data ==
    [Header("Data")]
    public PlayerController PlayerController;

    public int maxHealth = 100;

    private float damageCooldown;

    public int currentHealth;
    [SerializeField] private Slider hpSlider;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        damageCooldown -= Time.deltaTime;
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        PlayerController.playerUIController.UpdateCurrentMenu();
    }

    public void TakeDamage(int damage)
    {
        if (damageCooldown > 0) return;
        currentHealth -= damage;
        PlayerController.playerUIController.UpdateCurrentMenu();
        if (currentHealth <= 0)
        {
            Die();
        }
        damageCooldown = 1;
    }

    private void Die()
    {
        SceneManager.LoadScene("Hub_Scene");
    }
}