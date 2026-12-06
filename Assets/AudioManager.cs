using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip theme_start;

    private AudioSource audioSource;
    private float time_last = 0f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    //private void Start()
    //{
    //    if (backgroundMusic != null)
    //    {
    //        audioSource.clip = backgroundMusic;
    //        audioSource.loop = true;
    //        audioSource.Play();
    //    }
    //}

    void Update()
    {
        if ((Time.time-time_last)>=78.545455f)
        {
            //audioSource.clip = theme_start;
            //audioSource.loop = false;
            audioSource.PlayOneShot(theme_start);
            time_last = Time.time;
        }
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }
}