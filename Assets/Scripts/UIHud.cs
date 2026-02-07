using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class UIHud : MonoBehaviour
{
    [Header("Health UI")]
    public Slider healthSlider;
    public Text healthText;

    [Header("Coins UI")]
    public Text coinsText;

    [Header("Healing")]
    public Button healButton;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public Text gameOverText;
    public float gameOverReturnDelay = 3f;
    public string menuSceneName = "Menu";

    private bool _isGameOver;

    private void Start()
    {
        if (GameSession.Instance == null)
        {
            var sessionObject = new GameObject("GameSession");
            sessionObject.AddComponent<GameSession>();
        }

        var session = GameSession.Instance;

        session.OnHealthChanged += HandleHealthChanged;
        session.OnCoinsChanged += HandleCoinsChanged;
        session.OnGameOver += HandleGameOver;

        HandleHealthChanged(session.Health, session.maxHealth);
        HandleCoinsChanged(session.Coins);

        if (healButton != null)
        {
            healButton.onClick.AddListener(OnHealButtonPressed);
        }

        UpdateHealButton();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (GameSession.Instance == null)
        {
            return;
        }

        GameSession.Instance.OnHealthChanged -= HandleHealthChanged;
        GameSession.Instance.OnCoinsChanged -= HandleCoinsChanged;
        GameSession.Instance.OnGameOver -= HandleGameOver;
    }

    private void Update()
    {
        if (_isGameOver && AnyKeyPressed())
        {
            SceneLoader.LoadScene(menuSceneName);
        }
    }

    private static bool AnyKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            return true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        return false;
#else
        return Input.anyKeyDown;
#endif
    }

    private void HandleHealthChanged(int health, int maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = health;
        }

        if (healthText != null)
        {
            healthText.text = $"Здоровье: {health}/{maxHealth}";
        }

        UpdateHealButton();
    }

    private void HandleCoinsChanged(int coins)
    {
        if (coinsText != null)
        {
            coinsText.text = $"Монеты: {coins}";
        }

        UpdateHealButton();
    }

    private void UpdateHealButton()
    {
        if (healButton == null || GameSession.Instance == null)
        {
            return;
        }

        var session = GameSession.Instance;
        healButton.interactable = session.Coins >= session.healCost && session.Health < session.maxHealth;
    }

    public void OnHealButtonPressed()
    {
        if (GameSession.Instance != null)
        {
            GameSession.Instance.TryHeal();
        }
    }

    private void HandleGameOver()
    {
        _isGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (gameOverText != null)
        {
            gameOverText.text = "Игра окончена";
        }

        Time.timeScale = 0f;
        StartCoroutine(ReturnToMenuAfterDelay());
    }

    private IEnumerator ReturnToMenuAfterDelay()
    {
        yield return new WaitForSecondsRealtime(gameOverReturnDelay);
        SceneLoader.LoadScene(menuSceneName);
    }
}
