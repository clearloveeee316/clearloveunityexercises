using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp = 30;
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
        if (isDead)               // 门卫：已经死过就直接走人
            return;

        isDead = true;            // 立刻置位，不能等 Destroy 生效

        GameStats.Instance.AddKill();
        Destroy(gameObject);
    }
}
