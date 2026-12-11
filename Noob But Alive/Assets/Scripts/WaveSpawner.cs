using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public int maxAlive = 15;             // 容量闸：同屏上限
    public float spawnInterval = 2f;      // 当前间隔
    public float minInterval = 0.5f;
    public float accelerate = 0.02f;

    public float waveInterval = 3f;       // 波间间歇
    public int baseCount = 5;             // 第 1 波数量
    public int countPerWave = 3;          // 每波数量增量
    public int baseHp = 20;               // 第 1 波血量
    public int hpPerWave = 10;            // 每波血量增量

    private float timer;
    private float baseInterval;
    private int aliveCount;
    private int spawnedCount;
    private int currentWave;
    private int waveTarget;
    private bool wasBlocked;
    private bool waitingNextWave;
    private float waveTimer;

    // ---- 事件：先委托，再事件 ----
    public delegate void WaveChangedHandler(int wave);
    public event WaveChangedHandler OnWaveChanged;

    // ---- 对外只读 ----
    public int CurrentWave => currentWave;

    void Start()
    {
        if (enemyPrefab == null || player == null)
        {
            Debug.LogError("WaveSpawner 有槽没拖！");
            enabled = false;
            return;
        }

        spawnInterval = Mathf.Max(0.05f, spawnInterval);
        baseInterval = spawnInterval;

        GameStats.Instance.OnEnemyDied += HandleEnemyDied;
        StartNextWave();
    }

    void Update()
    {
        if (waitingNextWave)
        {
            waveTimer += Time.deltaTime;
            if (waveTimer >= waveInterval)
                StartNextWave();
            return;
        }

        // 配额拦：这波刷完了，timer 清零，等死光
        if (spawnedCount >= waveTarget)
        {
            timer = 0f;
            return;
        }

        // 容量拦：钉住，一死就补
        if (aliveCount >= maxAlive)
        {
            if (!wasBlocked)
            {
                Debug.Log($"[满闸] {aliveCount}/{maxAlive}，暂停刷怪");
                wasBlocked = true;
            }
            timer = spawnInterval;
            return;
        }
        if (wasBlocked)
        {
            Debug.Log($"[开闸] {aliveCount}/{maxAlive}，恢复计时");
            wasBlocked = false;
        }

        timer += Time.deltaTime;
        if (timer < spawnInterval)
            return;

        timer -= spawnInterval;
        Spawn();
        spawnInterval = Mathf.Max(minInterval, spawnInterval - accelerate);
    }

    void Spawn()
    {
        Vector3 pos = new Vector3(Random.Range(-8f, 8f), 0.5f, Random.Range(-8f, 8f));
        GameObject go = Instantiate(enemyPrefab, pos, Quaternion.identity);
        go.GetComponent<EnemyChase>().target = player;

        int hp = baseHp + (currentWave - 1) * hpPerWave;
        go.GetComponent<EnemyHealth>().SetMaxHealth(hp);

        aliveCount++;
        spawnedCount++;
        Debug.Log($"[刷] 波{currentWave} 场上={aliveCount} 本波={spawnedCount}/{waveTarget} 血={hp}");
    }

    void HandleEnemyDied()
    {
        aliveCount--;
        if (aliveCount < 0)
            aliveCount = 0;

        Debug.Log($"[死] 波{currentWave} 场上={aliveCount} 本波={spawnedCount}/{waveTarget}");

        if (!waitingNextWave && spawnedCount >= waveTarget && aliveCount <= 0)
        {
            waitingNextWave = true;
            waveTimer = 0f;
            Debug.Log($"[清波] 第 {currentWave} 波结束，{waveInterval} 秒后开下一波");
        }
    }

    void StartNextWave()
    {
        currentWave++;
        spawnedCount = 0;
        timer = 0f;
        spawnInterval = baseInterval;
        waveTarget = baseCount + (currentWave - 1) * countPerWave;
        waitingNextWave = false;

        Debug.Log($"[第 {currentWave} 波] 目标 {waveTarget} 只，血量 {baseHp + (currentWave - 1) * hpPerWave}");
        OnWaveChanged?.Invoke(currentWave);   // ?. 守卫，没人订阅不炸
    }


    void OnDestroy()
    {
        if (GameStats.Instance != null)
            GameStats.Instance.OnEnemyDied -= HandleEnemyDied;
    }
}




