using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource src;
    public AudioSource musicSrc;
    public static AudioManager Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySound(AudioClip clip)
    {
        if (src == null || clip == null)
        {
            return;
        }

        src.PlayOneShot(clip);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSrc == null || clip == null)
        {
            return;
        }

        musicSrc.clip = clip;
        musicSrc.Play();
    }

    public void StopMusic()
    {
        if (musicSrc != null)
        {
            musicSrc.Stop();
        }

        if (src != null)
        {
            src.Stop();
        }
    }
}
