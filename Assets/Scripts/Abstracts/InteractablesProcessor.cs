using System;
using UnityEngine;
using Game.Interactables;
using Game.Ingredient;
using Game.Enums;

namespace Game.Processors
{
    public abstract class InteractablesProcessor : MonoBehaviour, IInteractable
    {
        public Transform linkedTransform;
        public Vector3 linkedUIOffset;
        public abstract InteractableType interactableType { get; }
        protected virtual float _interactionDuration {get;}

        private bool _isAvailableToInteract = true;
        private float _interactionTimer = -1f;

        public float interactionDuration { get => _interactionDuration; }

        public IIngredient ingredientInUse;
        public ProcessorUI linkedUI;

        public virtual void Start()
        {
            ProcessorUIManager.Instance.GetUIForInteractable(interactableType, out var ui);
            if(ui != null)
            {
                var go= Instantiate(ui, ProcessorUIManager.Instance.parentForUIElements);
                SetUIGameObject(go);
                SetSliderValue(0f);
            }
        }
        
        public virtual void Update()
        {
            if (_interactionTimer > 0)        
            {
                SetSliderValue(1 - (_interactionTimer / _interactionDuration));
                _interactionTimer -= Time.deltaTime;
                if (_interactionTimer <= 0)
                {
                    _interactionTimer = -1;
                    ingredientInUse.SetPreparedInProcessor(true);
                    ingredientInUse.SetProcessed();
                    SetSliderValue(1f);
                }
            }

            if (linkedUI != null)
            {
                //Place the UI every frame on screen visible position above the linked transform, with an offset
                var screenPos = Camera.main.WorldToScreenPoint(linkedTransform.position + linkedUIOffset);
                linkedUI.transform.position = screenPos;
            }
        }

        public virtual void Interact(Player player, IIngredient interactor=null)
        {
            if(!IsAvailableToInteract())   return;
            if(interactor!= null && interactor.isPrepared)  return;

            _interactionTimer = _interactionDuration;
            if(interactionDuration==0)
            {
                _interactionTimer = -1;
                interactor.SetPreparedInProcessor(true);
            }

            SetAvailableToInteract(false);

            ingredientInUse = interactor;
        }
        public virtual bool IsAvailableToInteract()
        {
            return _isAvailableToInteract;
        }

        public virtual IIngredient GetOutputGameObject()
        {
            if(ingredientInUse == null) return null;

            if(ingredientInUse.isPrepared && _interactionTimer < 0)
            {
                SetAvailableToInteract(true);
                var temp = ingredientInUse;
                ingredientInUse = null;
                temp.isPrepared = false;
                return temp;
            }
            return null;
        }
        
        public virtual bool isOutputAvailable
        {
            get
            {
                return ingredientInUse != null && ingredientInUse.isPrepared && _interactionTimer < 0;
            }
        }

        public bool isTimerBased => _interactionDuration > 0f;

        public virtual IngredientType requiredIngredientInHandForInteraction => IngredientType.None;
        public bool SetAvailableToInteract(bool available)
        {
            _isAvailableToInteract = available;
            return _isAvailableToInteract;
        }

        public void SetDetailsText(string details)
        {
            if(linkedUI != null)
            {
                linkedUI.SetTitle(details);
            }
        }

        public GameObject GetUIGameObject()
        {
            return linkedUI != null ? linkedUI.gameObject : null;
        }

        public void SetUIGameObject(GameObject uiGameObject)
        {
            linkedUI = uiGameObject.GetComponent<ProcessorUI>();
        }

        public virtual void SetSliderValue(float value)
        {
            if(linkedUI != null)
            {
                linkedUI.SetProgress(value);
            }
        }
    }
}