using UnityEngine;

namespace Game.Interactables
{
    public interface IUIInteractable
    {
        public float interactionDuration { get; }
        public bool isTimerBased { get; }
        public GameObject GetUIGameObject();
        public void SetUIGameObject(GameObject uiGameObject);
        public void SetDetailsText(string details);
        public void SetSliderValue(float value);
    }
}