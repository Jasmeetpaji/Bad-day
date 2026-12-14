using UnityEngine;
using TMPro;
public class ScrapInventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    public int maxScraps = 5;
    public int currentScraps = 0;
    [Header("UI")]
    public TMP_Text scrapCounterText;
    void Start()
    {
        UpdateUI();
    }
    public bool TryCollectScrap()
    {
        if (currentScraps >= maxScraps)
        {
            Debug.Log("Inventory full!");
            return false;
        }
        currentScraps++;
        UpdateUI();
        Debug.Log("Scraps: " + currentScraps + "/" + maxScraps);
        return true;
    }
    public bool SpendScraps(int amount)
    {
        if (currentScraps < amount)
            return false;
        currentScraps -= amount;
        UpdateUI();
        return true;
    }
    void UpdateUI()
    {
        if (scrapCounterText != null)
        {
            scrapCounterText.text =
                "Scraps: " + currentScraps + "/" + maxScraps;
        }
    }
}