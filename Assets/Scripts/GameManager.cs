using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Playing, Paused, GameOver, MainMenu }
    
    [Header("Game Status")]
    [Tooltip("สถานะปัจจุบันของเกม สามารถดูหรือแก้ไขได้จาก Inspector")]
    public GameState CurrentState = GameState.Playing;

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

    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            if (UnityEngine.InputSystem.Keyboard.current.f5Key.wasPressedThisFrame)
            {
                if (SaveManager.Instance != null) SaveManager.Instance.SaveGame();
            }
            
            if (UnityEngine.InputSystem.Keyboard.current.f9Key.wasPressedThisFrame)
            {
                if (SaveManager.Instance != null) SaveManager.Instance.LoadGame();
            }
        }
    }

    public void ChangeState(GameState newState)
    {
        CurrentState = newState;
        Debug.Log($"[GameManager] State changed to: {newState}");
    }
}

