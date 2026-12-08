using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PlayerStats : MonoBehaviour
{
    public PersistantPlayerStats persistant { get; private set; }
    [SerializeField] public int level;
    public int mana { get; private set; }
    public int health { get; private set; }
    public float seconds { get; private set; } = 0f;
    public event Action<int> OnHealthChanged;
    public event Action<int> OnManaChanged;
    private bool won = false;
    private bool invincible = false;


    public static PlayerStats Instance { get; private set; }

    private void Update()
    {
        if (!won)
        {
            seconds += Time.deltaTime;
        }
    }

    private void Awake()
    {
        Instance = this;
        persistant = PersistantPlayerStats.Instance;
        mana = persistant.maxMana;
        health = persistant.maxHealth;
    }

    public void OnWin()
    {
        persistant.SetTime(seconds, level - 1);
        won = true;
    }

    /// <returns>Returns true if damage kills the player</returns>
    public bool DecreaseHealth(int amount)
    {
        if (invincible || amount <= 0)
        {
            return false;
        }
        
        health -= amount;

        if (health <= 0)
        {
            health = 0;
            RespawnManager.Instance.Die();
        }

        OnHealthChanged?.Invoke(health);
        return health <= 0;
    }

    public void SetInvincible(bool invincible)
    {
        this.invincible = invincible;
    }

    /// <returns>Returns amount of mana still needed to cast the spell</returns>
    public int DecreaseMana(int amount)
    {
        mana -= amount;
        int spillover = -mana;

        if (mana < 0)
        {
            mana = 0;
        }

        OnManaChanged?.Invoke(mana);
        return spillover;
    }

    public void IncreaseMana(int amount)
    {
        if (mana + amount > persistant.maxMana)
        {
            mana = persistant.maxMana;
        }
        else
        {
            mana += amount;
        }

        OnManaChanged?.Invoke(mana);
    }
}