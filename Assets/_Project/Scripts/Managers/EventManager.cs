using UnityEngine;
using GrindCity.ScriptableObjects;
using GrindCity.Player;
using System.Collections.Generic;
using System.Linq;

namespace GrindCity.Managers
{
    /// <summary>
    /// Manages the event card system, including drawing cards and applying their effects.
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        [Header("Event Deck")]
        [Tooltip("All possible event cards are loaded from 'Resources/Events' at runtime.")]
        private List<EventCardData> eventDeck;

        private UIManager uiManager;

        private void Start()
        {
            LoadEvents();
            uiManager = GameManager.Instance.UIManager;
        }

        private void LoadEvents()
        {
            eventDeck = Resources.LoadAll<EventCardData>("ScriptableObjects/Events").ToList();
            if (eventDeck.Count == 0)
            {
                Debug.LogWarning("No EventCardData found in 'Assets/Resources/ScriptableObjects/Events'. The event system will not work.");
            }
            else
            {
                Debug.Log($"Loaded {eventDeck.Count} events into the deck.");
            }
        }

        /// <summary>
        /// Draws a random event card and displays it to the player.
        /// </summary>
        public void DrawEvent(PlayerController player)
        {
            if (eventDeck.Count == 0)
            {
                Debug.LogError("Cannot draw event, the deck is empty!");
                GameManager.Instance.EndTurn(); // Failsafe to prevent getting stuck
                return;
            }

            EventCardData randomEvent = eventDeck[Random.Range(0, eventDeck.Count)];
            Debug.Log($"Event drawn: {randomEvent.Title}");

            // The UIManager will show the UI and handle the player's choice.
            // The UI will then call back to ApplyEventEffect or ApplyChoiceEffect.
            uiManager.ShowEventUI(randomEvent, player);
        }

        /// <summary>
        /// Applies the consequences of a direct effect or a chosen option to the player.
        /// </summary>
        public void ApplyEventEffects(PlayerController player, List<StatChange> effects)
        {
            foreach (var effect in effects)
            {
                ApplyStatChange(player, effect);
            }

            // Check for role-specific bonuses after applying base effects
            // (This part of the logic could be more complex, e.g., checking the drawn card)

            // After effects are applied, the game can continue.
            GameManager.Instance.EndTurn();
        }

        private void ApplyStatChange(PlayerController player, StatChange change)
        {
            switch (change.Stat)
            {
                case StatEffectType.Cash:
                    if (change.Amount > 0) player.PlayerStats.AddCash(change.Amount);
                    else player.PlayerStats.SubtractCash(-change.Amount);
                    break;
                case StatEffectType.Cred:
                    // Cred should generally be positive
                    player.PlayerStats.AddCred(change.Amount);
                    break;
                case StatEffectType.Influence:
                     if (change.Amount > 0) player.PlayerStats.AddInfluence(change.Amount);
                    // No subtraction for influence in this design, but could be added
                    break;
                case StatEffectType.Turns:
                    // Logic for skipping turns would be in the player state
                    // player.SetJailedTurns(change.Amount);
                    break;
            }
        }
    }
}
