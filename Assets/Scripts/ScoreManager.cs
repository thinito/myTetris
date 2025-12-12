using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    int score = 0;
    int highScore = 0;


    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        scoreText.text = score.ToString();
        highScoreText.text = highScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddScore(int lines)
    {
        int points = 0;
        switch (lines)
        {
            case 1:
                points = 50;
                break;
            case 2:
                points = 100;
                break;
            case 3:
                points = 250;
                break;
            case 4:
                points = 500;
                break;
            default:
                points = lines * 200; // Bonus for more than 4 lines
                break;
        }
        score += points;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            highScoreText.text = highScore.ToString();
        }
        scoreText.text = score.ToString();
    }
}
