using UnityEngine;

public class PlayerSpawnPoint : MonoBehaviour
{
    [Tooltip("ชื่อ ID ของจุดเกิดนี้ ต้องตั้งให้ตรงกับที่ Trigger ส่งมา")]
    public string spawnPointId = "SpawnPoint1";

    [Tooltip("ถ้าเปิดใช้ จะบังคับให้ผู้เล่นหันหน้าตามที่ตั้งไว้ด้านล่าง (ถ้าปิด ผู้เล่นจะหันหน้าตามทิศเดิมก่อนย้ายฉาก)")]
    public bool forceFacingDirection = false;

    [Tooltip("ถ้าติ๊กถูก ผู้เล่นจะหันหน้าไปทางขวาเมื่อมาเกิดที่นี่ (มีผลเมื่อ forceFacingDirection = true)")]
    public bool faceRight = true;

    [Tooltip("ถ้าติ๊กถูก ผู้เล่นจะใช้ตำแหน่งแกน Y เดิมจากฉากที่แล้ว (แกน X จะใช้ของจุด Spawn นี้)")]
    public bool keepPlayerY = false;

    [Tooltip("ถ้าติ๊กถูก ผู้เล่นจะใช้ตำแหน่งแกน X เดิมจากฉากที่แล้ว (แกน Y จะใช้ของจุด Spawn นี้)")]
    public bool keepPlayerX = false;

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.5f);
        Gizmos.DrawSphere(transform.position, 0.3f);
        
        if (forceFacingDirection)
        {
            // วาดเส้นบอกทิศทางการหันหน้า
            Gizmos.color = Color.blue;
            Vector3 direction = faceRight ? Vector3.right : Vector3.left;
            Gizmos.DrawRay(transform.position, direction * 1f);
        }
    }
}

