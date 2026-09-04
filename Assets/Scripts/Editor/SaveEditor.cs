using UnityEngine;
using UnityEditor;
using System.IO;

public class SaveEditor
{
    [MenuItem("Na-phee/Clear Save Data")]
    public static void ClearSaveData()
    {
        // Try to clear via SaveManager if it's currently running in the scene
        if (Application.isPlaying)
        {
            var saveManager = Object.FindObjectOfType<SaveManager>();
            if (saveManager != null)
            {
                saveManager.ClearSave();
                Debug.Log("[SaveEditor] Save data cleared via SaveManager (In-Game).");
            }
            else
            {
                Debug.LogWarning("[SaveEditor] SaveManager not found in scene.");
            }
        }
        else
        {
            // If not playing, delete the file directly
            string savePath = Application.persistentDataPath + "/save.json";
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
                Debug.Log($"[SaveEditor] Deleted save file at {savePath}");
            }
            else
            {
                Debug.Log("[SaveEditor] No save file found at " + savePath);
            }
        }
        
        // Also clear PlayerPrefs just in case any other systems use it
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("[SaveEditor] PlayerPrefs cleared.");
    }
}
