using UnityEngine;

public class RopeGenerator : MonoBehaviour
{
    [Header("Rope Identity")]
    public int ropeId; // สำคัญมาก เพื่อให้ TwistRopeManager รู้ว่านี่คือเชือกเส้นไหน

    [Header("Rope Settings")]
    public int segmentCount = 20; // จำนวนข้อเชือก
    public float gap = 0.05f; // ช่องว่างเล็กๆ เพื่อกันไม่ให้ข้อเชือกซ้อนทับกันตอนเริ่ม
    
    [Header("Prefabs")]
    public GameObject segmentPrefab;
    public GameObject pinPrefab;

    [Header("Setup")]
    public Transform startPoint;
    public Transform endPoint;

    [Header("Initial Twist Setup")]
    public bool generateTwisted = false; // เปิดเพื่อให้สร้างเชือกแบบหมุนเกลียว
    public float twistRadius = 0.5f;
    public float twistFrequency = 2f; // จำนวนรอบที่พันกัน

    void Start()
    {
        GenerateRope();
    }

    void GenerateRope()
    {
        Vector3 direction = (endPoint.position - startPoint.position).normalized;
        float totalDistance = Vector3.Distance(startPoint.position, endPoint.position);
        float segmentLength = totalDistance / segmentCount;

        Rigidbody previousRb = null;

        for (int i = 0; i <= segmentCount; i++)
        {
            Vector3 position = startPoint.position + direction * (segmentLength * i);
            
            // เพิ่มการบิดเกลียวทางคณิตศาสตร์ตอนสร้าง ถ้าเราเลือกติ๊กไว้
            if (generateTwisted)
            {
                float progress = (float)i / segmentCount;
                float angle = progress * Mathf.PI * 2f * twistFrequency;
                
                // ให้บิดไปมาตามระนาบ XZ
                Vector3 offset = new Vector3(Mathf.Cos(angle) * twistRadius, 0, Mathf.Sin(angle) * twistRadius);
                position += offset;
            }

            GameObject segment;

            if (i == 0 || i == segmentCount)
            {
                // สร้างหมุด (Pin) ที่จุดเริ่มต้นและจุดสิ้นสุด
                segment = Instantiate(pinPrefab, position, Quaternion.identity, transform);
                segment.name = $"Rope{ropeId}_Pin_{i}";
                Rigidbody rb = segment.GetComponent<Rigidbody>();
                previousRb = rb;
                continue; 
            }
            else
            {
                // สร้างข้อเชือก (Rope Segments)
                segment = Instantiate(segmentPrefab, position, Quaternion.LookRotation(direction), transform);
                segment.name = $"Rope{ropeId}_Segment_{i}";

                // แนบตัวตรวจสอบการชน (Collision Tracker) ไปด้วย
                RopeSegmentTracker tracker = segment.AddComponent<RopeSegmentTracker>();
                tracker.ropeId = this.ropeId;
                tracker.segmentId = i;

                Rigidbody rb = segment.GetComponent<Rigidbody>();
                
                // ตั้งค่า Configurable Joint
                ConfigurableJoint joint = segment.AddComponent<ConfigurableJoint>();
                joint.connectedBody = previousRb;
                joint.autoConfigureConnectedAnchor = false;
                joint.connectedAnchor = new Vector3(0, 0, (segmentLength / 2f) + gap);
                joint.anchor = new Vector3(0, 0, -(segmentLength / 2f) - gap);

                // ล็อกแกน XYZ ไม่ให้ข้อเชือกยืดออกจากกัน
                joint.xMotion = ConfigurableJointMotion.Locked;
                joint.yMotion = ConfigurableJointMotion.Locked;
                joint.zMotion = ConfigurableJointMotion.Locked;

                // หัวใจหลักของการกันแรงบิด: ล็อกการบิดหมุนแกน Z แต่ยอมให้งอได้ในแกน X และ Y
                joint.angularXMotion = ConfigurableJointMotion.Limited;
                joint.angularYMotion = ConfigurableJointMotion.Limited;
                joint.angularZMotion = ConfigurableJointMotion.Locked; // ป้องกันอาการ "Twist Explosion" (เชือกระเบิด)

                SoftJointLimit limit = new SoftJointLimit() { limit = 60f }; // องศาสูงสุดที่ยอมให้เชือกงอได้
                joint.highAngularXLimit = limit;
                joint.lowAngularXLimit = limit;
                joint.angularYLimit = limit;

                previousRb = rb;
            }
        }
    }
}
