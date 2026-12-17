//https://chatgpt.com/share/6b240902-40b4-83ec-86b8-c67deb2046fa
// https://chatgpt.com/share/6b2408d5-9100-83ec-a72f-b4046e575880
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maximumHealth = 100;
    [SerializeField] private int damagePerAttack = 10;

    [Header("UI References")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image damageOverlay;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Other Scripts")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerShooting playerShooting;

    private int currentHealth;
    private Coroutine flashCoroutine;

    public bool IsGameOver { get; private set; }

    private void Start()
    {
        currentHealth = maximumHealth;

        if (damageOverlay != null)
        {
            Color colour = damageOverlay.color;
            colour.a = 0f;
            damageOverlay.color = colour;
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateHealthUI();
    }

    public void TakeDamage()
    {
        if (IsGameOver)
            return;

        currentHealth -= damagePerAttack;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHealthUI();
        FlashScreen();

        if (currentHealth <= 0)
            GameOver();
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = "HEALTH: " + currentHealth;
    }

    private void FlashScreen()
    {
        if (damageOverlay == null)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        float duration = 0.2f;
        float elapsed = 0f;

        Color colour = damageOverlay.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            colour.a = Mathf.Lerp(0.4f, 0f, elapsed / duration);
            damageOverlay.color = colour;

            yield return null;
        }

        colour.a = 0f;
        damageOverlay.color = colour;
        flashCoroutine = null;
    }

    private void GameOver()
    {
        IsGameOver = true;

        if (enemySpawner != null)
            enemySpawner.enabled = false;

        if (playerShooting != null)
            playerShooting.enabled = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("GAME OVER!");
    }
}
