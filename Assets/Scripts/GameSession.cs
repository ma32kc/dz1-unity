using System;
using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    [Header("Health")]
    public int maxHealth = 100;
    public int startHealth = 100;

    [Header("Healing")]
    public int healCost = 10;
    public int healAmount = 25;

    public int Coins { get; private set; }
    public int Health { get; private set; }

    public event Action<int, int> OnHealthChanged;
    public event Action<int> OnCoinsChanged;
    public event Action OnGameOver;

    private bool _isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        ResetSession();
    }

    public void ResetSession()
    {
        Health = Mathf.Clamp(startHealth, 0, maxHealth);
        Coins = 0;
        _isGameOver = false;
        Time.timeScale = 1f;
        OnHealthChanged?.Invoke(Health, maxHealth);
        OnCoinsChanged?.Invoke(Coins);
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Coins += amount;
        OnCoinsChanged?.Invoke(Coins);
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount <= 0)
        {
            return true;
        }

        if (Coins < amount)
        {
            return false;
        }

        Coins -= amount;
        OnCoinsChanged?.Invoke(Coins);
        return true;
    }

    public void Damage(int amount)
    {
        if (_isGameOver || amount <= 0)
        {
            return;
        }

        Health = Mathf.Max(0, Health - amount);
        OnHealthChanged?.Invoke(Health, maxHealth);

        if (Health <= 0)
        {
            _isGameOver = true;
            OnGameOver?.Invoke();
        }
    }

    public bool TryHeal()
    {
        if (_isGameOver || Health >= maxHealth)
        {
            return false;
        }

        if (!TrySpendCoins(healCost))
        {
            return false;
        }

        Health = Mathf.Min(maxHealth, Health + healAmount);
        OnHealthChanged?.Invoke(Health, maxHealth);
        return true;
    }
}
