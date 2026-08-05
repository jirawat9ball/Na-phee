using UnityEngine;
using UnityEngine.InputSystem;

public class HideableObject : MonoBehaviour, IInteractable
{
    public enum HideType { High, Low }
    public HideType hideType;
    
    [Header("Visual Settings")]
    [Tooltip("SpriteRenderer ของจุดซ่อน")]
    public SpriteRenderer hideSpotRenderer;
    [Tooltip("ภาพตอนที่จุดซ่อนว่างอยู่ (เช่น ประตูเปิด)")]
    public Sprite emptySprite;
    [Tooltip("ภาพตอนที่มีคนซ่อนอยู่ (เช่น ประตูปิด)")]
    public Sprite occupiedSprite;
    
    [Header("UI Settings")]
    [Tooltip("UI Icon ที่จะแสดงบนจุดซ่อนเมื่อผู้เล่นเดินมาใกล้")]
    public GameObject indicatorIcon;

    private bool _isOccupied = false;

    private void Awake()
    {
        if (hideSpotRenderer != null && emptySprite != null)
        {
            hideSpotRenderer.sprite = emptySprite;
        }
        if (indicatorIcon != null) indicatorIcon.SetActive(false);
    }

    public void ShowIndicator(bool show)
    {
        if (indicatorIcon != null)
        {
            // จะโชว์ก็ต่อเมื่อให้โชว์และไม่มีคนซ่อนอยู่
            indicatorIcon.SetActive(show && !_isOccupied);
        }
    }

    public void Interact(GameObject interactor)
    {
        PlayerController stealth = interactor.GetComponent<PlayerController>();
        if (stealth != null)
        {
            if (!_isOccupied && !stealth.IsHiding)
            {
                stealth.SetHidingState(true, hideType);
                _isOccupied = true;
                
                // ปิดไอคอนทันทีที่กดซ่อน
                if (indicatorIcon != null) indicatorIcon.SetActive(false);
                
                // เปลี่ยนภาพเป็นตอนถูกใช้งาน
                if (hideSpotRenderer != null && occupiedSprite != null)
                {
                    hideSpotRenderer.sprite = occupiedSprite;
                }
            }
            else if (_isOccupied && stealth.IsHiding)
            {
                stealth.SetHidingState(false, hideType);
                _isOccupied = false;
                
                // เปลี่ยนภาพกลับเป็นตอนว่าง
                if (hideSpotRenderer != null && emptySprite != null)
                {
                    hideSpotRenderer.sprite = emptySprite;
                }
            }
        }
    }

    public string GetInteractionPrompt()
    {
        return "Press [E] to Hide";
    }
}


