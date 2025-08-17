using UnityEngine;
using GrindCity.Player;
using GrindCity.ScriptableObjects;
using System.Collections.Generic;
using System.Linq;

namespace GrindCity.Managers
{
    public enum GameState
    {
        Initializing,
        WaitingForRoll,
        PlayerMoving,
        EventOccurring,
        GameOver
    }

    /// <summary>
    /// Central singleton managing the overall game state, players, and turns.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; }

        [Header("Game Setup")]
        [SerializeField] private PlayerController playerPrefab;
        [SerializeField] private List<CharacterRole> availableRoles;
        [SerializeField] private int startingCash = 10000;

        [Header("Managers")]
        public BoardManager BoardManager;
        public UIManager UIManager; // Will be assigned in the editor
        public EventManager EventManager; // Will be assigned in the editor

        private List<PlayerController> players = new List<PlayerController>();
        private int currentPlayerIndex = 0;

        public PlayerController CurrentPlayer => players.Count > 0 ? players[currentPlayerIndex] : null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
        }

        void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            CurrentState = GameState.Initializing;
            Debug.Log("Initializing Game...");

            // For now, create a single player for testing
            CreatePlayer("Player 1", availableRoles.FirstOrDefault());

            // Set the first player
            currentPlayerIndex = 0;

            // TODO: Initialize UI, camera, etc.
            // Example: UIManager.UpdatePlayerHUD(CurrentPlayer.PlayerStats);
            // Example: CameraController.Instance.FollowTarget(CurrentPlayer.transform);

            StartTurn();
        }

        private void CreatePlayer(string playerName, CharacterRole role)
        {
            if (playerPrefab == null || role == null)
            {
                Debug.LogError("Player Prefab or Role not set in GameManager!");
                return;
            }

            PlayerController newPlayer = Instantiate(playerPrefab);
            PlayerStats stats = new PlayerStats(playerName, role, startingCash);
            newPlayer.Initialize(stats);
            players.Add(newPlayer);
        }

        public void StartTurn()
        {
            Debug.Log($"Starting turn for {CurrentPlayer.PlayerStats.PlayerName}.");
            CurrentState = GameState.WaitingForRoll;
            // The UI will call RollDice() on the current player
        }

        public void RollDice(int diceResult)
        {
            if (CurrentState != GameState.WaitingForRoll) return;

            Debug.Log($"{CurrentPlayer.PlayerStats.PlayerName} rolled a {diceResult}.");
            CurrentState = GameState.PlayerMoving;

            CurrentPlayer.OnMovementComplete += HandleMovementComplete;
            CurrentPlayer.Move(diceResult);
        }

        private void HandleMovementComplete()
        {
            CurrentPlayer.OnMovementComplete -= HandleMovementComplete;
            Debug.Log($"{CurrentPlayer.PlayerStats.PlayerName}'s movement is complete.");

            // Here you might have other logic that happens after movement but before ending the turn
            // For now, we go straight to ending the turn.

            EndTurn();
        }

        public void EndTurn()
        {
            Debug.Log($"Ending turn for {CurrentPlayer.PlayerStats.PlayerName}.");

            currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;

            // TODO: Update camera to follow the next player
            // Example: CameraController.Instance.FollowTarget(CurrentPlayer.transform);

            StartTurn();
        }

        // This would be called by a UI button after a property purchase popup
        public void PurchaseProperty(PlayerController player, PropertyTile tile)
        {
            int cost = tile.Data.PurchaseCost;
            if (player.PlayerStats.Cash >= cost)
            {
                player.PlayerStats.SubtractCash(cost);
                player.PlayerStats.AddProperty(tile.Data);
                tile.SetOwner(player);
                Debug.Log($"{player.PlayerStats.PlayerName} purchased {tile.Data.PropertyName}.");
            }
            else
            {
                Debug.Log("Not enough cash to purchase.");
            }
        }
    }
}
