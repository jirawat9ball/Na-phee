using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class EdgeWarpTrigger : MonoBehaviour
{
    public WarpData warpData;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // เช็คว่าผู้เล่น (มี PlayerController) เดินมาชน และมีการใส่ WarpData ไว้
        if (warpData != null && collision.GetComponent<PlayerController>() != null)
        {
            if (LoadSceneManager.Instance != null)
            {
                // เรียกใช้ฟังก์ชัน LoadScene พร้อมส่งข้อมูลฉากและไอดีจุดเกิดไปให้
                LoadSceneManager.Instance.LoadScene(warpData.targetScene, warpData.spawnPointId);
            }
            else
            {
                Debug.LogWarning("[EdgeWarpTrigger] ไม่พบ LoadSceneManager ในฉาก กรุณาเพิ่มเข้าไปด้วย");
            }
        }
    }
}
