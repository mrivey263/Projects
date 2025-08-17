using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrindCity.UI
{
    /// <summary>
    /// Manages the functionality of the main menu scene.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Scene Configuration")]
        [Tooltip("The name of the main gameplay scene to load.")]
        [SerializeField] private string gameSceneName = "CityMap";

        /// <summary>
        /// Called by the 'Start Game' button in the main menu UI.
        /// </summary>
        public void StartGame()
        {
            Debug.Log($"Loading scene: {gameSceneName}...");
            SceneManager.LoadScene(gameSceneName);
        }

        /// <summary>
        /// Called by the 'Quit Game' button.
        /// </summary>
        public void QuitGame()
        {
            Debug.Log("Quitting application...");
            Application.Quit();
        }
    }
}
