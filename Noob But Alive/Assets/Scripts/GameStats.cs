using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStats : MonoBehaviour
{
    public static GameStats Instance;
    public int kills;

    public delegate void KillsChangedHandler(int currentKills);
    public event KillsChangedHandler OnKillsChanged;

    public delegate void EnemyDiedHandler();
    public event EnemyDiedHandler OnEnemyDied;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddKill()
    {
        kills++;
        OnKillsChanged?.Invoke(kills);
    }

    public void NotifyEnemyDied()
    {
        OnEnemyDied?.Invoke();
    }
}

