using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip theme_calm; // no 1
    public AudioClip theme_start; // no 2
    public AudioClip theme_main; // no 3

    public Transform player;

    private AudioSource audioSource;
    private float time_last = 0f;
    private int cur_song = 0;
    private int next_song = 1;

    private HeatController heat_controller;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        heat_controller = player.GetComponent<HeatController>();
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
        float heat = Mathf.Clamp01(heat_controller.currentHeat);
        if(heat<=0.25f) next_song = 1;
        else if(heat<=0.7f) next_song = 0;
        else if(cur_song!=3) next_song = 2;
        else next_song = 3;

        if ((cur_song==2)&&(next_song==2)) next_song = 3;

        if (((cur_song==0)&&(Time.time-time_last>78.6f)) || ((cur_song==1)&&(Time.time-time_last>69.95f)) || ((cur_song==2)&&(Time.time-time_last>78.6f)) || ((cur_song==3)&&(Time.time-time_last>69.95f)))
        {
            if (next_song==1)
            {
                audioSource.PlayOneShot(theme_calm);
                time_last = Time.time;
                cur_song = next_song;
            }
            else if (next_song==2)
            {
                audioSource.PlayOneShot(theme_start);
                time_last = Time.time;
                cur_song = next_song;
            }
            else if (next_song==3)
            {
                audioSource.PlayOneShot(theme_main);
                time_last = Time.time;
                cur_song = next_song;
            }
        }
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }
}