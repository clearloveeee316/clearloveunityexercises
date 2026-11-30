using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public float spawnInterval = 2f;      // 当前间隔，开局和原来一样 2 秒
    public float minInterval = 0.5f;      // 最快能到多快
    public float accelerate = 0.02f;      // 每次刷完缩短多少

    private float timer;

    void Start()
    {
        if (enemyPrefab == null || player == null)
        {
            Debug.LogError("EnemySpawner 有槽没拖！");
            enabled = false;
            return;
        }
    }

    void Update()
    {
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
    }
}
