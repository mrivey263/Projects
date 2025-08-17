using UnityEngine;
using GrindCity.Player;
using GrindCity.Managers;

namespace GrindCity.TileLogic
{
    /// <summary>
    /// A special tile that sends the player to the jail tile.
    /// </summary>
    public class GoToJailTile : Tile
    {
        public override void OnLand(PlayerController playerController)
        {
            Debug.Log($"{playerController.name} landed on Go To Jail!");

            // The PlayerController has the GoToJail method which handles the logic.
            playerController.GoToJail();
        }
    }
}
