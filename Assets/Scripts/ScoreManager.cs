using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public TMP_Text scoreText;
    private int score = 0;

    void Awake()
    {
        instance = this;
    }

    public void AddPoints(int amount)
    {
        score += amount;
        scoreText.text = "" + score;
    }
}
