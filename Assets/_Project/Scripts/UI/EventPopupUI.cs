using UnityEngine;
using UnityEngine.UI;
using TMPro;
using GrindCity.ScriptableObjects;
using GrindCity.Player;
using GrindCity.Managers;
using System.Collections.Generic;

namespace GrindCity.UI
{
    /// <summary>
    /// Controls the UI for the event card popup.
    /// </summary>
    public class EventPopupUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private Image cardArtImage;
        [SerializeField] private Transform choiceButtonsContainer;
        [SerializeField] private GameObject choiceButtonPrefab;

        private PlayerController currentPlayer;
        private EventCardData currentEvent;

        /// <summary>
        /// Populates and displays the event popup with data from an EventCardData.
        /// </summary>
        public void Display(EventCardData card, PlayerController player)
        {
            this.currentEvent = card;
            this.currentPlayer = player;

            // Populate basic info
            titleText.text = card.Title;
            descriptionText.text = card.Description;
            cardArtImage.sprite = card.CardArt;

            // Clear any old buttons
            foreach (Transform child in choiceButtonsContainer)
            {
                Destroy(child.gameObject);
            }

            // If it's a direct effect card (no choices)
            if (card.Type != EventType.Choice)
            {
                // Create a single "OK" button
                GameObject buttonGO = Instantiate(choiceButtonPrefab, choiceButtonsContainer);
                buttonGO.GetComponentInChildren<TextMeshProUGUI>().text = "OK";
                buttonGO.GetComponent<Button>().onClick.AddListener(HandleDirectEffect);
            }
            else // If it's a choice-based card
            {
                // Create a button for each choice
                foreach (var choice in card.Choices)
                {
                    GameObject buttonGO = Instantiate(choiceButtonPrefab, choiceButtonsContainer);
                    buttonGO.GetComponentInChildren<TextMeshProUGUI>().text = choice.ChoiceText;
                    buttonGO.GetComponent<Button>().onClick.AddListener(() => HandleChoice(choice));
                }
            }

            gameObject.SetActive(true);
        }

        private void HandleDirectEffect()
        {
            // Apply the direct effects from the card
            GameManager.Instance.EventManager.ApplyEventEffects(currentPlayer, currentEvent.DirectEffects);
            ClosePopup();
        }

        private void HandleChoice(EventChoice choice)
        {
            // Apply the consequences of the selected choice
            GameManager.Instance.EventManager.ApplyEventEffects(currentPlayer, choice.Consequences);

            // Optionally, show a resolution message
            if (!string.IsNullOrEmpty(choice.ResolutionText))
            {
                GameManager.Instance.UIManager.ShowNotification(choice.ResolutionText);
            }

            ClosePopup();
        }

        private void ClosePopup()
        {
            gameObject.SetActive(false);
        }
    }
}
