
using Game.Enums;
using Game.Ingredient;
using UnityEngine;

namespace Game.Interactables
{
    public interface I3DInteractable
    {
        public void Interact(Player player, IIngredient interactor=null);
        public bool isOutputAvailable {get;}
        public IIngredient GetOutputGameObject();
        public bool IsAvailableToInteract();

        public IngredientType requiredIngredientInHandForInteraction { get; }
    }
}