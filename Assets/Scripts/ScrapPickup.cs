using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class ScrapPickup : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text interactionText;
    private ScrapInventory inventory;
    private bool playerNearby = false;
    void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        else
            Debug.LogError("ScrapPickup: Assign Interaction Text!", this);
    }
    void Update()
    {
        if (!playerNearby || inventory == null || Keyboard.current == null)
            return;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (inventory.TryCollectScrap())
            {
                Debug.Log("Scrap collected!");
                playerNearby = false;
                if (interactionText != null)
                    interactionText.gameObject.SetActive(false);
                Destroy(gameObject);
            }
            else
            {
                ShowText("Your inventory is full!");
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        ScrapInventory foundInventory =
            other.GetComponentInParent<ScrapInventory>();
        if (foundInventory == null)
            return;
        inventory = foundInventory;
        playerNearby = true;
        ShowText(
            inventory.currentScraps >= inventory.maxScraps
            ? "Your inventory is full!"
            : "Press E to collect scrap"
        );
        Debug.Log("Player entered scrap area.");
    }
    void OnTriggerExit(Collider other)
    {
        ScrapInventory foundInventory =
            other.GetComponentInParent<ScrapInventory>();
        if (foundInventory == null || foundInventory != inventory)
            return;
        playerNearby = false;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    void ShowText(string message)
    {
        if (interactionText == null)
            return;
        interactionText.text = message;
        interactionText.gameObject.SetActive(true);
    }
}