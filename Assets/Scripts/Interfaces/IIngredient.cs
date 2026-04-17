using UnityEngine;
using Game.Enums;

namespace Game.Ingredient
{
    public interface IIngredient
    {
        public IngredientType ingredientType { get; set;}
        public GameObject thisGameObject { get; }
        public int scoreValue { get; }
        public bool isPrepared { get; set;}
        public void SetPreparedInProcessor(bool prepared);
        public void SetProcessed();
        public void PickUp(Player player,Transform parent);
        public void Drop(Player player,Transform parent);
        public void Dispose();

    }
}