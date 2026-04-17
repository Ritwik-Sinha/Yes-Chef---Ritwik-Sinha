using System;
using System.Collections.Generic;
using Game.Enums;
using UnityEngine;

public class ProcessorUIManager : Singleton<ProcessorUIManager>
{
    [Serializable]
    public class InteractableUI
    {
        public InteractableType interactableType;
        public GameObject uiElement;
    }

    public List<InteractableUI> interactableUIs;
    public GameObject windowUIElementPrefab;
    public Transform parentForUIElements;

    public void GetUIForInteractable(InteractableType type, out GameObject uiElement)
    {
        foreach (var interactableUI in interactableUIs)
        {
            if (interactableUI.interactableType == type)
            {
                uiElement = interactableUI.uiElement;
                return;
            }
        }
        uiElement = null;
    }
}