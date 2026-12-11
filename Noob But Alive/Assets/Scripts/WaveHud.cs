using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WaveHud : MonoBehaviour
{
    public WaveSpawner spawner;              // 槽1
    public TextMeshProUGUI bannerText;       // 槽2
    public float showDuration = 2f;          // 挂 Inspector，别把 2 秒焊死在代码里

    private float hideAtTime;                // 到期时刻（用 unscaled 时间）

    void Start()
    {
        if (spawner == null || bannerText == null)
        {
            Debug.LogError("WaveHud 有槽没拖！");
            enabled = false;
            return;
        }

        spawner.OnWaveChanged += ShowBanner;

        bannerText.gameObject.SetActive(false);   // 初始态对齐，和"补一次"无关
    }

    void ShowBanner(int wave)
    {
        bannerText.text = $"第 {wave} 波";
        hideAtTime = Time.unscaledTime + showDuration;
        bannerText.gameObject.SetActive(true);
    }

    void Update()
    {
        if (hideAtTime > 0f && Time.unscaledTime >= hideAtTime)
        {
            bannerText.gameObject.SetActive(false);
            hideAtTime = 0f;
        }
    }

    void OnDestroy()
    {
        if (spawner != null)
            spawner.OnWaveChanged -= ShowBanner;
    }
}
