using System.Collections.Generic;
using UnityEngine;

namespace TangleMaster2D
{
    [RequireComponent(typeof(LineRenderer))]
    public class RopeController : MonoBehaviour
    {
        [Header("Anchors")]
        public Transform anchorA; 
        public Transform anchorB; 

        [Header("Physics Generation")]
        [Tooltip("จำนวนข้อต่อเชือก (ยิ่งเยอะยิ่งโค้งเนียน แต่กินสเปค แนะนำ 10-20)")]
        public int segmentCount = 15;
        [Tooltip("ความหนาของเส้นเชือก (ปรับให้เหมาะกับสเกลเกมของคุณ)")]
        public float thickness = 1f;

        [Header("Visuals & Sorting")]
        [Tooltip("วัสดุสำหรับใช้วาดเส้นเชือก (ถ้ามี Material แบบ 3D Lit จะสวยมาก)")]
        public Material ropeMaterial;
        [Tooltip("สีของเชือก")]
        public Color ropeColor = Color.black;
        [Tooltip("ชื่อ Sorting Layer (สำหรับ 2D) หรือปล่อยว่างสำหรับ 3D ปกติ")]
        public string sortingLayerName = "Default";
        public int sortingOrder = 5;

        private LineRenderer _lineRenderer;
        public List<CapsuleCollider> segmentColliders = new List<CapsuleCollider>();
        private List<Transform> _segments = new List<Transform>();

        private void Start()
        {
            GeneratePhysicsRope();
        }

        private void GeneratePhysicsRope()
        {
            if (anchorA == null || anchorB == null)
            {
                Debug.LogWarning("RopeController ขาด AnchorA หรือ AnchorB");
                return;
            }

            _lineRenderer = GetComponent<LineRenderer>();
            _lineRenderer.positionCount = segmentCount;
            _lineRenderer.startWidth = thickness;
            _lineRenderer.endWidth = thickness;
            _lineRenderer.numCapVertices = 5;
            _lineRenderer.numCornerVertices = 5;
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.sortingLayerName = sortingLayerName;
            _lineRenderer.sortingOrder = sortingOrder;
            
            if (ropeMaterial != null) 
            {
                _lineRenderer.material = ropeMaterial;
            }
            else
            {
                Shader defaultShader = Shader.Find("Sprites/Default");
                if (defaultShader != null)
                {
                    _lineRenderer.material = new Material(defaultShader);
                }
            }
            
            _lineRenderer.startColor = ropeColor;
            _lineRenderer.endColor = ropeColor;

            Vector3 startPos = anchorA.position;
            Vector3 endPos = anchorB.position;
            
            Rigidbody previousRb = anchorA.GetComponent<Rigidbody>();
            if (previousRb == null)
            {
                Debug.LogError("AnchorA ต้องมี Rigidbody (3D)");
                return;
            }

            for (int i = 0; i < segmentCount; i++)
            {
                float t = i / (float)(segmentCount - 1);
                Vector3 pos = Vector3.Lerp(startPos, endPos, t);
                pos.z = 0f;

                GameObject seg = new GameObject($"Segment_{i}");
                seg.transform.position = pos;
                seg.transform.SetParent(transform);
                
                // หันหน้า (Z-axis) ไปยังหมุดปลายทาง เพื่อให้ Collider เรียงตัวตามแนวเชือก
                if (endPos != startPos)
                {
                    seg.transform.rotation = Quaternion.LookRotation(endPos - startPos);
                }

                CapsuleCollider col = seg.AddComponent<CapsuleCollider>();
                col.radius = thickness / 2f;
                // ตั้งความยาวของแคปซูลให้ครอบคลุมระยะห่างระหว่างปล้อง
                col.height = Vector3.Distance(startPos, endPos) / (segmentCount - 1);
                col.direction = 2; // ชี้ไปตามแกน Z (ที่เราหันหน้าไว้)
                segmentColliders.Add(col);

                Rigidbody rb = seg.AddComponent<Rigidbody>();
                rb.mass = 1f;
                rb.linearDamping = 5f;
                rb.angularDamping = 5f;
                rb.useGravity = false;
                
                // เปิดโหมดป้องกันการทะลุ (Continuous Dynamic) เวลาดึงเชือกเร็วๆ
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

                // ปลดล็อคแกนหมุนทั้งหมด เพื่อให้เชือกสามารถ "โค้งข้าม" (โก่งตัวในแกน Z) เชือกเส้นอื่นได้
                rb.constraints = RigidbodyConstraints.None;

                // ใช้ SpringJoint แทน CharacterJoint เพื่อให้เชือกยืดหยุ่น(ยืด-หดได้) เหมือนหนังสติ๊ก
                // เวลาย้ายหมุดไกลกว่าความยาวเชือก ฟิสิกส์จะได้ไม่ระเบิด
                SpringJoint joint = seg.AddComponent<SpringJoint>();
                joint.connectedBody = previousRb;
                
                // ตั้งค่าจุดเชื่อมให้แม่นยำ
                joint.autoConfigureConnectedAnchor = false;
                
                if (i == 0) // เชื่อมกับ AnchorA
                {
                    joint.connectedAnchor = anchorA.InverseTransformPoint(pos);
                    joint.anchor = Vector3.zero;
                }
                else // เชื่อมกับ Segment ก่อนหน้า
                {
                    joint.connectedAnchor = Vector3.zero; 
                    joint.anchor = seg.transform.InverseTransformPoint(_segments[i-1].position);
                }

                // ตั้งค่าความแข็งของสปริง (ยิ่งเยอะยิ่งตึง)
                joint.spring = 1000f;
                joint.damper = 50f;
                joint.maxDistance = 0f;

                _segments.Add(seg.transform);
                previousRb = rb;
            }

            // ชิ้นสุดท้ายเชื่อมกับ AnchorB
            Rigidbody rbB = anchorB.GetComponent<Rigidbody>();
            if (rbB != null)
            {
                SpringJoint endJoint = _segments[_segments.Count - 1].gameObject.AddComponent<SpringJoint>();
                endJoint.connectedBody = rbB;
                endJoint.autoConfigureConnectedAnchor = false;
                endJoint.anchor = _segments[_segments.Count - 1].InverseTransformPoint(anchorB.position);
                endJoint.connectedAnchor = Vector3.zero;
                
                endJoint.spring = 1000f;
                endJoint.damper = 50f;
                endJoint.maxDistance = 0f;
            }

            // ปิดการชนกันเองของข้อต่อในเชือกเส้นเดียวกัน (แก้ปัญหาฟิสิกส์ระเบิด)
            for (int i = 0; i < segmentColliders.Count; i++)
            {
                for (int j = i + 1; j < segmentColliders.Count; j++)
                {
                    Physics.IgnoreCollision(segmentColliders[i], segmentColliders[j]);
                }
                
                // ปิดการชนกับ Anchor เพื่อไม่ให้ปลายเชือกดีด
                Collider colA = anchorA.GetComponent<Collider>();
                Collider colB = anchorB.GetComponent<Collider>();
                if (colA != null) Physics.IgnoreCollision(segmentColliders[i], colA);
                if (colB != null) Physics.IgnoreCollision(segmentColliders[i], colB);
            }
            
            UpdateLineRenderer();
        }

        private void Update()
        {
            UpdateLineRenderer();
        }

        private void UpdateLineRenderer()
        {
            if (_lineRenderer != null && _segments.Count > 0)
            {
                for (int i = 0; i < _segments.Count; i++)
                {
                    _lineRenderer.SetPosition(i, _segments[i].position);
                }
            }
        }
    }
}
