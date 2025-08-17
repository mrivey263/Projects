using UnityEngine;
using Cinemachine;

namespace GrindCity.Core
{
    /// <summary>
    /// Manages the main game camera (Cinemachine) to follow the active player.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        [Header("Camera References")]
        [SerializeField] private CinemachineVirtualCamera virtualCamera;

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

        private void Start()
        {
            if (virtualCamera == null)
            {
                // Try to find it in the scene if not assigned
                virtualCamera = FindObjectOfType<CinemachineVirtualCamera>();
            }

            if (virtualCamera == null)
            {
                Debug.LogError("Cinemachine Virtual Camera not found. Camera control will not work.");
            }
        }

        /// <summary>
        /// Sets the camera to follow and look at a new target.
        /// </summary>
        /// <param name="target">The transform of the new target (e.g., the current player).</param>
        public void FollowTarget(Transform target)
        {
            if (virtualCamera == null || target == null) return;

            Debug.Log($"Camera is now following {target.name}");
            virtualCamera.Follow = target;
            virtualCamera.LookAt = target;
        }
    }
}
