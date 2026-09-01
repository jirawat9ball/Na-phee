using UnityEngine;
using System;

public interface IInventorySystem
{
    // อีเวนต์ที่จะทำงานเมื่อของในกระเป๋ามีการเปลี่ยนแปลง (ใช้ให้ UI อัปเดต)
    event Action OnInventoryChanged;

    // คืนค่า ItemData ของไอเทมในช่องนั้นๆ (เอาไว้ให้ UI ดึงรูปไปโชว์)
    ItemData GetItem(int slotIndex);
    // คืนค่า true ถ้าเก็บสำเร็จ, false ถ้าช่องเต็ม
    bool AddItem(ItemData item);
    
    // ใช้ไอเทมในช่องที่กำหนด
    void UseItem(int slotIndex);
    
    // ทิ้งไอเทมลงพื้น
    void DropItem(int slotIndex);
    
    // ดึงจำนวนช่องเก็บของสูงสุด
    int GetMaxSlots();
}
