using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;
public class CampfireInteraction : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text interactionText;
    public Image blackScreen;
    [Header("Player")]
    public Transform player;
    public Behaviour playerMovement;
    public CharacterController characterController;
    [Header("Sitting Position")]
    public Transform sitPoint;
    [Header("Fade Settings")]
    public float fadeDuration = 1f;
    private bool playerNearby;
    private bool isSitting;
    private bool isBusy;
    private void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (blackScreen != null)
        {
            Color color = blackScreen.color;
            color.a = 0f;
            blackScreen.color = color;
            blackScreen.gameObject.SetActive(true);
        }
    }
    private void Update()
    {
        if (!playerNearby || isBusy || Keyboard.current == null)
            return;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!isSitting)
                StartCoroutine(SitDown());
            else
                StartCoroutine(StandUp());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (player == null) return;

        if (other.transform == player ||
            other.transform.IsChildOf(player))
        {
            playerNearby = true;
            UpdatePrompt();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (player == null) return;
        if (other.transform == player ||
            other.transform.IsChildOf(player))
        {
            playerNearby = false;

            if (!isSitting && interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }
    private void UpdatePrompt()
    {
        if (interactionText == null) return;
        interactionText.text = isSitting
            ? "Press E to stand up"
            : "Press E to sit";
        interactionText.gameObject.SetActive(true);
    }
    private IEnumerator SitDown()
    {
        isBusy = true;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (playerMovement != null)
            playerMovement.enabled = false;
        yield return StartCoroutine(Fade(0f, 1f));
        if (characterController != null)
            characterController.enabled = false;
        player.position = sitPoint.position;
        player.rotation = sitPoint.rotation;
        if (characterController != null)
            characterController.enabled = true;
        isSitting = true;
        yield return StartCoroutine(Fade(1f, 0f));
        isBusy = false;
        UpdatePrompt();
    }
    private IEnumerator StandUp()
    {
        isBusy = true;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        yield return StartCoroutine(Fade(0f, 1f));
        isSitting = false;
        if (playerMovement != null)
            playerMovement.enabled = true;
        yield return StartCoroutine(Fade(1f, 0f));
        isBusy = false;
        UpdatePrompt();
    }
    private IEnumerator Fade(float start, float end)
    {
        if (blackScreen == null)
            yield break;
        blackScreen.gameObject.SetActive(true);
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