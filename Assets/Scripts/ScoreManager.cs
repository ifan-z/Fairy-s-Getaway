using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private float score;
    public float scoreMultiplier;

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            score += scoreMultiplier * Time.deltaTime;
            scoreText.text = ((int)score).ToString();
        }
    }

    public void addScore(float val)
    {
        score += val;
    }
}
