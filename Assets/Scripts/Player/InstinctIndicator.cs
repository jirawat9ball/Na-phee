using UnityEngine;

public class InstinctIndicator : MonoBehaviour
{
    public enum DangerLevel { Safe, Close, VeryClose }
    
    [Header("Indicator Visuals")]
    public Color safeColor = Color.blue; // 1 scene away
    public Color closeColor = Color.yellow; // within 1 scene
    public Color veryCloseColor = Color.red; // very close / same room

    [Header("Detection Settings")]
    public float closeDistance = 15f; // ระยะที่จะเริ่มเป็นสีเหลือง
    public float veryCloseDistance = 7f; // ระยะที่จะเริ่มเป็นสีแดง
    public float checkInterval = 0.25f; // ตรวจสอบทุกๆ 0.25 วินาที (เพื่อไม่ให้กินสเปค)

    [Tooltip("ใส่ SpriteRenderer ของตา Player ตรงนี้เพื่อเปลี่ยนสีตา")]
    public SpriteRenderer eyeSpriteRenderer;

    private float _timer = 0f;

    private void Awake()
    {
        if (eyeSpriteRenderer == null)
        {
            // พยายามดึงจาก PlayerController หากอยู่บน GameObject เดียวกัน
            PlayerController player = GetComponent<PlayerController>();
            if (player != null)
            {
                eyeSpriteRenderer = player.eyeSpriteRenderer;
            }

            // ถ้ายังไม่ได้อีก ค่อยดึงจากตัวเอง
            if (eyeSpriteRenderer == null)
            {
                eyeSpriteRenderer = GetComponent<SpriteRenderer>();
            }
        }
        
        // ตั้งสีเริ่มต้นให้เป็นตอนที่ปลอดภัย
        UpdateDangerLevel(DangerLevel.Safe);
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= checkInterval)
        {
            _timer = 0f;
            CheckEnemiesDistance();
        }
    }

    private void CheckEnemiesDistance()
    {
        // ค้นหาผีทั้งหมดในฉาก
        EnemyAI[] enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        
        if (enemies.Length == 0)
        {
            UpdateDangerLevel(DangerLevel.Safe);
            return;
        }

        float closestDist = float.MaxValue;
        
        foreach (var enemy in enemies)
        {
            // ถ้าศัตรูตายแล้ว หรือถูกปิดการใช้งาน ก็ข้ามไป
            if (enemy.currentState == EnemyAI.EnemyState.Despawned) continue;

            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
            }
        }

        // ประเมินระดับความอันตรายจากระยะที่ใกล้ที่สุด
        if (closestDist <= veryCloseDistance)
        {
            UpdateDangerLevel(DangerLevel.VeryClose);
        }
        else if (closestDist <= closeDistance)
        {
            UpdateDangerLevel(DangerLevel.Close);
        }
        else
        {
            UpdateDangerLevel(DangerLevel.Safe);
        }
    }

    public void UpdateDangerLevel(DangerLevel level)
    {
        if (eyeSpriteRenderer == null) return;

        switch (level)
        {
            case DangerLevel.Safe:
                eyeSpriteRenderer.color = safeColor;
                break;
            case DangerLevel.Close:
                eyeSpriteRenderer.color = closeColor;
                break;
            case DangerLevel.VeryClose:
                eyeSpriteRenderer.color = veryCloseColor;
                break;
        }
    }
}

