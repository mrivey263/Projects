using UnityEngine;
using GrindCity.TileLogic;
using System.Collections.Generic;

namespace GrindCity.Managers
{
    /// <summary>
    /// Manages the game board, including tile layout, player paths, and special tile references.
    /// </summary>
    public class BoardManager : MonoBehaviour
    {
        public static BoardManager Instance { get; private set; }

        [Header("Board Configuration")]
        [Tooltip("A list of all tile waypoints in movement order. The player avatar will move between these transforms.")]
        [SerializeField] private Transform[] tileWaypoints;

        [Tooltip("A corresponding list of the Tile logic components for each waypoint.")]
        [SerializeField] private Tile[] tiles;

        [Header("Special Tile References")]
        [Tooltip("The index of the 'Jail' tile in the waypoints array.")]
        [SerializeField] private int jailTileIndex = 10; // Example: Tile 10 is jail
        [Tooltip("The transform where a jailed player should wait.")]
        [SerializeField] private Transform jailVisitingPosition;

        [Tooltip("The bonus received for passing Go.")]
        [SerializeField] private int passGoBonus = 2000;

        public int TileCount => tileWaypoints.Length;
        public int JailTileIndex => jailTileIndex;
        public int PassGoBonus => passGoBonus;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
            }
        }

        /// <summary>
        /// Gets the world position of a specific tile index.
        /// </summary>
        public Vector3 GetWaypointPosition(int tileIndex)
        {
            if (tileIndex < 0 || tileIndex >= tileWaypoints.Length)
            {
                Debug.LogError($"Invalid tile index: {tileIndex}");
                return Vector3.zero;
            }
            return tileWaypoints[tileIndex].position;
        }

        /// <summary>
        /// Gets the world position for a jailed player.
        /// </summary>
        public Vector3 GetJailPosition()
        {
            return jailVisitingPosition.position;
        }

        /// <summary>
        /// Gets the Tile logic component for a specific tile index.
        /// </summary>
        public Tile GetTile(int tileIndex)
        {
            if (tileIndex < 0 || tileIndex >= tiles.Length)
            {
                Debug.LogError($"Invalid tile index: {tileIndex}");
                return null;
            }
            return tiles[tileIndex];
        }

        private void OnValidate()
        {
            // For editor setup convenience, ensure waypoints and tiles arrays are the same size.
            if (tileWaypoints != null && tiles != null && tileWaypoints.Length != tiles.Length)
            {
                Debug.LogWarning("The Tile Waypoints array and the Tiles array should be the same size.");
            }
        }
    }
}
