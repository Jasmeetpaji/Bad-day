using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;
public class WorkbenchInteraction : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text workbenchPrompt;
    public Image blackScreen;
    [Header("Audio")]
    public AudioSource workbenchAudio;
    [Header("Player")]
    public Behaviour playerMovement;
    public ScrapInventory scrapInventory;
    [Header("Weather")]
    public WeatherCycle weatherCycle;
    [Header("Car Health")]
    public CarHealth carHealth;
    public float healthIncrease = 20f;
    [Header("Workbench Settings")]
    public int scrapCost = 5;
    public float fadeDuration = 2f;
    public float extraBlackScreenTime = 1f;
    public float messageDuration = 2.5f;
    private bool playerNearby;
    private bool working;
    private int availableOnDay = 1;
    private Coroutine messageCoroutine;
    void Start()
    {
        if (workbenchPrompt != null)
        {
            workbenchPrompt.text = "Press E to work on the car parts";
            workbenchPrompt.gameObject.SetActive(false);
        }
        if (blackScreen != null)
        {
            Color color = blackScreen.color;
            color.a = 0f;
            blackScreen.color = color;
        }
        if (weatherCycle != null)
            availableOnDay = weatherCycle.CurrentDay;
    }
    void Update()
    {
        if (!playerNearby || working || Keyboard.current == null)
            return;
        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;
        if (scrapInventory == null)
        {
            ShowMessage("Scrap inventory is missing!");
            Debug.LogError("Assign ScrapInventory in the Inspector!");
            return;
        }
        if (scrapInventory.currentScraps < scrapCost)
        {
            ShowMessage("You need 5 scraps to work on the car!");
            return;
        }
        if (weatherCycle == null)
        {
            ShowMessage("Weather system is missing!");
            return;
        }
        if (weatherCycle.CurrentDay < availableOnDay)
        {
            ShowMessage("You've already worked on the car today!");
            return;
        }
        if (!scrapInventory.SpendScraps(scrapCost))
            return;
        availableOnDay = weatherCycle.CurrentDay + 1;
        StartCoroutine(WorkSequence());
    }
    void OnTriggerEnter(Collider other)
    {
        ScrapInventory foundInventory =
            other.GetComponentInParent<ScrapInventory>();
        if (foundInventory == null)
            return;
        playerNearby = true;
        if (workbenchPrompt != null && !working)
        {
            workbenchPrompt.text = "Press E to work on the car parts";
            workbenchPrompt.gameObject.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        ScrapInventory foundInventory =
            other.GetComponentInParent<ScrapInventory>();
        if (foundInventory == null)
            return;
        playerNearby = false;
        if (workbenchPrompt != null)
            workbenchPrompt.gameObject.SetActive(false);
    }
    void ShowMessage(string message)
    {
        if (workbenchPrompt == null)
            return;
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(MessageSequence(message));
    }
    IEnumerator MessageSequence(string message)
    {
        workbenchPrompt.text = message;
        workbenchPrompt.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        if (playerNearby && !working)
            workbenchPrompt.text = "Press E to work on the car parts";
        else
            workbenchPrompt.gameObject.SetActive(false);
        messageCoroutine = null;
    }
    IEnumerator WorkSequence()
    {
        working = true;
        if (workbenchPrompt != null)
            workbenchPrompt.gameObject.SetActive(false);
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            blackScreen.transform.SetAsLastSibling();
            yield return StartCoroutine(Fade(0f, 1f));
        }
        if (workbenchAudio != null && workbenchAudio.clip != null)
        {
            workbenchAudio.Play();
            yield return new WaitForSecondsRealtime(
                workbenchAudio.clip.length
            );
        }
        else
        {
            Debug.LogWarning("Workbench audio is not assigned!");
            yield return new WaitForSecondsRealtime(2f);
        }
        if (carHealth != null)
            carHealth.AddHealth(healthIncrease);
        else
            Debug.LogError("CarHealth is not assigned!");
        yield return new WaitForSecondsRealtime(extraBlackScreenTime);
        if (blackScreen != null)
            yield return StartCoroutine(Fade(1f, 0f));
        if (playerMovement != null)
            playerMovement.enabled = true;
        working = false;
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