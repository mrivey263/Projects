using UnityEngine;
using GrindCity.Managers;
using DG.Tweening;
using System.Collections;
using System;

namespace GrindCity.Player
{
    /// <summary>
    /// Controls the player's avatar on the board, including movement and tile interactions.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public PlayerStats PlayerStats { get; private set; }
        public int CurrentTileIndex { get; private set; }

        public Action OnMovementComplete;

        [Header("Movement Settings")]
        [SerializeField] private float hopPower = 2f;
        [SerializeField] private float hopDuration = 0.3f;
        [SerializeField] private float delayBetweenHops = 0.1f;

        private bool isMoving = false;

        public void Initialize(PlayerStats stats)
        {
            this.PlayerStats = stats;
            this.name = $"Player - {stats.PlayerName}";
            CurrentTileIndex = 0;
            transform.position = BoardManager.Instance.GetWaypointPosition(CurrentTileIndex);
        }

        /// <summary>
        /// Moves the player a certain number of steps along the board.
        /// </summary>
        public void Move(int steps)
        {
            if (isMoving) return;
            StartCoroutine(MoveCoroutine(steps));
        }

        private IEnumerator MoveCoroutine(int steps)
        {
            isMoving = true;

            for (int i = 0; i < steps; i++)
            {
                int previousTileIndex = CurrentTileIndex;
                CurrentTileIndex = (CurrentTileIndex + 1) % BoardManager.Instance.TileCount;

                // Check for passing Go
                if (CurrentTileIndex < previousTileIndex)
                {
                    Debug.Log($"{PlayerStats.PlayerName} passed Go and collected {BoardManager.Instance.PassGoBonus}!");
                    PlayerStats.AddCash(BoardManager.Instance.PassGoBonus);
                }

                Vector3 targetPosition = BoardManager.Instance.GetWaypointPosition(CurrentTileIndex);

                // Animate the hop
                transform.DOJump(targetPosition, hopPower, 1, hopDuration)
                    .SetEase(Ease.OutQuad);

                yield return new WaitForSeconds(hopDuration + delayBetweenHops);
            }

            Debug.Log($"{PlayerStats.PlayerName} landed on tile {CurrentTileIndex}.");

            // Trigger the OnLand event of the destination tile
            var targetTile = BoardManager.Instance.GetTile(CurrentTileIndex);
            if (targetTile != null)
            {
                targetTile.OnLand(this);
            }

            isMoving = false;
            OnMovementComplete?.Invoke();
        }

        public void GoToJail()
        {
            Debug.Log($"{PlayerStats.PlayerName} is being sent to jail!");
            CurrentTileIndex = BoardManager.Instance.JailTileIndex;
            Vector3 jailPosition = BoardManager.Instance.GetJailPosition();

            // Teleport to jail
            transform.position = jailPosition;

            // Here you would also set a "jailed" state
            // e.g., IsJailed = true; turnsInJail = 3;
            OnMovementComplete?.Invoke();
        }
    }
}
