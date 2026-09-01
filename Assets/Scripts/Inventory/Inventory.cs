using UnityEngine;
using System.Collections.Generic;
using System;

public class Inventory : MonoBehaviour, IInventorySystem
{
    public event Action OnInventoryChanged;

    public int maxSlots = 3;
    
    [Header("Debug Info")]
    [SerializeField]
    private List<ItemData> inventory = new List<ItemData>();

    public int GetMaxSlots() => maxSlots;

    public ItemData GetItem(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < inventory.Count) return inventory[slotIndex];
        return null;
    }

    public bool AddItem(ItemData item)
    {
        if (inventory.Count >= maxSlots)
        {
            Debug.Log("[Inventory] กระเป๋าเต็ม!");
            return false;
        }

        inventory.Add(item);
        Debug.Log($"[Inventory] เก็บ {item.itemName} เข้ากระเป๋าช่องที่: {inventory.Count - 1}");
        OnInventoryChanged?.Invoke(); // แจ้งเตือน UI
        return true;
    }

    public void UseItem(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < inventory.Count)
        {
            ItemData itemObj = inventory[slotIndex];
            if (itemObj == null) 
            {
                inventory.RemoveAt(slotIndex); // เคลียร์ช่องว่าง
                OnInventoryChanged?.Invoke(); // แจ้งเตือน UI
                return;
            }

            // สั่งใช้งาน (เรียกใช้ฟังก์ชัน Use ใน ItemData)
            bool isUsed = itemObj.Use(this.gameObject);
            
            // ถ้าใช้สำเร็จ ให้ลบไอเทมออกจากช่องนั้น
            if (isUsed)
            {
                inventory.RemoveAt(slotIndex);
                OnInventoryChanged?.Invoke(); // แจ้งเตือน UI
            }
        }
    }

    public void DropItem(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < inventory.Count)
        {
            ItemData itemToDrop = inventory[slotIndex];
            if (itemToDrop != null && itemToDrop.dropPrefab != null)
            {
                // โยนลงพื้น (สร้าง GameObject ใหม่จาก Prefab)
                Instantiate(itemToDrop.dropPrefab, transform.position, Quaternion.identity);
                Debug.Log($"[Inventory] ทิ้งไอเทม {itemToDrop.itemName} จากกระเป๋าลงพื้น");
            }
            inventory.RemoveAt(slotIndex);
            OnInventoryChanged?.Invoke(); // แจ้งเตือน UI
        }
    }
}
