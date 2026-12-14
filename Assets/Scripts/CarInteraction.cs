using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;
public class CarDrivingInteraction : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text interactionText;
    public Image blackScreen;
    [Header("Car Health")]
    public CarHealth carHealth;
    [Header("Player")]
    public Behaviour playerMovement;
    [Header("Car Audio")]
    public AudioSource carAudio;
    [Header("Settings")]
    public float fadeDuration = 2f;
    public float extraBlackScreenTime = 1f;
    public float messageDuration = 2.5f;
    private bool playerNearby = false;
    private bool driving = false;
    private Coroutine messageCoroutine;
    void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (blackScreen != null)
        {
            Color color = blackScreen.color;
            color.a = 0f;
            blackScreen.color = color;
        }
    }
    void Update()
    {
        if (!playerNearby || driving || Keyboard.current == null)
            return;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (carHealth == null)
            {
                Debug.LogError("CarHealth is not assigned!");
                return;
            }
            if (carHealth.currentHealth < carHealth.maxHealth)
            {
                ShowMessage(
                    "The car is still broken! Fix it before driving."
                );
                return;
            }
            StartCoroutine(DriveSequence());
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || driving)
            return;
        playerNearby = true;
        UpdatePrompt();
    }
    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        playerNearby = false;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
            messageCoroutine = null;
        }
    }
    void UpdatePrompt()
    {
        if (interactionText == null || carHealth == null)
            return;
        interactionText.text =
            carHealth.currentHealth >= carHealth.maxHealth
            ? "Press E to drive the car"
            : "Press E to drive (Car needs repairs)";
        interactionText.gameObject.SetActive(true);
    }
    void ShowMessage(string message)
    {
        if (interactionText == null)
            return;
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(
            MessageSequence(message)
        );
    }
    IEnumerator MessageSequence(string message)
    {
        interactionText.text = message;
        interactionText.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        if (playerNearby && !driving)
            UpdatePrompt();
        else
            interactionText.gameObject.SetActive(false);
        messageCoroutine = null;
    }
    IEnumerator DriveSequence()
    {
        driving = true;
        playerNearby = false;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            blackScreen.transform.SetAsLastSibling();
            yield return StartCoroutine(Fade(0f, 1f));
        }
        if (carAudio != null && carAudio.clip != null)
        {
            carAudio.Play();
            yield return new WaitForSecondsRealtime(
                carAudio.clip.length
            );
        }
        else
        {
            Debug.LogWarning("No car audio clip assigned!");
            yield return new WaitForSecondsRealtime(2f);
        }
        yield return new WaitForSecondsRealtime(
            extraBlackScreenTime
        );
    }
    IEnumerator Fade(float start, float end)
    {
        float elapsed = 0f;
        Color color = blackScreen.color;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(
                start,
                end,
                Mathf.Clamp01(elapsed / fadeDuration)
            );
            blackScreen.color = color;
            yield return null;
        }
        color.a = end;
        blackScreen.color = color;
    }
}