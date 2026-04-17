using System;
using UnityEngine;
using Game.Enums;
using Game.Ingredient;

namespace Game.Meal
{
    public class Meat : MonoBehaviour, IIngredient
    {
        [SerializeField] public GameObject uncookedVersion, cookedVersion;
        private bool _isPrepared = false;
        private IngredientType _ingredientType = IngredientType.Meat;

        public IngredientType ingredientType { get { return _ingredientType; } set { _ingredientType = value; } }
        public int scoreValue => 30;
        public bool isPrepared { get{return _isPrepared;} set{_isPrepared = value;} }
        public GameObject thisGameObject => this.gameObject;

        public void SetPreparedInProcessor(bool prepared)
        {
            _isPrepared = prepared;
        }

        public void SetProcessed()
        {
            if(uncookedVersion!=null && cookedVersion!=null)
            {
                cookedVersion.SetActive(true);
                uncookedVersion.SetActive(false);
            }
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