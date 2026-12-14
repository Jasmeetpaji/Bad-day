using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class ScrapPickup : MonoBehaviour
{
    public TMP_Text interactionText;
    private ScrapInventory inventory;
    private bool playerNearby;
    void Start()
    {
        Debug.Log("ScrapPickup is running on: " + gameObject.name);
        if (interactionText == null)
            Debug.LogError("SCRAP ERROR: Interaction Text is not assigned!", this);
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!playerNearby)
            return;
        if (Keyboard.current == null)
            return;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E pressed near scrap!");
            if (inventory == null)
            {
                Debug.LogError("SCRAP ERROR: Player has no ScrapInventory!");
                return;
            }
            if (inventory.TryCollectScrap())
            {
                Debug.Log("SCRAP COLLECTED!");
                Destroy(gameObject);
            }
            else
            {
                interactionText.text = "Your scrap inventory is full!";
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered scrap trigger: " + other.name);
        if (!other.CompareTag("Player"))
            return;
        inventory = other.GetComponent<ScrapInventory>();
        if (inventory == null)
            inventory = other.GetComponentInParent<ScrapInventory>();
        if (inventory == null)
        {
            Debug.LogError("SCRAP ERROR: ScrapInventory not found on Player!");
            return;
        }
        playerNearby = true;
        if (interactionText != null)
        {
            interactionText.text = "Press E to collect scrap";
            interactionText.gameObject.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        playerNearby = false;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
}