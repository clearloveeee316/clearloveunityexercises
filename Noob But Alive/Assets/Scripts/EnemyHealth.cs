using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp = 20;   // 模板值，实际血量由 WaveSpawner.SetMaxHealth 覆盖

    private bool isDead;          // 死亡标记：Die 只生效一次

    public void TakeDamage(int damage)
    {
        if (hp <= 0)
            return;

        hp -= damage;

        if (hp < 0)
            hp = 0;

        if (hp <= 0)
            Die();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        GameStats.Instance.AddKill();          // 战绩：击杀数 +1
        GameStats.Instance.NotifyEnemyDied();  // 资源：场上少了一只
        Destroy(gameObject);
    }
    public void SetMaxHealth(int value)
    {
        hp = value;
    }

}
