using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public class CollisionHandler : MonoBehaviour
{
    //private int firstScene = 0;
    [SerializeField] private float delayInSeconds = 1.2f;

    // reference
    [SerializeField] AudioClip successClip;
    [SerializeField] AudioClip crashClip;
    [SerializeField] ParticleSystem explosionPS;
    [SerializeField] ParticleSystem successPS;

    AudioSource audioSource;

    // state
    bool isControllable = true;
    bool isLoading = false; 
    bool isCollidable = true;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        RespondToDebugKeys();
    }

    private void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame && !isLoading)
        {
            isLoading = true;
            LoadNextLevel();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        { 
            isCollidable = !isCollidable;
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable || !isCollidable) { return; }
        
        switch (other.gameObject.tag)
        {
            case "Friendly":
                //Debug.Log("friendly hit");
                break;
            //case "Fuel":
            //    Debug.Log("Obtained fuled");
                //break;
            case "Finish":
                StartSuccessSequence();
                break;
            default:
                StartCrashSequence();
                break;
        }
    }

    private void StartCrashSequence()
    {
        explosionPS.Play();
        isControllable = false;
        audioSource.Stop();
        Invoke("RestartLevel", delayInSeconds);
        GetComponent<Movement>().enabled = false;
        audioSource.PlayOneShot(crashClip);
    }

    private void StartSuccessSequence()
    {
        successPS.Play();
        Invoke("LoadNextLevel", delayInSeconds);
        audioSource.Stop();
        GetComponent<Movement>().enabled = false;
        audioSource.PlayOneShot(successClip);
        isControllable = false;
    }

    private void RestartLevel()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }
    private void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;
        int totalScenesInBuild = SceneManager.sceneCountInBuildSettings;

        if (nextSceneIndex == totalScenesInBuild)
        {
            nextSceneIndex = 0;
        }

        SceneManager.LoadScene(nextSceneIndex);
    }
}
