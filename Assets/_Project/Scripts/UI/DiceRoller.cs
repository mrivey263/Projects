using UnityEngine;
using UnityEngine.UI;
using GrindCity.Managers;
using System.Collections;
using TMPro;

namespace GrindCity.UI
{
    /// <summary>
    /// Handles the UI interaction for rolling the dice.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class DiceRoller : MonoBehaviour
    {
        [Header("Dice Settings")]
        [SerializeField] private int minRoll = 1;
        [SerializeField] private int maxRoll = 6;
        [SerializeField] private float rollAnimationTime = 1f;

        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI resultText; // Optional text to show the roll result
        private Button rollButton;

        private void Awake()
        {
            rollButton = GetComponent<Button>();
            rollButton.onClick.AddListener(PerformRoll);
        }

        public void PerformRoll()
        {
            if (GameManager.Instance.CurrentState == GameState.WaitingForRoll)
            {
                StartCoroutine(RollCoroutine());
            }
        }

        private IEnumerator RollCoroutine()
        {
            // Disable button to prevent multiple rolls
            rollButton.interactable = false;
            if (resultText) resultText.gameObject.SetActive(true);

            // --- Animation Phase ---
            float timer = 0f;
            while (timer < rollAnimationTime)
            {
                // Show rapidly changing numbers for effect
                if (resultText) resultText.text = Random.Range(minRoll, maxRoll + 1).ToString();
                timer += Time.deltaTime;
                yield return null;
            }

            // --- Result Phase ---
            int finalResult = Random.Range(minRoll, maxRoll + 1);
            if (resultText) resultText.text = finalResult.ToString();

            Debug.Log($"Dice roll result: {finalResult}");

            // Send result to GameManager
            GameManager.Instance.RollDice(finalResult);

            // The button will be re-enabled by the UIManager when the next turn starts.
            // You could hide the result text after a delay here if desired.
        }
    }
}
