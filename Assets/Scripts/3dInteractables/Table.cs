using System;
using UnityEngine;
using Game.Interactables;
using Game.Enums;
using Game.Ingredient;

namespace Game.Processors
{
    public class Table : InteractablesProcessor
    {
        [SerializeField] private float durationToComplete = 2f;
        [SerializeField] private Transform dropPoint;
        protected override float _interactionDuration => durationToComplete;

        public override InteractableType interactableType => InteractableType.Table;
        public override IngredientType requiredIngredientInHandForInteraction => IngredientType.Vegetables;

        public override void Start()
        {
            base.Start();
            SetDetailsText("Table : Press E to place Vegetables to start chopping");
        }

        public override void Interact(Player player, IIngredient interactor=null)
        {
            if(player.ingredientInHand != null && player.ingredientInHand.ingredientType == requiredIngredientInHandForInteraction)
            {
                if(IsAvailableToInteract())
                {
                    base.Interact(player, interactor);
                    interactor.Drop(player, dropPoint);
                    Debug.Log("Started chopping vegetables on the table");
                }
            }
            else if(isOutputAvailable && player.ingredientInHand == null)
            {
                Debug.Log("Collected chopped vegetables from the table");
                var obj = GetOutputGameObject();
                obj.PickUp(player, player.handTransform);
            }
        }
        public override IIngredient GetOutputGameObject()
        {
            if(ingredientInUse != null)
            {
                ingredientInUse.ingredientType = IngredientType.ChoppedVegetables;
            }
            return base.GetOutputGameObject();
        }
        public override void Update()
        {
            base.Update();

            if(ingredientInUse!=null)
                SetDetailsText("Table : Press E to collect vegetables after timer is over");
            else
                SetDetailsText("Table : Press E to place Vegetables to start chopping, after collecting it from refrigerator");
        }
    }
}