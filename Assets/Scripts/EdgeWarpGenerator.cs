using UnityEngine;
using UnityEngine.SceneManagement;

public class EdgeWarpGenerator : MonoBehaviour
{
    [Header("Warp Data Settings")]
    public WarpData topWarp;
    public WarpData bottomWarp;
    public WarpData leftWarp;
    public WarpData rightWarp;

    [Header("Generator Settings")]
    [Tooltip("ความหนาของเส้นขอบ Trigger")]
    public float triggerThickness = 1f;
    [Tooltip("ระยะห่างของจุดเกิดให้อยู่ห่างจากเส้นขอบ (ป้องกันการเกิดทับเส้นแล้ววาร์ปกลับทันที)")]
    public float spawnOffset = 1.5f;

    private void Awake()
    {
        // สร้างอัตโนมัติตอนเริ่มเกม (รันไทม์) เพื่อให้ LoadSceneManager หาจุดเกิดเจอทันที
        if (Application.isPlaying)
        {
            GenerateWarps();
        }
    }

    [ContextMenu("Generate Edge Warps")]
    public void GenerateWarps()
    {
        // a) คำนวณขอบเขต (Bounds) อย่างยืดหยุ่น ป้องกันบั๊กไม่พบ SpriteRenderer
        Bounds bounds = new Bounds(transform.position, Vector3.zero);
        SpriteRenderer rend = GetComponent<SpriteRenderer>();
        Collider2D col = GetComponent<Collider2D>();
        SpriteRenderer[] childRenderers = GetComponentsInChildren<SpriteRenderer>();

        if (rend != null) bounds = rend.bounds;
        else if (col != null) bounds = col.bounds;
        else if (childRenderers.Length > 0)
        {
            bounds = childRenderers[0].bounds;
            foreach (var r in childRenderers) bounds.Encapsulate(r.bounds);
        }
        else
        {
            Debug.LogWarning("[EdgeWarpGenerator] ไม่พบ SpriteRenderer หรือ Collider ใดๆ เลย (จะใช้ขนาดจำลอง 10x10)");
            bounds = new Bounds(transform.position, new Vector3(10, 10, 0));
        }

        // b) ลบ GameObject ลูก (Child) เดิมที่เคยสร้างไว้ออกให้หมด (ป้องกันการสร้างซ้ำ)
        // วนลูปจากหลังมาหน้าเพื่อลบ Object
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            // ลบทั้ง Trigger และ SpawnPoint ที่เคยถูกสร้าง
            if (child.GetComponent<EdgeWarpTrigger>() != null || child.GetComponent<PlayerSpawnPoint>() != null)
            {
                if (Application.isPlaying) Destroy(child.gameObject);
                else DestroyImmediate(child.gameObject);
            }
        }

        string sceneName = SceneManager.GetActiveScene().name;

        // c) สร้าง GameObject ลูกขึ้นมาใหม่ตามทิศทางที่มีการใส่ค่า WarpData ไว้
        if (topWarp != null) CreateWarp("top", topWarp, bounds, Vector2.up, sceneName);
        if (bottomWarp != null) CreateWarp("bottom", bottomWarp, bounds, Vector2.down, sceneName);
        if (leftWarp != null) CreateWarp("left", leftWarp, bounds, Vector2.left, sceneName);
        if (rightWarp != null) CreateWarp("right", rightWarp, bounds, Vector2.right, sceneName);
        
