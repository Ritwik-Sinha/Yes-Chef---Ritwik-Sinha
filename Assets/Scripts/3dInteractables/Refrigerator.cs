using System;
using UnityEngine;
using Game.Interactables;
using Game.Enums;
using Game.Ingredient;
using System.Collections.Generic;
using System.Data.Common;

namespace Game.Processors
{
    [Serializable]
    public class IngredientCollection
    {
        public IngredientType ingredientType;
        public GameObject ingredientPrefab;   
    }
    public class Refrigerator : InteractablesProcessor
    {
        public List<IngredientCollection> ingredientCollections;

        private IngredientType ingredientTypeToSpawn;
        
        [SerializeField] private float durationToComplete = 0f;
        protected override float _interactionDuration => durationToComplete;

        public override InteractableType interactableType => InteractableType.Refrigerator;
        public override IngredientType requiredIngredientInHandForInteraction => IngredientType.None;

        public void SetIngredientTypeToSpawn(IngredientType ingredientType)
        {
            ingredientTypeToSpawn = ingredientType;
        }
        public override void Interact(Player player, IIngredient interactor=null)
        {
            if(interactor!=null) return;

            IIngredient ingredientObj=null;

            ingredientCollections.ForEach(collection=>
            {   
                if(collection.ingredientType == ingredientTypeToSpawn)
                {
                    var obj = Instantiate(collection.ingredientPrefab, player.handTransform);
                    ingredientObj = obj.GetComponent<IIngredient>();
                    Debug.Log("Spawned ingredient: " + ingredientObj.ingredientType);
                }
            });

            if(ingredientObj==null) return;

            base.Interact(player, ingredientObj);
            var obj = GetOutputGameObject();
            player.ingredientInHand = obj;
            obj.PickUp(player, player.handTransform);
        }

        public override void Start()
        {
            base.Start();
            SetDetailsText("Refrigerator : Press F1 to get Vegetables, Press F2 to get Meat, Press F3 to get Cheese");
        }
    }
}