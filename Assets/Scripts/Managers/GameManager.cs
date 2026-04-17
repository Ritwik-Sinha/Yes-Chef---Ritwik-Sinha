using System;
using System.Collections;
using System.Collections.Generic;
using Game.Enums;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public List<Window> windowsInScene;

    public float timeLimit = 3*60f;
    private bool isGameEnded = false;
    
    public bool isGameStarted = false;
    void Start()
    {
        timeLimit = 3*60f;
        isGameEnded = false;
        isGameStarted = false;
    }

    public void StartGame()
    {
        isGameStarted = true;
        UIScreenFactory.Instance.GetScreen<StartScreenUI>().HideScreen();
        UIScreenFactory.Instance.GetScreen<PlayerHudUI>().ShowScreen();

        InitializeAllWindowsAtStart();
        SubscribeToWindowEvents();
    }
    private void SubscribeToWindowEvents()
    {
        foreach (var window in windowsInScene)
        {
            window.OnWindowCleared += HandleWindowCleared;
        }
    }

    public void InitializeAllWindowsAtStart()
    {
        foreach (var window in windowsInScene)
        {
            FillInWindowWithOrder(window);
        }
    }

    public void FillInWindowWithOrder(Window window)
    {
        var possibleIngredients = new List<IngredientType>{IngredientType.CookedMeat, IngredientType.Cheese, IngredientType.ChoppedVegetables};
        
        var random = UnityEngine.Random.value;
        if (random < 0.5f)
        {
            // Select 2 ingredients, duplication possible
            var ingredient1 = possibleIngredients[UnityEngine.Random.Range(0, possibleIngredients.Count)];
            var ingredient2 = possibleIngredients[UnityEngine.Random.Range(0, possibleIngredients.Count)];
            window.SetAcceptedIngredients(new List<IngredientType> { ingredient1, ingredient2 });
        }
        else
        {
            // Select 3 ingredients, duplication possible
            var ingredient1 = possibleIngredients[UnityEngine.Random.Range(0, possibleIngredients.Count)];
            var ingredient2 = possibleIngredients[UnityEngine.Random.Range(0, possibleIngredients.Count)];
            var ingredient3 = possibleIngredients[UnityEngine.Random.Range(0, possibleIngredients.Count)];
            window.SetAcceptedIngredients(new List<IngredientType> { ingredient1, ingredient2, ingredient3 });
        }
    }

    private void HandleWindowCleared(Window window)
    {
        StartCoroutine(RespawnOrder(window));
    }

    private IEnumerator RespawnOrder(Window window)
    {
        yield return new WaitForSeconds(5f);
        if (!isGameEnded)
        {
            FillInWindowWithOrder(window);
        }
    }

    void Update()
    {
        if(!isGameStarted) return;

        timeLimit -= Time.deltaTime;
        if(timeLimit <= 0)
        {
            EndGame();
        }
    }

    void EndGame()
    {
        isGameEnded = true;
        StopAllCoroutines();
        ScoreManager.Instance.Reset();
        foreach(var window in windowsInScene)
        {
            window.ClearWindow();
        }
        UIScreenFactory.Instance.GetScreen<EndScreenUI>().ShowScreen();
        UIScreenFactory.Instance.GetScreen<PlayerHudUI>().HideScreen();
    }

    public void TogglePauseGame()
    {
        if (isGameEnded) return;

        Time.timeScale = Time.timeScale == 0 ? 1 : 0;

        if(Time.timeScale == 0)
        {
            UIScreenFactory.Instance.GetScreen<PauseScreenUI>().ShowScreen();
        }
        else
        {
            UIScreenFactory.Instance.GetScreen<PauseScreenUI>().HideScreen();
        }
    }
}