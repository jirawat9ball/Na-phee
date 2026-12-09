using UnityEngine;
using System.Collections.Generic;

public class TwistRopeManager : MonoBehaviour
{
    public static TwistRopeManager Instance;
    
    // Hashset สำหรับเก็บคู่การชนของเชือกแต่ละเส้นที่ชนกันอยู่ ณ ปัจจุบัน
    private HashSet<string> activeCollisions = new HashSet<string>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RegisterCollision(int ropeA, int ropeB, int segA, int segB)
    {
        if (ropeA == ropeB) return; // เราจะไม่นับกรณีที่เชือกเส้นเดียวกันชนกันเอง
        activeCollisions.Add(GetCollisionKey(ropeA, ropeB, segA, segB));
    }

    public void UnregisterCollision(int ropeA, int ropeB, int segA, int segB)
    {
        if (ropeA == ropeB) return;
        string key = GetCollisionKey(ropeA, ropeB, segA, segB);
        
        if (activeCollisions.Contains(key))
        {
            activeCollisions.Remove(key);
            CheckWinCondition(); // ทุกครั้งที่เชือกแยกออกจากกัน ให้เช็คเงื่อนไขชนะ
        }
    }

    private string GetCollisionKey(int r1, int r2, int s1, int s2)
    {
        // จัดเรียง Key ให้ตรงกันเสมอ ไม่ว่า A จะชน B หรือ B ชน A
        if (r1 < r2) return $"{r1}_{s1}-{r2}_{s2}";
        return $"{r2}_{s2}-{r1}_{s1}";
    }

    void CheckWinCondition()
    {
        if (activeCollisions.Count == 0)
        {
            Debug.Log("LEVEL CLEAR! เชือกทุกเส้นถูกแก้ปมเรียบร้อยแล้ว!");
            // สามารถเขียนโค้ดเรียก UI ชนะ หรือเปลี่ยนด่านตรงนี้ได้เลย
        }
    }
}

// หมายเหตุ: สคริปต์นี้ถูกแปะให้อัตโนมัติด้วย RopeGenerator.cs ไม่ต้องแปะเอง
public class RopeSegmentTracker : MonoBehaviour
{
    public int ropeId;
    public int segmentId;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out RopeSegmentTracker other))
        {
            if (TwistRopeManager.Instance != null)
                TwistRopeManager.Instance.RegisterCollision(ropeId, other.ropeId, segmentId, other.segmentId);
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out RopeSegmentTracker other))
        {
            if (TwistRopeManager.Instance != null)
                TwistRopeManager.Instance.UnregisterCollision(ropeId, other.ropeId, segmentId, other.segmentId);
        }
    }
}
