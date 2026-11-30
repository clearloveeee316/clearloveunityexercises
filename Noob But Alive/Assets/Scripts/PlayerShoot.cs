using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform muzzle;
    public float fireInterval = 0.2f;
    private float timer;

    void Start()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("PlayerShoot 有槽没拖！");
            enabled = false;
            return;
        }
        // 开局冷却满格：第一下按下立刻出弹，不用等 0.2 秒
        timer = fireInterval;
    }

    void Update()
    {
        HandleFire();
    }

    void HandleFire()
    {
        // 冷却一直走，松手也走 —— 速点攒不出额外子弹
        timer += Time.deltaTime;
        // 最多攒"一发 + 一帧"：防止久等后一次性倾泻一堆，又留一帧余量不随帧率漂移
        float cap = fireInterval + Time.deltaTime;
        if (timer > cap)
            timer = cap;

        bool justPressed = Input.GetMouseButtonDown(0);
        bool held = Input.GetMouseButton(0);

        // 这一帧既没刚按下、也没按住 → 不出弹（注意：不清零 timer）
        if (!justPressed && !held)
            return;

        // 冷却没走完 → 刚按下也不出弹，速点被挡在这里
        if (timer < fireInterval)
            return;

        // 刚按下：立刻一发后清空；按住连发：扣周期保留余量（防帧率漂移）
        if (justPressed)
            timer = 0f;
        else
            timer -= fireInterval;

        Vector3 spawnPos = (muzzle != null)
            ? muzzle.position
            : transform.position + transform.forward;
        Instantiate(bulletPrefab, spawnPos, transform.rotation);
    }
}
