using UnityEngine;
using System.Collections;
public class WeatherCycle : MonoBehaviour
{
    [Header("Skybox Materials")]
    public Material morningSkybox;
    public Material eveningSkybox;
    public Material nightSkybox;
    [Header("Directional Light")]
    public Light sun;
    [Header("Lighting Intensities")]
    public float morningIntensity = 1.2f;
    public float eveningIntensity = 0.6f;
    public float nightIntensity = 0.15f;
    [Header("Cycle Settings")]
    public bool automaticCycle = false;
    public float timePerWeather = 120f;
    public float transitionDuration = 5f;
    private int currentWeather = 0;
    private float timer = 0f;
    private Coroutine transitionCoroutine;
    public int CurrentWeather => currentWeather;
    public int CurrentDay { get; private set; } = 1;
    public string CurrentWeatherName
    {
        get
        {
            switch (currentWeather)
            {
                case 0: return "Morning";
                case 1: return "Evening";
                case 2: return "Night";
                default: return "Unknown";
            }
        }
    }
    void Start()
    {
        ApplyWeatherInstantly(0);
        CurrentDay = 1;
    }
    void Update()
    {
        if (!automaticCycle)
            return;
        timer += Time.deltaTime;
        if (timer >= timePerWeather)
        {
            timer = 0f;
            NextWeather();
        }
    }
    public void SetWeather(int weather)
    {
        weather = Mathf.Clamp(weather, 0, 2);
        if (currentWeather == 2 && weather == 0)
        {
            CurrentDay++;
            Debug.Log("A new day has started! Day: " + CurrentDay);
        }
        currentWeather = weather;
        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(
            ChangeWeather(currentWeather)
        );
    }
    public void NextWeather()
    {
        SetWeather((currentWeather + 1) % 3);
    }
    void ApplyWeatherInstantly(int weather)
    {
        currentWeather = weather;
        Material selectedSkybox = GetSkybox(weather);
        if (selectedSkybox != null)
            RenderSettings.skybox = selectedSkybox;
        if (sun != null)
            sun.intensity = GetIntensity(weather);
        DynamicGI.UpdateEnvironment();
    }
    IEnumerator ChangeWeather(int weather)
    {
        float startIntensity = sun != null
            ? sun.intensity
            : 0f;
        float targetIntensity = GetIntensity(weather);
        Material selectedSkybox = GetSkybox(weather);
        if (selectedSkybox != null)
            RenderSettings.skybox = selectedSkybox;
        float elapsed = 0f;
        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = transitionDuration > 0f
                ? Mathf.Clamp01(elapsed / transitionDuration)
                : 1f;
            if (sun != null)
            {
                sun.intensity = Mathf.Lerp(
                    startIntensity,
                    targetIntensity,
                    t
                );
            }
            yield return null;
        }
        if (sun != null)
            sun.intensity = targetIntensity;
        DynamicGI.UpdateEnvironment();
        transitionCoroutine = null;
    }
    Material GetSkybox(int weather)
    {
        switch (weather)
        {
            case 0: return morningSkybox;
            case 1: return eveningSkybox;
            case 2: return nightSkybox;
            default: return morningSkybox;
        }
    }
    float GetIntensity(int weather)
    {
        switch (weather)
        {
            case 0: return morningIntensity;
            case 1: return eveningIntensity;
            case 2: return nightIntensity;
            default: return morningIntensity;
        }
    }
}