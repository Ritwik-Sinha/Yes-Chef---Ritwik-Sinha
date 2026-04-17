using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHudUI : ScreenBase
{
    public TextMeshProUGUI timeRemainingText;
    public TextMeshProUGUI scoreText, highScoreText;
    public GameObject notificationGameObject;
    public TextMeshProUGUI scoreNotification;

    public Button pauseButton;

    void Start()
    {
        AddListeners();
    }

    private void AddListeners()
    {
        pauseButton.onClick.AddListener(OnPauseButtonClicked);
    }

    private void OnPauseButtonClicked()
    {
        GameManager.Instance.TogglePauseGame();
    }

    public void ShowScoreNotification(int score)
    {
        StartCoroutine(IShowScoreNotification(score));
    }
    private IEnumerator IShowScoreNotification(int score)
    {
        scoreNotification.text="Added "+score +" to score";
        notificationGameObject.SetActive(true);
        yield return new WaitForSeconds(2);
        notificationGameObject.SetActive(false);
    }

    public void SetScore(int score, int highScore)
    {
        scoreText.text = $"Current Score : {score}";
        highScoreText.text = $"High Score : {highScore}";
    }
    public void SetTime(int timeRemaining_InSecoonds)
    {
        timeRemainingText.text = $"Time Remaining : {timeRemaining_InSecoonds / 60} min {timeRemaining_InSecoonds % 60} s";
    }

    void Update()
    {
        if(isScreenActive)
        {
            SetScore(ScoreManager.Instance.currentScore, ScoreManager.Instance.HighScore);
            SetTime((int)GameManager.Instance.timeLimit);

            if(Input.GetKeyDown(KeyCode.Escape))
            {
                GameManager.Instance.TogglePauseGame();
            }
        }
    }
    public override void ShowScreen()
    {
        base.ShowScreen();
        SetScore(ScoreManager.Instance.currentScore, ScoreManager.Instance.HighScore);
    }

    public override void HideScreen()
    {
        base.HideScreen();
    }
}