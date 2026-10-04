using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public AudioClip menuMusic;
    public AudioClip gameMusic;

    AudioSource audioSource;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        SceneManager.sceneLoaded += ChangeMusic;
    }

    void Start()
    {
        ChangeMusic(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void ChangeMusic(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "main")
        {
            audioSource.clip = menuMusic;
        }
        else if (scene.name == "home")
        {
            audioSource.clip = gameMusic;
        }

        audioSource.Play();
    }
}