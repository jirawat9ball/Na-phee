using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneManager : MonoBehaviour
{
    public static LoadSceneManager Instance { get; private set; }

    [Header("Debug Info")]
    [SerializeField]
    [Tooltip("ชื่อซีนปัจจุบันที่กำลังเปิดอยู่")]
    private string currentSceneName = "";

    private string _nextSpawnPointId = "";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void LoadScene(string sceneName, string spawnPointId)
    {
        _nextSpawnPointId = spawnPointId;
        SceneManager.LoadScene(sceneName);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // อัปเดตชื่อซีนปัจจุบันเพื่อให้โชว์ใน Inspector
        currentSceneName = scene.name;

        // 1. Move Player to the spawn point
        if (!string.IsNullOrEmpty(_nextSpawnPointId) && PlayerController.Instance != null)
        {
            PlayerSpawnPoint[] spawnPoints = FindObjectsByType<PlayerSpawnPoint>(FindObjectsSortMode.None);
            foreach (var spawnPoint in spawnPoints)
            {
                if (spawnPoint.spawnPointId == _nextSpawnPointId)
                {
                    Vector3 newPos = spawnPoint.transform.position;
                    if (spawnPoint.keepPlayerY)
                    {
                        newPos.y = PlayerController.Instance.transform.position.y;
                    }
                    if (spawnPoint.keepPlayerX)
                    {
                        newPos.x = PlayerController.Instance.transform.position.x;
                    }
                    PlayerController.Instance.transform.position = newPos;

                    if (spawnPoint.forceFacingDirection)
                    {
                        PlayerController.Instance.SetFacingDirection(spawnPoint.faceRight);
                    }
                    break;
                }
            }
        }
        
        // Clear the spawn point ID after using it
        _nextSpawnPointId = "";

        // 2. Re-link Camera to the Player
        if (PlayerController.Instance != null)
        {
            CameraFollow2D camFollow = FindFirstObjectByType<CameraFollow2D>();
            if (camFollow != null)
            {
                camFollow.target = PlayerController.Instance.transform;
                // Instantly snap the camera to the player so it doesn't pan across the new scene
                camFollow.transform.position = PlayerController.Instance.transform.position + camFollow.offset;
            }
        }
    }
}
