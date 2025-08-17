using UnityEngine;
using GrindCity.Player;

namespace GrindCity.TileLogic
{
    /// <summary>
    /// Abstract base class for all tiles on the game board.
    /// Defines the core interaction when a player lands on a tile.
    /// </summary>
    public abstract class Tile : MonoBehaviour
    {
        [Header("Tile Info")]
        public string TileName;
        [TextArea(2, 4)]
        public string TileDescription;

        /// <summary>
        /// The primary action executed when a player lands on this tile.
        /// </summary>
        /// <param name="playerController">The player who landed on the tile.</param>
        public abstract void OnLand(PlayerController playerController);
    }
}
