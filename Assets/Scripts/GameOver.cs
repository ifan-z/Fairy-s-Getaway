using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GameObject gameOverPanel;
    public AudioClip soundEffect; 
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") == null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void Restart()
    {
        Debug.Log("restart!");
        StartCoroutine(DoRestart());
    }

    private IEnumerator DoRestart(){
		audioSource.PlayOneShot(soundEffect);

		yield return new WaitForSeconds(0.5f);

		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	
	}
}
