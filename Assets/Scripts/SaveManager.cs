using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    public SaveData Data = new SaveData();

    private string SavePath => Application.persistentDataPath + "/save.json";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        // Optionally load on start
        // LoadGame();
    }

    public void SaveGame()
    {
        // 1. Update SaveData with current state
        Data.currentScene = SceneManager.GetActiveScene().name;

        // Player Data
        if (PlayerController.Instance != null)
        {
            Data.playerHPState = (int)PlayerController.Instance.CurrentState;
            Data.playerPosition = new float[] {
                PlayerController.Instance.transform.position.x,
                PlayerController.Instance.transform.position.y,
                PlayerController.Instance.transform.position.z
            };

            // Inventory Data
            Inventory inventory = PlayerController.Instance.GetComponent<Inventory>();
            if (inventory != null)
            {
                inventory.SaveInventory(Data);
            }
        }

        // 2. Serialize and write to file
        string json = JsonUtility.ToJson(Data, true);
        File.WriteAllText(SavePath, json);
        
        Debug.Log($"[SaveManager] Game saved to: {SavePath}");
    }

    public void LoadGame()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            Data = JsonUtility.FromJson<SaveData>(json);

            Debug.Log($"[SaveManager] Game loaded from: {SavePath}");

            // Apply loaded data
            
            // Note: In a real game, you might want to load the scene first, 
            // wait for it to finish, and then apply player data.
            // For this simple implementation, we assume we are in the correct scene
            // or we just apply the data immediately.

            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.ForceSetState((PlayerController.HPState)Data.playerHPState);
                
                if (Data.playerPosition != null && Data.playerPosition.Length >= 3)
                {
                    PlayerController.Instance.transform.position = new Vector3(
                        Data.playerPosition[0],
                        Data.playerPosition[1],
                        Data.playerPosition[2]
                    );
                }

                Inventory inventory = PlayerController.Instance.GetComponent<Inventory>();
                if (inventory != null)
                {
                    inventory.LoadInventory(Data);
                }
            }
        }
        else
        {
            Debug.LogWarning("[SaveManager] No save file found.");
        }
    }

    public void AddCollectedItem(string id)
    {
        if (!Data.collectedItems.Contains(id))
        {
            Data.collectedItems.Add(id);
        }
    }

    public bool IsItemCollected(string id)
    {
        return Data.collectedItems.Contains(id);
    }

    public void ClearSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log($"[SaveManager] Save file deleted from: {SavePath}");
        }
        
        Data = new SaveData();
        Debug.Log("[SaveManager] Save data cleared.");
    }
}
