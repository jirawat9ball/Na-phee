using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("ลาก Player หรือ GameObject ที่มี PlayerController มาใส่")]
    public PlayerController playerController;
    
    [Header("UI Elements")]
    [Tooltip("ลาก Icon ลูกไฟทั้ง 3 ลูกมาใส่ในนี้ (เรียงจากซ้ายไปขวา หรือลูกที่ 1, 2, 3)")]
    public GameObject[] fireballIcons; // ควรมี 3 ลูก

    private void Start()
    {
        // หากไม่ได้ลากมาใส่ใน Inspector ให้ลองหาจากใน Scene
        if (playerController == null)
        {
            playerController = FindFirstObjectByType<PlayerController>();
        }

        if (playerController != null)
        {
            playerController.OnStateChanged += UpdateHealthUI;
            // อัปเดต UI ครั้งแรกตอนเริ่มเกมให้ตรงกับสถานะปัจจุบัน
            UpdateHealthUI(playerController.CurrentState);
        }
        else
        {
            Debug.LogWarning("[PlayerHealthUI] ไม่พบ PlayerController กรุณาลากใส่ใน Inspector");
        }
    }

    private void OnDestroy()
    {
        // ยกเลิกการผูก Event เมื่อ Object นี้ถูกทำลาย เพื่อป้องกัน Memory Leak
        if (playerController != null)
        {
            playerController.OnStateChanged -= UpdateHealthUI;
        }
    }

    private void UpdateHealthUI(PlayerController.HPState currentState)
    {
        int currentHP = 0;
        
        // แปลงสถานะร่างกายเป็นจำนวนลูกไฟ
        switch (currentState)
        {
            case PlayerController.HPState.Normal:
                currentHP = 3;
                break;
            case PlayerController.HPState.LimbLoss:
                currentHP = 2;
                break;
            case PlayerController.HPState.Skull:
                currentHP = 1;
                break;
        }

        // เปิด/ปิดลูกไฟตามจำนวน HP ที่เหลืออยู่
        for (int i = 0; i < fireballIcons.Length; i++)
        {
            if (fireballIcons[i] != null)
            {
                // ถ้า index น้อยกว่าจำนวน HP ที่มี ให้เปิดใช้งาน (SetActive = true) 
                // เช่น มี HP 2 ลูก (index 0, 1) จะถูกเปิดใช้งาน, index 2 จะถูกปิด
                fireballIcons[i].SetActive(i < currentHP);
            }
        }
    }
}
