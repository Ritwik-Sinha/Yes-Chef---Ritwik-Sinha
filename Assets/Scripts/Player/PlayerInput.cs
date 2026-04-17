using System.Linq;
using Game.Enums;
using Game.Processors;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerInput : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;

    public Player linkedPlayer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if(! GameManager.Instance.isGameStarted) return;
        UpdateControlsCheck();
        
        // Movement input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = Vector3.right * x + Vector3.forward * z;
        
        if (move != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), Time.deltaTime * 10f);
        }

        controller.Move(move * moveSpeed * Time.deltaTime);

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

    }
    private void UpdateControlsCheck()
    {
        if(linkedPlayer.closestInteractables.Count > 0)
        {

            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("E pressed for interaction");
                if(!(linkedPlayer.closestInteractables.LastOrDefault() is Refrigerator))
                    linkedPlayer.closestInteractables.LastOrDefault()?.Interact(linkedPlayer, linkedPlayer.ingredientInHand);
            }

            //Refrigerator controls
            if (Input.GetKeyDown(KeyCode.F1))
            {
                Debug.Log("F1 pressed");
                if(linkedPlayer.closestInteractables.LastOrDefault() is Refrigerator refrigerator)
                {
                    refrigerator.SetIngredientTypeToSpawn(IngredientType.Vegetables);
                    refrigerator.Interact(linkedPlayer, linkedPlayer.ingredientInHand);
                }
            }
            else if(Input.GetKeyDown(KeyCode.F2))
            {
                Debug.Log("F2 pressed");
                if(linkedPlayer.closestInteractables.LastOrDefault() is Refrigerator refrigerator)
                {
                    refrigerator.SetIngredientTypeToSpawn(IngredientType.Meat);
                    refrigerator.Interact(linkedPlayer, linkedPlayer.ingredientInHand);
                }
            }
            else if(Input.GetKeyDown(KeyCode.F3))
            {
                Debug.Log("F3 pressed");
                if(linkedPlayer.closestInteractables.LastOrDefault() is Refrigerator refrigerator)
                {
                    refrigerator.SetIngredientTypeToSpawn(IngredientType.Cheese);
                    refrigerator.Interact(linkedPlayer, linkedPlayer.ingredientInHand);
                }
            }
        }

        if(linkedPlayer.closestWindowInteractables.Count > 0)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("E pressed for window interaction");

                if(linkedPlayer.closestWindowInteractables.LastOrDefault().CanReceiveIngredient(linkedPlayer.ingredientInHand))
                {
                    linkedPlayer.closestWindowInteractables.LastOrDefault().ReceiveIngredient(linkedPlayer.ingredientInHand);
                    linkedPlayer.ingredientInHand=null;
                }
            }
        }
    }
}