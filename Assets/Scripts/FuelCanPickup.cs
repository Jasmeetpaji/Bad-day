using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
public class FuelCanPickup : MonoBehaviour
{
    [Header("References")]
    public TMP_Text interactionText;
    public CarHealth carHealth;
    private FuelInventory fuelInventory;
    private bool playerNearby;
    private bool messageShowing;
    void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!playerNearby || fuelInventory == null ||
            Keyboard.current == null || messageShowing)
            return;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (carHealth == null ||
                carHealth.currentHealth < carHealth.maxHealth)
            {
                StartCoroutine(ShowMessage(
                    "Fix the car completely before collecting fuel!"
                ));
                return;
            }
            if (fuelInventory.CollectFuelCan())
            {
                interactionText.gameObject.SetActive(false);
                Destroy(gameObject);
            }
            else
            {
                StartCoroutine(ShowMessage(
                    "You already have a fuel can!"
                ));
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        FuelInventory found =
            other.GetComponentInParent<FuelInventory>();
        if (found == null) return;
        fuelInventory = found;
        playerNearby = true;
        UpdatePrompt();
    }
    void OnTriggerExit(Collider other)
    {
        FuelInventory found =
            other.GetComponentInParent<FuelInventory>();
        if (found == null || found != fuelInventory) return;
        playerNearby = false;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    void UpdatePrompt()
    {
        if (interactionText == null) return;

        if (carHealth == null ||
            carHealth.currentHealth < carHealth.maxHealth)
        {
            interactionText.text =
                "Fix the car completely before collecting fuel!";
        }
        else
        {
            interactionText.text = "Press E to pick up fuel can";
        }
        interactionText.gameObject.SetActive(true);
    }
    IEnumerator ShowMessage(string message)
    {
        messageShowing = true;
        if (interactionText != null)
        {
            interactionText.text = message;
            interactionText.gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(3f);
        messageShowing = false;
        if (playerNearby)
            UpdatePrompt();
        else if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
}