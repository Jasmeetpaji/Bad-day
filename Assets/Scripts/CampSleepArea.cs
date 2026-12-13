using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;
public class CampSleep : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text sleepPrompt;
    public TMP_Text dayWarning;
    public Image blackScreen;
    [Header("Weather Manager")]
    public WeatherCycle weatherCycle;
    [Header("Player")]
    public Behaviour playerMovement;
    [Header("Sleep Settings")]
    public float fadeDuration = 2f;
    public float sleepDuration = 3f;
    public float warningDuration = 2.5f;
    private bool playerNearby = false;
    private bool sleeping = false;
    private Coroutine warningCoroutine;
    void Start()
    {
        if (sleepPrompt != null)
            sleepPrompt.gameObject.SetActive(false);
        if (dayWarning != null)
            dayWarning.gameObject.SetActive(false);
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            Color color = Color.black;
            color.a = 0f;
            blackScreen.color = color;
        }
    }
    void Update()
    {
        if (playerNearby && !sleeping && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (weatherCycle != null &&
                    weatherCycle.CurrentWeather == 2)
                {
                    StartCoroutine(SleepSequence());
                }
                else
                {
                    ShowDayWarning();
                }
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !sleeping)
        {
            playerNearby = true;
            if (sleepPrompt != null)
                sleepPrompt.gameObject.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            if (sleepPrompt != null)
                sleepPrompt.gameObject.SetActive(false);
            if (dayWarning != null)
                dayWarning.gameObject.SetActive(false);
            if (warningCoroutine != null)
            {
                StopCoroutine(warningCoroutine);
                warningCoroutine = null;
            }
        }
    }
    void ShowDayWarning()
    {
        if (dayWarning == null)
            return;
        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);
        warningCoroutine = StartCoroutine(DayWarningSequence());
    }
    IEnumerator DayWarningSequence()
    {
        dayWarning.text = "You can't sleep during the day!";
        dayWarning.gameObject.SetActive(true);
        yield return new WaitForSeconds( warningDuration );
        dayWarning.gameObject.SetActive(false);
        warningCoroutine = null;
    }
    IEnumerator SleepSequence()
    {
        sleeping = true;
        playerNearby = false;
        if (sleepPrompt != null)
            sleepPrompt.gameObject.SetActive(false);
        if (dayWarning != null)
            dayWarning.gameObject.SetActive(false);
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            blackScreen.transform.SetAsLastSibling();
            yield return StartCoroutine(Fade(0f, 1f));
        }
        yield return new WaitForSecondsRealtime(sleepDuration);
        if (weatherCycle != null)
            weatherCycle.SetWeather(0);
        if (blackScreen != null)
            yield return StartCoroutine(Fade(1f, 0f));
        if (playerMovement != null)
            playerMovement.enabled = true;
        sleeping = false;
    }
    IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        Color color = Color.black;
        blackScreen.color = color;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(
                startAlpha,
                endAlpha,
                Mathf.Clamp01(elapsed / fadeDuration)
            );
            blackScreen.color = color;
            yield return null;
        }
        color.a = endAlpha;
        blackScreen.color = color;
    }
}