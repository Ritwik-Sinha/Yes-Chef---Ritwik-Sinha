using System;
using Game.Enums;
using Game.Ingredient;
using UnityEngine;

namespace Game.Meal
{
    public class Vegetables : MonoBehaviour, IIngredient
    {
        [SerializeField] public GameObject choppedVersion, unchoppedVersion;
        private bool _isPrepared = false;
        private IngredientType _ingredientType = IngredientType.Vegetables;

        public IngredientType ingredientType { get { return _ingredientType; } set { _ingredientType = value; } }
        public int scoreValue => 20;
        public bool isPrepared { get{return _isPrepared;} set{_isPrepared = value;} }
        public GameObject thisGameObject => this.gameObject;

        public void SetPreparedInProcessor(bool prepared)
        {
            _isPrepared = prepared;
        }
        public void SetProcessed()
        {
            if(choppedVersion!=null && unchoppedVersion!=null)
            {
                choppedVersion.SetActive(true);
                unchoppedVersion.SetActive(false);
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