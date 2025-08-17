using UnityEngine;
using GrindCity.Player;
using GrindCity.Managers;

namespace GrindCity.TileLogic
{
    /// <summary>
    /// The "Go" tile, which gives a bonus to players who land on it.
    /// The bonus for passing Go is handled separately in the player movement logic.
    /// </summary>
    public class GoTile : Tile
    {
        [Header("Go Tile Settings")]
        [SerializeField] private int landOnBonus = 2000;

        public override void OnLand(PlayerController playerController)
        {
            Debug.Log($"{playerController.name} landed on {TileName}.");
            playerController.PlayerStats.AddCash(landOnBonus);
            // Example: UIManager.Instance.ShowNotification($"{playerController.name} landed on Go and collected {landOnBonus}!");
        }
    }
}
