using System;
using UnityEngine;

public class ScoreManager : Singleton<ScoreManager>
{
    public int currentScore = 0;
    public int HighScore = 0;
    void Start()
    {
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Update()
    {
    }

    public void Reset()
    {
        currentScore = 0;
    }
    public void AddScore(float score_Float)
    {
        int score = Mathf.FloorToInt(score_Float);
        currentScore += score;
        UIScreenFactory.Instance.GetScreen<PlayerHudUI>().ShowScoreNotification(score);

        if(currentScore > HighScore)
        {
            HighScore = currentScore;
            PlayerPrefs.SetInt("HighScore", HighScore);
        }
    }
}