using UnityEngine;
using System;

public class UniqueID : MonoBehaviour
{
    public string id;

    [ContextMenu("Generate New ID")]
    public void Generate()
    {
        id = Guid.NewGuid().ToString();
    }

    private void Awake()
    {
        if (string.IsNullOrEmpty(id))
        {
            // If the ID is empty, generate a deterministic ID based on scene, name, and position.
            // This prevents the ID from changing every time the scene loads.
            string sceneName = gameObject.scene.name;
            Vector3 pos = transform.position;
            id = $"{sceneName}_{gameObject.name}_{pos.x:F2}_{pos.y:F2}_{pos.z:F2}";
            
            Debug.LogWarning($"[UniqueID] Generated deterministic fallback ID for {gameObject.name}: {id}");
        }
    }
}
