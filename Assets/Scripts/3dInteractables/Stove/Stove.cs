using System;
using UnityEngine;
using Game.Interactables;
using Game.Enums;
using Game.Ingredient;

namespace Game.Processors
{
    public class Stove : InteractablesProcessor
    {
        [SerializeField] private float durationToComplete = 6f;
        [SerializeField] private Transform dropPoint;
        protected override float _interactionDuration => durationToComplete;

        public override InteractableType interactableType => InteractableType.Stove;
        public override IngredientType requiredIngredientInHandForInteraction => IngredientType.Meat;

        public override void Start()
        {
            base.Start();
            SetDetailsText("Stove : Press E to place Meat on the stove and start cooking");
        }

        public override void Interact(Player player, IIngredient interactor=null)
        {
            if(player.ingredientInHand != null && player.ingredientInHand.ingredientType == requiredIngredientInHandForInteraction)
            {
                if(IsAvailableToInteract())
                {
                    base.Interact(player, interactor);
                    interactor.Drop(player, dropPoint);
                }
            }
            else if(isOutputAvailable && player.ingredientInHand == null)
            {
                var obj = GetOutputGameObject();
                obj.PickUp(player, player.handTransform);
            }
        }
        public override IIngredient GetOutputGameObject()
        {
            if(ingredientInUse != null)
            {
                ingredientInUse.ingredientType = IngredientType.CookedMeat;
            }
            return base.GetOutputGameObject();
        }
        public override void Update()
        {
            base.Update();

            if(ingredientInUse!=null)
                SetDetailsText("Stove : Press E to collect cooked meat after timer is over");
            else
                SetDetailsText("Stove : Press E to place Meat on the stove and start cooking, after collecting it from refrigerator");
        }
    }
}