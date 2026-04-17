using System;
using UnityEngine;
using Game.Interactables;
using Game.Ingredient;
using Game.Enums;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    public Transform handTransform;

    public IIngredient ingredientInHand;
    
    public List<IInteractable> closestInteractables;
    [HideInInspector] public List<Window> closestWindowInteractables;
    void Start()
    {
        closestInteractables = new List<IInteractable>();
        closestWindowInteractables = new List<Window>();
    }

    void OnTriggerEnter(Collider other)
    {
        if( other.gameObject.layer == LayerMask.NameToLayer("Interactable") && other.TryGetComponent(out IInteractable interactable))
        {
            Debug.Log("Player entered interactable trigger: " + other.gameObject.name);
            interactable.GetUIGameObject()?.SetActive(true);
            
            if(interactable.IsAvailableToInteract() && ( interactable.requiredIngredientInHandForInteraction == IngredientType.None
            || interactable.requiredIngredientInHandForInteraction == IngredientType.Any 
            || (ingredientInHand!=null && interactable.requiredIngredientInHandForInteraction == ingredientInHand.ingredientType)))
            {
                Debug.Log("Closest interactable set to: " + other.gameObject.name);
                if (!closestInteractables.Contains(interactable))
                    closestInteractables.Add(interactable);
            }
            else if( interactable.isOutputAvailable && ingredientInHand == null)
            {
                Debug.Log("Closest interactable with available output set to: " + other.gameObject.name);
                if (!closestInteractables.Contains(interactable))
                    closestInteractables.Add(interactable);
            }   
        }
        else if(other.gameObject.CompareTag("Window") && other.TryGetComponent(out Window windowInteractable))
        {
            windowInteractable.linkedUI.transform.localScale=new Vector3(1.25f,1.25f,1.25f);
            if (!closestWindowInteractables.Contains(windowInteractable))
                closestWindowInteractables.Add(windowInteractable);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Interactable") && other.TryGetComponent(out IInteractable interactable))
        {
            Debug.Log("Player exited interactable trigger: " + other.gameObject.name);
            interactable.GetUIGameObject()?.SetActive(false);
            closestInteractables.Remove(interactable);
        }
        else if(other.gameObject.CompareTag("Window") && other.TryGetComponent(out Window windowInteractable))
        {
            windowInteractable.linkedUI.transform.localScale=new Vector3(1,1,1);
            // windowInteractable.linkedUI.gameObject.SetActive(false);
            closestWindowInteractables.Remove(windowInteractable);
        }
    }
}