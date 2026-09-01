using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Tooltip("ลาก Component IInventorySystem จาก Player มาใส่ (ถ้าไม่ใส่จะหาอัตโนมัติ)")]
    public MonoBehaviour inventorySystemComponent; 
    private IInventorySystem _inventory;

    [Tooltip("เอา Image เปล่าๆ มาใส่ในช่องนี้ (รูปจะเปลี่ยนเป็นไอเทมที่ถือ)")]
    public Image[] slotIcons;

    private void Start()
    {
        if (inventorySystemComponent != null)
        {
            _inventory = inventorySystemComponent as IInventorySystem;
        }
        
        if (_inventory == null && PlayerController.Instance != null)
        {
            _inventory = PlayerController.Instance.GetComponent<IInventorySystem>();
        }

        if (_inventory != null)
        {
            _inventory.OnInventoryChanged += UpdateUI;
            UpdateUI(); // อัปเดตครั้งแรก
        }
        else
        {
            Debug.LogWarning("[InventoryUI] ไม่พบ IInventorySystem ในฉาก");
        }
    }

    private void UpdateUI()
    {
        if (_inventory == null || slotIcons == null) return;

        int maxSlots = _inventory.GetMaxSlots();

        for (int i = 0; i < slotIcons.Length; i++)
        {
            // ถ้ามีช่องให้แสดงผล
            if (i < maxSlots)
            {
                slotIcons[i].gameObject.SetActive(true);
                ItemData item = _inventory.GetItem(i);

                if (item != null)
                {
                    // ดึงรูปจาก ItemData (Scriptable Object) โดยตรง
                    if (item.icon != null)
                    {
                        slotIcons[i].sprite = item.icon;
                        slotIcons[i].color = Color.white;
                    }
                    else
                    {
                        // ไอเทมไม่มีรูป (ใส่สีเขียวบอกว่ามีของ)
                        slotIcons[i].sprite = null;
                        slotIcons[i].color = Color.green;
                    }
                }
                else
                {
                    // ช่องว่าง (ล้างรูป)
                    slotIcons[i].sprite = null;
                    slotIcons[i].color = new Color(1, 1, 1, 0.3f); // สีจางๆ แปลว่าว่าง
                }
            }
            else
            {
                // ปิดช่องที่เกินกำหนด (เช่น ใส่มา 3 ช่อง แต่โหมดนี้ถือ 1 ชิ้น)
                slotIcons[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnDestroy()
    {
        if (_inventory != null)
        {
            _inventory.OnInventoryChanged -= UpdateUI;
        }
    }
}
