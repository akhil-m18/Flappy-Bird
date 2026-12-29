
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Background Music")]
    public AudioClip backgroundMusic;

    [Header("Sound Effects")]
    public AudioClip hitSound;
    public AudioClip scoreSound;
    public AudioClip gameOverSound;

    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;

        audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
    }

    public void PlayMusic()
    {
        if (audioSource == null || backgroundMusic == null)
            return;

        audioSource.Stop();
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.volume = 0.25f;
        audioSource.Play();
    }

    public void StopMusic()
    {
        if (audioSource != null)
            audioSource.Stop();
    }

    public void PlayHit()
    {
        if (audioSource != null && hitSound != null)
            audioSource.PlayOneShot(hitSound);
    }

    public void PlayScore()
    {
        if (audioSource != null && scoreSound != null)
            audioSource.PlayOneShot(scoreSound);
    }

    public void PlayGameOver()
    {
        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);
    }
}
