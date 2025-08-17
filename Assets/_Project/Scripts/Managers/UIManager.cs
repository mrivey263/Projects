using UnityEngine;
using UnityEngine.UI;
using TMPro;
using GrindCity.Player;
using GrindCity.ScriptableObjects;
using GrindCity.TileLogic;

namespace GrindCity.Managers
{
    /// <summary>
    /// Manages all UI elements in the game, such as HUD, popups, and notifications.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Player HUD")]
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI cashText;
        [SerializeField] private TextMeshProUGUI credText;
        [SerializeField] private TextMeshProUGUI influenceText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Button diceRollButton;

        [Header("Popups")]
        [SerializeField] private GameObject propertyPurchasePopup;
        [SerializeField] private GameObject eventPopup;
        [SerializeField] private GameObject notificationPopup;

        // Internal references to popup controllers
        private PropertyPopupUI propertyPopupUI;
        private EventPopupUI eventPopupUI;

        private void Start()
        {
            // Get controllers from popups
            if (propertyPurchasePopup) propertyPurchasePopup.TryGetComponent(out propertyPopupUI);
            if (eventPopup) eventPopup.TryGetComponent(out eventPopupUI);

            // Hide all popups at start
            if (propertyPurchasePopup) propertyPurchasePopup.SetActive(false);
            if (eventPopup) eventPopup.SetActive(false);
            if (notificationPopup) notificationPopup.SetActive(false);

            // Hook up the dice roll button to notify the GameManager
            diceRollButton.onClick.AddListener(() => {
                // The DiceRoller script will handle the animation and then call this.
                // For now, we can call it directly for testing.
                FindObjectOfType<DiceRoller>().PerformRoll();
            });
        }

        public void UpdatePlayerHUD(PlayerStats stats)
        {
            if (stats == null) return;
            playerNameText.text = $"{stats.PlayerName} (Lvl {stats.Level})";
            cashText.text = $"Cash: ${stats.Cash:N0}";
            credText.text = $"Cred: {stats.Cred}";
            influenceText.text = $"Influence: {stats.Influence}";
            levelText.text = $"Level: {stats.Level}";
        }

        public void SetDiceButtonActive(bool isActive)
        {
            diceRollButton.interactable = isActive;
        }

        public void ShowPropertyPurchaseUI(PropertyTile tile, PlayerController buyer)
        {
            propertyPopupUI.Display(tile, buyer);
            propertyPurchasePopup.SetActive(true);
        }

        public void ShowEventUI(EventCardData data, PlayerController player)
        {
            eventPopupUI.Display(data, player);
            eventPopup.SetActive(true);
        }

        public void ShowNotification(string message)
        {
            // A more complex implementation would queue notifications.
            Debug.Log($"NOTIFICATION: {message}");
        }
    }
}
