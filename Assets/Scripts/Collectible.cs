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
    private float radius = 0.4f;
    private float moveDist = 1f;
    public float maxY = 1.75f;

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
        } else
        {
            Vector3 newpos = transform.position;
            float randomSide = Random.Range(-1, 1);
            if ((randomSide > 0 && newpos.y + moveDist < 1.85 - moveDist/2) || newpos.y - moveDist > -maxY + moveDist/2)
            {
                newpos.y += moveDist;
            } else
            {
                newpos.y -= moveDist;
            }
            transform.position = newpos;
        }
    }
}
