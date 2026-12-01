using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightingHandler : MonoBehaviour
{
    [Header("Lighting")]
    [SerializeField] private List<GameObject> arrayBlueLights = new List<GameObject>();
    [SerializeField] private List<GameObject> arrayYellowLights = new List<GameObject>();
    [SerializeField] private List<GameObject> arrayPinkLights = new List<GameObject>();
    [SerializeField] private List<GameObject> arrayGreenLights = new List<GameObject>();

    [Header("Disco Ball Light")]
    [Tooltip("Лампочка диско-шара (независимая от основных групп)")]
    [SerializeField] private Light discoBallLight;

    [Tooltip("Максимальная интенсивность вспышки диско-шара")]
    [SerializeField] private float discoBallMaxIntensity = 5f;

    [Tooltip("Сколько секунд шар горит после включения (например, 0.15)")]
    [SerializeField] private float discoBallOnDuration = 0.15f;

    [Tooltip("Минимальная пауза между вспышками (сек)")]
    [SerializeField] private float discoBallMinOffDelay = 0.3f;

    [Tooltip("Максимальная пауза между вспышками (сек)")]
    [SerializeField] private float discoBallMaxOffDelay = 1.5f;

    [Tooltip("Длительность плавного затухания в конце вспышки (0 = мгновенно)")]
    [SerializeField] private float discoBallFadeDuration = 0.05f;

    [Header("Group Settings")]
    [Tooltip("Как часто переключать группы (сек)")]
    [SerializeField] private float switchInterval = 3f;

    [Tooltip("Длительность плавного затухания/загорания групп (сек)")]
    [SerializeField] private float fadeDuration = 1f;

    [Tooltip("Максимальная яркость лампочек в группах")]
    [SerializeField] private float maxIntensity = 3f;

    private readonly List<GameObject> allLights = new List<GameObject>();
    private readonly List<GameObject> activeGroup = new List<GameObject>();
    private readonly List<GameObject> fadingGroup = new List<GameObject>();

    void Start()
    {
        CollectAllLights();
        StartCoroutine(SwitchLoop());
        StartCoroutine(DiscoBallLoop());
    }

    private void CollectAllLights()
    {
        allLights.Clear();
        allLights.AddRange(arrayBlueLights);
        allLights.AddRange(arrayYellowLights);
        allLights.AddRange(arrayPinkLights);
        allLights.AddRange(arrayGreenLights);
    }

    // ---------- Основные группы ----------
    private IEnumerator SwitchLoop()
    {
        PickNewActiveGroup();
        SetGroupIntensity(activeGroup, maxIntensity);

        while (true)
        {
            yield return new WaitForSeconds(switchInterval);

            fadingGroup.Clear();
            fadingGroup.AddRange(activeGroup);

            PickNewActiveGroup();

            StartCoroutine(FadeGroup(fadingGroup, maxIntensity, 0f, fadeDuration));
            StartCoroutine(FadeGroup(activeGroup, 0f, maxIntensity, fadeDuration));
        }
    }

    private void PickNewActiveGroup()
    {
        activeGroup.Clear();
        var pool = new List<GameObject>(allLights);

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        int take = Mathf.Min(4, pool.Count);
        for (int i = 0; i < take; i++)
            activeGroup.Add(pool[i]);
    }

    private IEnumerator FadeGroup(List<GameObject> group, float from, float to, float duration)
    {
        var snapshot = new List<GameObject>(group);
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            SetGroupIntensity(snapshot, Mathf.Lerp(from, to, k));
            yield return null;
        }
        SetGroupIntensity(snapshot, to);
    }

    private void SetGroupIntensity(List<GameObject> group, float intensity)
    {
        foreach (var go in group)
        {
            if (!go) continue;
            var light = go.GetComponent<Light>();
            if (light) light.intensity = intensity;
        }
    }

    // ---------- Диско-шар ----------
    private IEnumerator DiscoBallLoop()
    {
        if (!discoBallLight) yield break;

        while (true)
        {
            // 1. Вспышка — включаем сразу
            discoBallLight.intensity = discoBallMaxIntensity;

            // 2. Держим включённым (onDuration - fadeDuration), затем плавно гасим
            float holdTime = Mathf.Max(0f, discoBallOnDuration - discoBallFadeDuration);
            if (holdTime > 0f)
                yield return new WaitForSeconds(holdTime);

            // 3. Плавное затухание (или мгновенное выключение)
            if (discoBallFadeDuration > 0f)
                yield return StartCoroutine(FadeLight(discoBallLight, discoBallMaxIntensity, 0f, discoBallFadeDuration));
            else
                discoBallLight.intensity = 0f;

            // 4. Случайная пауза до следующей вспышки
            float minDelay = Mathf.Min(discoBallMinOffDelay, discoBallMaxOffDelay);
            float maxDelay = Mathf.Max(discoBallMinOffDelay, discoBallMaxOffDelay);
            float pause = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(pause);
        }
    }

    private IEnumerator FadeLight(Light light, float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            light.intensity = Mathf.Lerp(from, to, k);
            yield return null;
        }
        light.intensity = to;
    }
}