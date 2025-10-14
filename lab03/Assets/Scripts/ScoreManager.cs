using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private TMP_Text scoreText;
    private int score = 0;

    void Awake()
    {
        scoreText = GetComponent<TMP_Text>();

        if (scoreText == null)
        {
            Debug.LogError("ScoreManager: No TMP_Text found on this GameObject!");
        }
        else
        {
            Debug.Log("ScoreManager initialized with text: " + scoreText.text);
        }

        UpdateText();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateText();
        Debug.Log("Score updated: " + score);
    }

    void UpdateText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
