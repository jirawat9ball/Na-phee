using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class InteractWarp : MonoBehaviour, IInteractable
{
    [Header("Warp Settings")]
    public WarpData warpData;
    
    [Header("UI Settings")]
    [Tooltip("เอาไว้ลากรูปรถเข็นหรือปุ่ม E มาใส่ใน Inspector เพื่อแสดงปุ่มให้กด")]
    public GameObject interactIndicator;

    [Tooltip("ข้อความที่จะแสดงเมื่อผู้เล่นเดินมาใกล้แล้วกดปุ่ม")]
    public string promptMessage = "เปิดประตู";

    private void Start()
    {
        // ปิด Indicator ไว้ตอนเริ่มต้น
        if (interactIndicator != null)
        {
            interactIndicator.SetActive(false);
        }
    }

    public void Interact(GameObject interactor)
    {
        if (warpData != null)
        {
            if (LoadSceneManager.Instance != null)
            {
                // เรียกใช้ฟังก์ชัน LoadScene พร้อมส่งข้อมูลฉากและไอดีจุดเกิดไปให้
                LoadSceneManager.Instance.LoadScene(warpData.targetScene, warpData.spawnPointId);
            }
            else
            {
                Debug.LogWarning("[InteractWarp] ไม่พบ LoadSceneManager ในฉาก กรุณาเพิ่มเข้าไปด้วย");
            }
        }
        else
        {
            Debug.LogWarning("[InteractWarp] ยังไม่ได้ตั้งค่า WarpData");
        }
    }

    public string GetInteractionPrompt()
    {
        return promptMessage;
    }

    public void ShowIndicator(bool show)
    {
        if (interactIndicator != null)
        {
            interactIndicator.SetActive(show);
        }
    }
}
