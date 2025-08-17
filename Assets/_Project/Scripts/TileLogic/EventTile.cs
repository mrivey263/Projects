using UnityEngine;
using GrindCity.Player;
using GrindCity.Managers;

namespace GrindCity.TileLogic
{
    /// <summary>
    /// A tile that triggers a random event when a player lands on it.
    /// </summary>
    public class EventTile : Tile
    {
        public override void OnLand(PlayerController playerController)
        {
            Debug.Log($"{playerController.name} landed on an Event Tile. Triggering event draw...");

            // The EventManager will handle drawing and displaying the card.
            GameManager.Instance.EventManager.DrawEvent(playerController);
        }
    }
}
