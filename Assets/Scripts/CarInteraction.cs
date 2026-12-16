using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;
public class CarDrivingInteraction : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text interactionText;
    public Image blackScreen;
    [Header("Car Requirements")]
    public CarHealth carHealth;
    public FuelInventory fuelInventory;
    [Header("Player")]
    public Behaviour playerMovement;
    [Header("Audio")]
    public AudioSource carAudio;
    [Header("Settings")]
    public float fadeDuration = 2f;
    public float extraBlackScreenTime = 1f;
    public float messageDuration = 2.5f;
    private bool playerNearby = false;
    private bool carFueled = false;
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
        UpdatePrompt();
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (carHealth == null || carHealth.currentHealth < carHealth.maxHealth)
            {
                ShowMessage("Repair the car completely before refuelling!");
                return;
            }
            if (carFueled)
            {
                ShowMessage("The car is already full of fuel!");
                return;
            }
            if (fuelInventory == null || !fuelInventory.hasFuelCan)
            {
                ShowMessage("You need to find a fuel can first!");
                return;
            }
            if (fuelInventory.UseFuelCan())
            {
                carFueled = true;
                ShowMessage("Car refuelled successfully!");
                Debug.Log("Car is now fully refuelled!");
            }
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (carHealth == null || carHealth.currentHealth < carHealth.maxHealth)
            {
                ShowMessage("The car is still broken! Fix it first!");
                return;
            }
            if (!carFueled)
            {
                ShowMessage("The car has no fuel! Refuel it first!");
                return;
            }
            StartCoroutine(DriveSequence());
        }
    }
    void OnTriggerEnter(Collider other)
    {
        FuelInventory foundInventory =
            other.GetComponentInParent<FuelInventory>();
        if (foundInventory == null)
            return;
        fuelInventory = foundInventory;
        playerNearby = true;
        UpdatePrompt();
    }
    void OnTriggerExit(Collider other)
    {
        FuelInventory foundInventory =
            other.GetComponentInParent<FuelInventory>();
        if (foundInventory == null || foundInventory != fuelInventory)
            return;
        playerNearby = false;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    void UpdatePrompt()
    {
        if (interactionText == null || driving)
            return;
        if (carHealth == null ||
            carHealth.currentHealth < carHealth.maxHealth)
        {
            interactionText.text = "The car needs repairs!";
        }
        else if (!carFueled)
        {
            interactionText.text = "Press F to fill up the car";
        }
        else
        {
            interactionText.text = "Press E to drive the car";
        }
        interactionText.gameObject.SetActive(true);
    }
    void ShowMessage(string message)
    {
        if (interactionText == null)
            return;
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(MessageSequence(message));
    }
    IEnumerator MessageSequence(string message)
    {
        interactionText.text = message;
        interactionText.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        messageCoroutine = null;
        if (playerNearby && !driving)
            UpdatePrompt();
        else
            interactionText.gameObject.SetActive(false);
    }
    IEnumerator DriveSequence()
    {
        driving = true;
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
        yield return new WaitForSecondsRealtime(extraBlackScreenTime);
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