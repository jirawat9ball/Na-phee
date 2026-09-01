using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    public ItemData itemData;
    
    [Tooltip("เอาไว้ลากรูปรถเข็นหรือปุ่ม E มาใส่ใน Inspector")]
    public GameObject interactIndicator;

    public void Interact(GameObject interactor)
    {
        if (itemData == null) return;

        IInventorySystem inventory = interactor.GetComponent<IInventorySystem>();
        if (inventory != null)
        {
            if (inventory.AddItem(itemData))
            {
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
