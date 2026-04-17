using System;
using UnityEngine;
using Game.Interactables;
using Game.Enums;
using Game.Ingredient;

namespace Game.Processors
{
    public class Trash : InteractablesProcessor
    {
        [SerializeField] private float durationToComplete = 0f;
        protected override float _interactionDuration => durationToComplete;
        public override InteractableType interactableType => InteractableType.Trash;
        public override IngredientType requiredIngredientInHandForInteraction => IngredientType.Any;

        public override void Start()
        {
            base.Start();
            SetDetailsText("Trash : Press E to discard the ingredient in hand");
        }
        public override void Interact(Player player, IIngredient interactor=null)
        {
            if(player.ingredientInHand != null)
            {
                var obj = player.ingredientInHand;
                player.ingredientInHand = null;
                obj.Dispose();
            }
        }
    }
}