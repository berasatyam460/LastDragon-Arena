using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;


    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip gameplayMusic;
    [SerializeField]AudioClip startGameClip;

  


    void Awake()
    {

        instance = this;
        GameManager.OnGameStateChange += OnGameStateChanged;
    }



    void OnDestroy()
    {
       
            GameManager.OnGameStateChange -= OnGameStateChanged;
    }

  

    void OnGameStateChanged(GameState state)
    {
        
        switch (state)
        {
            case GameState.Menu:
                
                PlayMusic(menuMusic);
                break;

            case GameState.Playing:
               
                PlayMusic(gameplayMusic);
                break;

            case GameState.GameOver:
                StopMusic();
                break;
        }
    }

    void PlayMusic(AudioClip clip)
    {
      

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    void StopMusic()
    {
        musicSource.Stop();
    }

   

    public void PlayOneShot(AudioSource source,AudioClip clip)
    {
        if (!clip) return;
        source.PlayOneShot(clip);
    }
    public void PlayStartGameClip()
    {
        if (!startGameClip) return;
        musicSource.PlayOneShot(startGameClip);
    }
   
    public void PlayLoop(AudioSource source,AudioClip clip)
    {
        if (!clip) return;

        if (source.clip == clip && source.isPlaying)
            return;

        source.clip = clip;
        source.loop = true;
        source.Play();
    }

    public void StopLoop(AudioSource source)
    {
        if (source.isPlaying)
            source.Stop();
    }

   
}
