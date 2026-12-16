using UnityEngine;
using TMPro;
using System.Collections;
public class FuelUnlockMessage : MonoBehaviour
{
    public CarHealth carHealth;
    public TMP_Text interactionText;
    private bool alreadyNotified;
    void Update()
    {
        if (alreadyNotified || carHealth == null)
            return;
        if (carHealth.currentHealth >= carHealth.maxHealth)
        {
            alreadyNotified = true;
            StartCoroutine(ShowRepairMessage());
        }
    }
    IEnumerator ShowRepairMessage()
    {
        if (interactionText != null)
        {
            interactionText.text =
                "Car fully repaired! Now find fuel.";
            interactionText.gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(4f);
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
}