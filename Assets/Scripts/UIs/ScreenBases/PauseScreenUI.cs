using System;
using UnityEngine;
using UnityEngine.UI;

public class PauseScreenUI : ScreenBase
{
    public Button quitButton;

    public void Start()
    {
        AddListeners();
    }
    void AddListeners()
    {
        quitButton.onClick.AddListener(OnQuitButtonClicked);
    }

    private void OnQuitButtonClicked()
    {
        Application.Quit();
    }

    public override void ShowScreen()
    {
        base.ShowScreen();
    }

    public override void HideScreen()
    {
        base.HideScreen();
    }
}