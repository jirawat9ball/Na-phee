using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FreeDragPin : MonoBehaviour
{
    [Header("Drag Settings")]
    public float hoverHeight = 1.5f; // ความสูงเวลาเรียกลอยตัว
    
    private Camera mainCamera;
    private Plane dragPlane;
    private bool isDragging = false;
    private Rigidbody rb;
    private float originalY;

    void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; 
        originalY = transform.position.y;
    }

    void OnMouseDown()
    {
        isDragging = true;
        // สร้างระนาบสมมติทางคณิตศาสตร์บนแกน XZ ตามความสูงที่ลอยอยู่
        dragPlane = new Plane(Vector3.up, new Vector3(0, originalY + hoverHeight, 0));
        
        // ทำให้หมุดลอยขึ้นเล็กน้อย
        Vector3 hoverPos = transform.position;
        hoverPos.y = originalY + hoverHeight;
        transform.position = hoverPos;
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;

        // ยิง Ray จากเมาส์ไปชนระนาบสมมติที่เราสร้างไว้
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (dragPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            // เคลื่อนที่ Rigidbody ด้วย MovePosition เพื่อให้ฟิสิกส์ของเชือกตามมาอย่างเสถียร
            rb.MovePosition(hitPoint);
        }
    }

    void OnMouseUp()
    {
        isDragging = false;
        // ปล่อยหมุดตกลงกลับไปที่ความสูงระดับพื้นดิน
        Vector3 dropPos = transform.position;
        dropPos.y = originalY;
        transform.position = dropPos;
        rb.MovePosition(dropPos);
    }
}
