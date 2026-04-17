using System;
using UnityEngine;
using Game.Interactables;
using System.Collections.Generic;
using Game.Ingredient;
using Game.Enums;

namespace Game.Processors
{
    public class StoveCollection : InteractablesProcessor
    {
        public override InteractableType interactableType => InteractableType.StoveCollection;
        public override IngredientType requiredIngredientInHandForInteraction => IngredientType.Meat;


        [SerializeField] private List<Stove> stoves;

        public override void Start()
        {
            var go= new GameObject("StoveCollectionUI");
            go.AddComponent<ProcessorUI>();
            go.transform.SetParent(ProcessorUIManager.Instance.parentForUIElements);
            SetUIGameObject(go);
            go.SetActive(false);

            foreach (var stove in stoves)
            {
                stove.linkedUI.transform.SetParent(go.transform);
                stove.linkedUI.gameObject.SetActive(true);
            }
        }

        public override void Interact(Player player, IIngredient interactor=null)
        {
            foreach (var stove in stoves)
            {
                if(stove.IsAvailableToInteract() && stove.requiredIngredientInHandForInteraction == player.ingredientInHand?.ingredientType)
                {
                    stove.Interact(player, interactor);
                    return;
                }
                else if(stove.isOutputAvailable && player.ingredientInHand == null)
                {
                    stove.Interact(player, interactor);
                    return;
                }
            }
        }
        public override bool IsAvailableToInteract()
        {
            foreach (var stove in stoves)
            {
                if (stove.IsAvailableToInteract())
                {
                    return true;
                }
            }
            return false;
        }
        public override bool isOutputAvailable
        {
            get
            {
                foreach (var stove in stoves)
                {
                    if (stove.isOutputAvailable)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public override IIngredient GetOutputGameObject()
        {
            if(!isOutputAvailable) return null;
            
            foreach (var stove in stoves)
            {
                if(stove.isOutputAvailable)
                {
                    var output = stove.GetOutputGameObject();
                    if (output != null)
                    {
                        return output;
                    }
                }
            }
            return null;
        }
    }
}