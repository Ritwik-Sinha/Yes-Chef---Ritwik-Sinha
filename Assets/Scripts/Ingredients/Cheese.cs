using System;
using UnityEngine;
using Game.Enums;
using Game.Ingredient;

namespace Game.Meal
{
    public class Cheese : MonoBehaviour, IIngredient
    {
        private bool _isPrepared = false;
        private IngredientType _ingredientType = IngredientType.Cheese;

        public IngredientType ingredientType { get { return _ingredientType; } set { _ingredientType = value; } }
        public int scoreValue => 10;
        public GameObject thisGameObject => this.gameObject;

        public bool isPrepared { get{return _isPrepared;} set{_isPrepared = value;} }
        public void SetPreparedInProcessor(bool prepared)
        {
            _isPrepared = prepared;
        }
        public void SetProcessed()
        {
        }
        public void PickUp(Player player,Transform parent)
        {
            thisGameObject.transform.SetParent(parent, false);
            thisGameObject.transform.localPosition = Vector3.zero;
            thisGameObject.transform.localRotation = Quaternion.identity;
            player.ingredientInHand = this;
        }

        public void Drop(Player player,Transform parent)
        {
            thisGameObject.transform.SetParent(parent, false);
            thisGameObject.transform.localPosition = Vector3.zero;
            thisGameObject.transform.localRotation = Quaternion.identity;
            player.ingredientInHand = null;
        }

        public void Dispose()
        {
            Destroy(thisGameObject);
        }
    }
}