        Debug.Log("[EdgeWarpGenerator] สร้าง Edge Warps และ Spawn Points เสร็จสมบูรณ์!");
    }

    private void CreateWarp(string dirName, WarpData data, Bounds bounds, Vector2 direction, string sceneName)
    {
        // 1. สร้าง Trigger
        string triggerName = char.ToUpper(dirName[0]) + dirName.Substring(1) + "WarpTrigger";
        GameObject warpObj = new GameObject(triggerName);
        warpObj.transform.SetParent(transform);
        
        // d) ใส่ BoxCollider2D (ติ๊ก isTrigger = true) และสคริปต์ EdgeWarpTrigger
        BoxCollider2D col = warpObj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        EdgeWarpTrigger trigger = warpObj.AddComponent<EdgeWarpTrigger>();
        trigger.warpData = data;

        // e) คำนวณขนาดและตำแหน่ง (Position & Size) ของ BoxCollider2D ให้ครอบคลุมพอดีกับขอบฉากแต่ละด้านโดยอัตโนมัติ
        Vector2 size = Vector2.zero;
        Vector3 position = bounds.center;

        // คำนวณใน World Space
        if (direction == Vector2.up)
        {
            size = new Vector2(bounds.size.x, triggerThickness);
            position.y = bounds.max.y + (triggerThickness / 2f);
        }
        else if (direction == Vector2.down)
        {
            size = new Vector2(bounds.size.x, triggerThickness);
            position.y = bounds.min.y - (triggerThickness / 2f);
        }
        else if (direction == Vector2.left)
        {
            size = new Vector2(triggerThickness, bounds.size.y);
            position.x = bounds.min.x - (triggerThickness / 2f);
        }
        else if (direction == Vector2.right)
        {
            size = new Vector2(triggerThickness, bounds.size.y);
            position.x = bounds.max.x + (triggerThickness / 2f);
        }

        // เซ็ตตำแหน่งและรีเซ็ตค่า Rotation/Scale ให้เป็น Local ปกติ
        warpObj.transform.position = position;
        warpObj.transform.localRotation = Quaternion.identity;
        warpObj.transform.localScale = Vector3.one;

        // ชดเชย Scale ของ Parent เพื่อให้ขนาดของ Collider ใน World Space ถูกต้องเสมอ
        Vector3 lossyScale = transform.lossyScale;
        col.size = new Vector2(
            size.x / (Mathf.Abs(lossyScale.x) > 0 ? Mathf.Abs(lossyScale.x) : 1f),
            size.y / (Mathf.Abs(lossyScale.y) > 0 ? Mathf.Abs(lossyScale.y) : 1f)
        );

        // 2. สร้าง SpawnPoint ให้อยู่ด้านในฉาก (ร่นระยะเข้ามาด้วย spawnOffset)
        GameObject spawnObj = new GameObject(dirName + "_" + sceneName);
        spawnObj.transform.SetParent(transform);
        
        // ตำแหน่งของ Spawn Point คือเลื่อนจากตำแหน่งของ Trigger เข้ามาด้านในฉาก
        Vector3 spawnPos = position - new Vector3(direction.x, direction.y, 0) * (triggerThickness / 2f + spawnOffset);
        spawnObj.transform.position = spawnPos;
        spawnObj.transform.localRotation = Quaternion.identity;
        spawnObj.transform.localScale = Vector3.one;

        PlayerSpawnPoint spawnPoint = spawnObj.AddComponent<PlayerSpawnPoint>();
        spawnPoint.spawnPointId = dirName + "_" + sceneName; // เช่น "left_Town"

        // ตั้งค่าการหันหน้าและพิกัดให้สอดคล้องกับทิศทาง
        if (direction == Vector2.left) 
        {
            spawnPoint.forceFacingDirection = true;
            spawnPoint.faceRight = true;
            spawnPoint.keepPlayerY = true; // ดึงแกน Y เดิมมาใช้
        }
        else if (direction == Vector2.right)
        {
            spawnPoint.forceFacingDirection = true;
            spawnPoint.faceRight = false;
            spawnPoint.keepPlayerY = true; // ดึงแกน Y เดิมมาใช้
        }
        else if (direction == Vector2.up || direction == Vector2.down)
        {
            spawnPoint.keepPlayerX = true; // ดึงแกน X เดิมมาใช้เวลาเดินขึ้นลง
        }
    }
}
