using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreenUI : ScreenBase
{
    public Button quitButton;
    public Button restartButton;

    public TextMeshProUGUI scoreText, highScoreText;

    public void Start()
    {
        AddListeners();
    }
    void AddListeners()
    {
        quitButton.onClick.AddListener(OnQuitButtonClicked);
        restartButton.onClick.AddListener(OnRestartButtonClicked);
    }

    private void OnQuitButtonClicked()
    {
        Application.Quit();
    }

    private void OnRestartButtonClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SetScore(int score, int highScore)
    {
        scoreText.text = $"Current Score : {score}";
        highScoreText.text = $"High Score : {highScore}";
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