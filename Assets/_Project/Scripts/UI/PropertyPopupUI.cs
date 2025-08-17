using UnityEngine;
using UnityEngine.UI;
using TMPro;
using GrindCity.ScriptableObjects;
using GrindCity.Player;
using GrindCity.Managers;
using GrindCity.TileLogic;

namespace GrindCity.UI
{
    /// <summary>
    /// Controls the UI for the property purchase popup.
    /// </summary>
    public class PropertyPopupUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI propertyNameText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private TextMeshProUGUI rentText;
        [SerializeField] private Image propertyImage;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button passButton;

        private PlayerController currentPlayer;
        private PropertyTile currentTile;

        private void Start()
        {
            buyButton.onClick.AddListener(OnBuy);
            passButton.onClick.AddListener(OnPass);
        }

        /// <summary>
        /// Populates and displays the property purchase popup.
        /// </summary>
        public void Display(PropertyTile tile, PlayerController player)
        {
            this.currentTile = tile;
            this.currentPlayer = player;
            var data = tile.Data;

            propertyNameText.text = data.PropertyName;
            costText.text = $"Cost: ${data.PurchaseCost:N0}";
            rentText.text = $"Rent: ${data.BaseRent:N0}";
            propertyImage.sprite = data.PropertyImage;

            // Disable buy button if player can't afford it
            buyButton.interactable = player.PlayerStats.Cash >= data.PurchaseCost;

            gameObject.SetActive(true);
        }

        private void OnBuy()
        {
            GameManager.Instance.PurchaseProperty(currentPlayer, currentTile);
            ClosePopup();
        }

        private void OnPass()
        {
            // No action needed, just close the popup and end the turn
            Debug.Log($"{currentPlayer.PlayerStats.PlayerName} decided not to buy {currentTile.Data.PropertyName}.");
            GameManager.Instance.EndTurn();
            ClosePopup();
        }

        private void ClosePopup()
        {
            gameObject.SetActive(false);
        }
    }
}
