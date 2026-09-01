using UnityEngine;

[CreateAssetMenu(fileName = "New Item Data", menuName = "Na-phee/Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    public enum ItemType
    {
        General,
        Healing,
        Key
    }

    [Header("Item Info")]
    public ItemType itemType = ItemType.General;
    public string itemName = "New Item";
    
    [TextArea]
    public string description;
    public Sprite icon;
    
    [Tooltip("Prefab ของไอเทมนี้เวลาโยนลงพื้น")]
    public GameObject dropPrefab;

    // คืนค่า true ถ้าใช้งานสำเร็จและต้องการให้ลบออกจากกระเป๋า, คืนค่า false ถ้าใช้ไม่ได้หรือห้ามลบทิ้ง
    public virtual bool Use(GameObject user)
    {
        PlayerController player = user.GetComponent<PlayerController>();

        switch (itemType)
        {
            case ItemType.Healing:
                if (player != null && player.CurrentState != PlayerController.HPState.Normal)
                {
                    player.UseHealingItem();
                    Debug.Log($"ใช้ {itemName} สำเร็จ! ฟื้นฟูร่างกายแล้ว");
                    return true; // สำเร็จ ให้ไอเทมหายไป
                }
                Debug.Log($"ร่างกายปกติอยู่แล้ว ไม่จำเป็นต้องใช้ {itemName}");
                return false; // ไม่สำเร็จ ไอเทมยังอยู่

            case ItemType.Key:
                Debug.Log($"กุญแจ {itemName} ไม่สามารถกดใช้งานจากกระเป๋าได้ ต้องเดินไปหน้าประตูแล้วกด Interact เท่านั้น");
                return false;

            default:
                Debug.Log($"พยายามใช้งานไอเทม: {itemName} แต่ไม่มีการระบุเจาะจง");
                return false;
        }
    }
}
