using UnityEngine;
using TMPro;
using System.Collections;
public class KeyPickupUI : MonoBehaviour
{
    public TMP_Text pickupPrompt;
    public TMP_Text pickupNotification;
    private Coroutine notificationCoroutine;
    void Start()
    {
        pickupPrompt.gameObject.SetActive(false);
        pickupNotification.gameObject.SetActive(false);
    }
    public void ShowPrompt()
    {
        pickupPrompt.gameObject.SetActive(true);
    }
    public void HidePrompt()
    {
        pickupPrompt.gameObject.SetActive(false);
    }
    public void ShowPickedMessage()
    {
        if (notificationCoroutine != null)
            StopCoroutine(notificationCoroutine);
        notificationCoroutine = StartCoroutine(ShowNotification());
    }
    IEnumerator ShowNotification()
    {
        pickupNotification.gameObject.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        pickupNotification.gameObject.SetActive(false);
        notificationCoroutine = null;
    }
}