using UnityEngine;

public class InstinctIndicator : MonoBehaviour
{
    public enum DangerLevel { Safe, Close, VeryClose }
    
    [Header("Indicator Visuals")]
    public Color safeColor = Color.blue; // 1 scene away
    public Color closeColor = Color.yellow; // within 1 scene
    public Color veryCloseColor = Color.red; // very close / same room

    [Tooltip("ใส่ SpriteRenderer ของ Player ตรงนี้เพื่อเปลี่ยนสีตัวละคร")]
    public SpriteRenderer playerSprite;

    private void Awake()
    {
        if (playerSprite == null)
        {
            playerSprite = GetComponent<SpriteRenderer>();
        }
        
        // ตั้งสีเริ่มต้นให้เป็นตอนที่ปลอดภัย
        UpdateDangerLevel(DangerLevel.Safe);
    }

    public void UpdateDangerLevel(DangerLevel level)
    {
        if (playerSprite == null) return;

        switch (level)
        {
            case DangerLevel.Safe:
                playerSprite.color = safeColor;
                break;
            case DangerLevel.Close:
                playerSprite.color = closeColor;
                break;
            case DangerLevel.VeryClose:
                playerSprite.color = veryCloseColor;
                break;
        }
    }
}

