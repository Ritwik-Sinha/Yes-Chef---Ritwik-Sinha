using System;
using System.Collections.Generic;
using Game.Enums;
using Game.Ingredient;
using UnityEngine;

public class Window : MonoBehaviour
{
    [SerializeField] private Transform linkedTransform;
    private List<IngredientType> acceptedIngredients;

    public List<IIngredient> ingredientsReceived;
    [SerializeField]private Vector3 linkedUIOffset;

    private float timeWindowBecameActive;

    public ProcessorUI linkedUI;
    
    public event Action<Window> OnWindowCleared;
    
    public virtual void Start()
    {
        ingredientsReceived ??= new List<IIngredient>();
        acceptedIngredients ??= new List<IngredientType>();

        var ui=ProcessorUIManager.Instance.windowUIElementPrefab;
        if(ui != null)
        {
            var go= Instantiate(ui, ProcessorUIManager.Instance.parentForUIElements);
            linkedUI = go.GetComponent<ProcessorUI>();
            go.gameObject.SetActive(true);
        }
    }
    
    public virtual void Update()
    {
        if (linkedUI != null)
        {
            if(isWindowCleared)
            {
                linkedUI.SetTitle("<color=green>Window Cleared, respawning in 5s </color>");    
                linkedUI.SetProgress(1);
                return;
            }

            //Place the UI every frame on screen visible position above the linked transform, with an offset
            var screenPos = Camera.main.WorldToScreenPoint(linkedTransform.position + linkedUIOffset);
            linkedUI.transform.position = screenPos;

            var acceptedText = acceptedIngredients != null && acceptedIngredients.Count > 0
                ? string.Join(", ", acceptedIngredients)
                : "None";
            var completedText = ingredientsReceived != null && ingredientsReceived.Count > 0
                ? string.Join(", ", ingredientsReceived.ConvertAll(i => i.ingredientType.ToString()))
                : "None";

            linkedUI.SetTitle("Order Left: " + acceptedText + "\n Order Completed: " + completedText +"\n Time until opened: "+(int)(Time.time-timeWindowBecameActive));
            
            var totalAccepted = acceptedIngredients?.Count ?? 0;
            var totalReceived = ingredientsReceived?.Count ?? 0;
            if(totalAccepted > 0)
            {
                linkedUI.SetProgress((float)totalReceived / totalAccepted);
            }
            else
            {
                linkedUI.SetProgress(0f);
            }
        }
    }
    
    public void SetAcceptedIngredients(List<IngredientType> ingredients)
    {
        acceptedIngredients = ingredients ?? new List<IngredientType>();
        ingredientsReceived ??= new List<IIngredient>();
        timeWindowBecameActive = Time.time;

        var acceptedText = acceptedIngredients.Count > 0
            ? string.Join(", ", acceptedIngredients)
            : "None";
        var completedText = ingredientsReceived.Count > 0
            ? string.Join(", ", ingredientsReceived.ConvertAll(i => i.ingredientType.ToString()))
            : "None";

        linkedUI.SetTitle("Order Left: " + acceptedText + "\n Order Completed: " + completedText);
        linkedUI.SetProgress(0f);
        isWindowCleared=false;
    }

    public void ReceiveIngredient(IIngredient ingredient)
    {
        if(acceptedIngredients.Contains(ingredient.ingredientType))
        {
            // Check if we haven't reached the total limit
            if(ingredientsReceived.Count >= acceptedIngredients.Count)
                return;
            
            // Check if we haven't exceeded this ingredient type limit
            int acceptedCount = acceptedIngredients.FindAll(i => i == ingredient.ingredientType).Count;
            int receivedCount = ingredientsReceived.FindAll(i => i.ingredientType == ingredient.ingredientType).Count;
            
            if(receivedCount >= acceptedCount)
                return;
            
            ingredientsReceived.Add(ingredient);
            Destroy(ingredient.thisGameObject);
            CheckIfOrderComplete();
        }
    }
    public bool CanReceiveIngredient(IIngredient ingredient)
    {
        if(ingredient == null)
            return false;

        if(!acceptedIngredients.Contains(ingredient.ingredientType))
            return false;
        
        // Check if we haven't reached the total limit
        if(ingredientsReceived.Count >= acceptedIngredients.Count)
            return false;
        
        // Check if we haven't exceeded this ingredient type limit
        int acceptedCount = acceptedIngredients.FindAll(i => i == ingredient.ingredientType).Count;
        int receivedCount = ingredientsReceived.FindAll(i => i.ingredientType == ingredient.ingredientType).Count;
        
        return receivedCount < acceptedCount;
    }

    private void CheckIfOrderComplete()
    {
        // Check if we have all required ingredient types
        foreach(var ingredient in acceptedIngredients)
        {
            if(!ingredientsReceived.Exists(i => i.ingredientType == ingredient))
            {
                return;
            }
        }
        
        // Check if counts match for each ingredient type
        foreach(var ingredientType in acceptedIngredients)
        {
            int acceptedCount = acceptedIngredients.FindAll(i => i == ingredientType).Count;
            int receivedCount = ingredientsReceived.FindAll(i => i.ingredientType == ingredientType).Count;
            
            if(acceptedCount != receivedCount)
            {
                return;
            }
        }
        
        // All ingredients received with correct counts
        float totalScore = 0;
        foreach(var ingredient in ingredientsReceived)
        {
            totalScore += ingredient.scoreValue;
        }
        totalScore -= (float)(Time.time - timeWindowBecameActive);

        ScoreManager.Instance.AddScore(totalScore);
        ClearWindow();
    }

    private bool isWindowCleared;
    public void ClearWindow()
    {
        ingredientsReceived ??= new List<IIngredient>();
        ingredientsReceived.Clear();
        isWindowCleared=true;
        OnWindowCleared?.Invoke(this);
    }
    
}