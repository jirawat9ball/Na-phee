using UnityEngine;

[RequireComponent(typeof(UniqueID))]
public class ItemPickup : MonoBehaviour, IInteractable
{
    public ItemData itemData;
    
    [Tooltip("เอาไว้ลากรูปรถเข็นหรือปุ่ม E มาใส่ใน Inspector")]
    public GameObject interactIndicator;

    private UniqueID _uniqueID;

    private void Start()
    {
        _uniqueID = GetComponent<UniqueID>();
        
        if (SaveManager.Instance == null)
        {
            Debug.LogWarning($"[ItemPickup] SaveManager is null! ไม่สามารถเช็คได้ว่าไอเทมชิ้นนี้ ({_uniqueID.id}) เคยถูกเก็บไปหรือยัง");
            return;
        }

        // เช็คว่าไอเทมชิ้นนี้เคยถูกเก็บไปหรือยังในเซฟ
        if (SaveManager.Instance.IsItemCollected(_uniqueID.id))
        {
            Debug.Log($"[ItemPickup] ไอเทม {_uniqueID.id} เคยถูกเก็บไปแล้ว -> กำลังทำลายทิ้ง");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log($"[ItemPickup] ไอเทม {_uniqueID.id} ยังไม่เคยถูกเก็บ -> เกิดตามปกติ");
        }
    }

    public void Interact(GameObject interactor)
    {
        if (itemData == null) return;

        IInventorySystem inventory = interactor.GetComponent<IInventorySystem>();
        if (inventory != null)
        {
            if (inventory.AddItem(itemData))
            {
                // บันทึกว่าเก็บไปแล้ว
                if (SaveManager.Instance != null)
                {
                    SaveManager.Instance.AddCollectedItem(_uniqueID.id);
                    Debug.Log($"[ItemPickup] บันทึกไอเทม {_uniqueID.id} ลงใน SaveManager สำเร็จ");
                }
                else
                {
                    Debug.LogWarning($"[ItemPickup] SaveManager is null! ไม่สามารถบันทึกได้ว่าเก็บไอเทม {_uniqueID.id} ไปแล้ว");
                }

                // เก็บสำเร็จ ทำลาย GameObject ที่พื้นทิ้งเลย
                Destroy(gameObject);
            }
        }
    }

    public string GetInteractionPrompt()
    {
        return itemData != null ? $"เก็บ {itemData.itemName}" : "เก็บไอเทม";
    }

    public void ShowIndicator(bool show)
    {
        if (interactIndicator != null)
        {
            interactIndicator.SetActive(show);
        }
    }
}
