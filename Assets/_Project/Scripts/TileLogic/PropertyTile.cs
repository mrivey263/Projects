using UnityEngine;
using GrindCity.ScriptableObjects;
using GrindCity.Player;
using GrindCity.Managers;

namespace GrindCity.TileLogic
{
    /// <summary>
    /// Represents a buyable property tile on the board.
    /// </summary>
    public class PropertyTile : Tile
    {
        [Header("Property Data")]
        [SerializeField] private PropertyData propertyData;

        private PlayerController owner;
        public PlayerController Owner => owner;
        public PropertyData Data => propertyData;

        public override void OnLand(PlayerController playerController)
        {
            Debug.Log($"{playerController.name} landed on {TileName} ({propertyData.PropertyName}).");

            if (owner == null)
            {
                // No owner, prompt to buy.
                GameManager.Instance.UIManager.ShowPropertyPurchaseUI(this, playerController);
            }
            else if (owner != playerController)
            {
                // Belongs to another player, pay rent.
                int rentAmount = propertyData.BaseRent;
                Debug.Log($"{playerController.name} is paying {rentAmount} rent to {owner.name}.");
                playerController.PlayerStats.SubtractCash(rentAmount);
                owner.PlayerStats.AddCash(rentAmount);
                GameManager.Instance.UIManager.ShowNotification($"{playerController.name} paid {rentAmount} rent to {owner.name}");
                GameManager.Instance.EndTurn(); // End turn after paying rent
            }
            else
            {
                // Player landed on their own property.
                Debug.Log("Landed on own property. No action needed.");
                GameManager.Instance.UIManager.ShowNotification($"Welcome back to {propertyData.PropertyName}!");
                GameManager.Instance.EndTurn(); // End turn
            }
        }

        public void SetOwner(PlayerController newOwner)
        {
            owner = newOwner;
            Debug.Log($"{propertyData.PropertyName} is now owned by {newOwner.name}");
        }
    }
}
