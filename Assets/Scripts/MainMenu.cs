using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private Animator chaseAnimator;
    static private float transitionTime = 0.5f;
    private WaitForSeconds waitDelay = new WaitForSeconds(transitionTime);
    public AudioClip soundEffect; 
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayGame()
    {
        StartCoroutine(TransitionRoutine());
    }

    private IEnumerator TransitionRoutine()
    {
        audioSource.PlayOneShot(soundEffect);
        chaseAnimator.SetTrigger("StartChase");
        yield return waitDelay;
        yield return waitDelay;
        transitionAnimator.SetTrigger("StartFadeOut");
        // Wait for the animation duration to complete
        yield return waitDelay;

        // Load the new scene asynchronously in the background
        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);

        // Hold execution until the target scene completely finishes loading
        while (!operation.isDone)
        {
            yield return null;
        }

        // Trigger the fade-in animation for the new scene
        transitionAnimator.SetTrigger("StartFadeIn");
    }
}
