using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class RadioController : MonoBehaviour
{
    [Header("Radio Audio")]
    public AudioSource radioAudio;
    [Header("3 Song Slots")]
    public AudioClip song1;
    public AudioClip song2;
    public AudioClip song3;
    [Header("UI")]
    public TMP_Text interactionText;
    private AudioClip[] songs;
    private int currentSong = 0;
    private bool radioOn = false;
    private bool playerNearby = false;
    void Start()
    {
        songs = new AudioClip[] { song1, song2, song3 };
        if (radioAudio != null)
            radioAudio.Stop();
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!playerNearby || Keyboard.current == null)
            return;
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ToggleRadio();
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            ChangeSong();
        }
    }
    void ToggleRadio()
    {
        if (radioAudio == null)
            return;
        if (radioOn)
        {
            radioAudio.Stop();
            radioOn = false;
            ShowMessage("Radio OFF");
        }
        else
        {
            PlayCurrentSong();
            radioOn = true;
            ShowMessage("Radio ON");
        }
    }
    void ChangeSong()
    {
        currentSong++;
        if (currentSong >= songs.Length)
            currentSong = 0;
        if (radioOn)
            PlayCurrentSong();
        ShowMessage("Song " + (currentSong + 1) + " selected");
    }
    void PlayCurrentSong()
    {
        if (songs[currentSong] == null)
        {
            Debug.LogWarning("This song slot is empty!");
            return;
        }
        radioAudio.clip = songs[currentSong];
        radioAudio.Play();
    }
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        playerNearby = true;
        if (interactionText != null)
        {
            interactionText.text =
                "Press R to turn radio ON/OFF\nPress Q to change song";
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
    void ShowMessage(string message)
    {
        if (interactionText == null)
            return;
        interactionText.text = message;
    }
}