using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SceneTransitionTrigger : MonoBehaviour
{
    [Tooltip("ชื่อฉากที่ต้องการจะไป (ต้องมีใน Build Settings)")]
    public string targetSceneName;

    [Tooltip("ชื่อ ID ของจุดเกิดในฉากเป้าหมายที่ต้องการให้ผู้เล่นไปโผล่")]
    public string targetSpawnPointId;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ตรวจสอบว่าสิ่งที่มาชนคือผู้เล่นหรือไม่
        if (collision.GetComponent<PlayerController>() != null)
        {
            if (LoadSceneManager.Instance != null)
            {
                LoadSceneManager.Instance.LoadScene(targetSceneName, targetSpawnPointId);
            }
            else
            {
                Debug.LogError("[SceneTransitionTrigger] LoadSceneManager instance not found! Please ensure LoadSceneManager is in the scene.");
            }
        }
    }

    private void OnDrawGizmos()
    {
        Collider2D coll = GetComponent<Collider2D>();
        if (coll != null)
        {
            Gizmos.color = new Color(1, 1, 0, 0.3f);
            Gizmos.DrawCube(coll.bounds.center, coll.bounds.size);
        }
    }
}
