using System.Collections;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public GameObject scoreController;
    public ScoreManager score;
    private GameObject player;
    [SerializeField] private float starScore;
    public AudioClip soundEffect; 
    private AudioSource audioSource;
    [SerializeField] private Animator collectAnimator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        scoreController = GameObject.FindGameObjectWithTag("Score Manager");
        if (scoreController)
        {
            score = scoreController.GetComponent<ScoreManager>();
        }
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            audioSource.PlayOneShot(soundEffect);
            score.addScore(starScore);
            collectAnimator.SetTrigger("CollectStar");
        } else if (collision.tag == "Border")
        {
            Destroy(this.gameObject);
        }
    }
}
