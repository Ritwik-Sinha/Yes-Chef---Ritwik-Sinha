using System;
using System.Security.Cryptography;
using UnityEngine;

public class StartScreenUI : ScreenBase
{
    void Update()
    {
        if(isScreenActive && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            Debug.Log("Start Game");
            GameManager.Instance.StartGame();
        }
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