using UnityEngine;
using UnityEngine.EventSystems;

namespace TangleMaster2D
{
    [RequireComponent(typeof(SphereCollider))]
    [RequireComponent(typeof(Rigidbody))]
    public class Peg : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Settings")]
        [Tooltip("ความสูงที่หมุดจะลอยขึ้นมาเมื่อถูกลาก (แกน Z) เพื่อข้ามเชือกเส้นอื่น แนะนำค่าติดลบ เช่น -3")]
        public float liftHeight = -3f;
        
        private Rigidbody _rb;
        private Camera _mainCamera;
        private bool _isDragging = false;
        private RectTransform _rectTransform;
        private float _originalZ;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _mainCamera = Camera.main;
            if (_mainCamera == null) 
            {
                _mainCamera = FindFirstObjectByType<Camera>();
            }
            
            _rectTransform = GetComponent<RectTransform>();

            // หมุดเป็น Kinematic เพราะเราจะควบคุมมันด้วยเมาส์
            _rb.isKinematic = true; 
            _rb.useGravity = false;
            
            // ล็อคการขยับแกน Z และล็อคการหมุนทุกแกน (ยกเว้นเราจะขยับ Z เองตอนยกลอย)
            _rb.constraints = RigidbodyConstraints.FreezeRotation;
            
            var col = GetComponent<SphereCollider>();
            if (col.radius < 0.5f) col.radius = 0.5f;

            // บันทึกตำแหน่งแกน Z เริ่มต้นไว้ เพื่อตอนปล่อยจะได้กลับไปที่เดิม
            _originalZ = transform.position.z;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isDragging = true;
            transform.localScale = Vector3.one * 1.2f;

            // ยกหมุดให้ลอยขึ้นเหนือเชือกเส้นอื่นๆ ทันที
            Vector3 pos = transform.position;
            pos.z = liftHeight;
            _rb.MovePosition(pos);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging) return;

            Vector3 worldPoint = transform.position;
            
            // ถ้าย้ายด้วย UI Canvas (มี EventData)
            if (eventData != null && _rectTransform != null && _rectTransform.parent != null && 
                RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform.parent as RectTransform, eventData.position, eventData.pressEventCamera, out worldPoint))
            {
                worldPoint.z = liftHeight;
                _rb.MovePosition(worldPoint);
            }
            else // ถ้าย้ายด้วย 2D Sprite ปกติ
            {
                if (_mainCamera != null)
                {
#if ENABLE_INPUT_SYSTEM
                    Vector2 screenPos = UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.position.ReadValue() : Vector2.zero;
#else
                    Vector2 screenPos = Input.mousePosition;
#endif
                    worldPoint = _mainCamera.ScreenToWorldPoint(screenPos);
                    worldPoint.z = liftHeight;
                    _rb.MovePosition(worldPoint);
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_isDragging) return;
            _isDragging = false;
            
            transform.localScale = Vector3.one;

            // กดหมุดกลับลงไปที่ระดับความลึกเดิมของมัน (แทนที่จะฝืนเป็น 0)
            Vector3 pos = transform.position;
            pos.z = _originalZ;
            _rb.MovePosition(pos);
            transform.position = pos; // บังคับเปลี่ยนตำแหน่งทันที
            
            // วางหมุดตรงไหนก็ได้ตามใจชอบ แล้วเช็กว่าชนะหรือยัง
            if (TangleGameManager.Instance != null)
            {
                TangleGameManager.Instance.CheckWinCondition();
            }
        }

        private void Update()
        {
            if (_mainCamera == null) return;

            bool isMouseDown = false;
            bool isMouseHeld = false;
            bool isMouseUp = false;
            Vector2 mouseScreenPos = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            if (UnityEngine.InputSystem.Mouse.current != null)
            {
                isMouseDown = UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame;
                isMouseHeld = UnityEngine.InputSystem.Mouse.current.leftButton.isPressed;
                isMouseUp = UnityEngine.InputSystem.Mouse.current.leftButton.wasReleasedThisFrame;
                mouseScreenPos = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            }
#else
            isMouseDown = Input.GetMouseButtonDown(0);
            isMouseHeld = Input.GetMouseButton(0);
            isMouseUp = Input.GetMouseButtonUp(0);
            mouseScreenPos = Input.mousePosition;
#endif

            if (isMouseDown)
            {
                Ray ray = _mainCamera.ScreenPointToRay(mouseScreenPos);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider.gameObject == this.gameObject)
                    {
                        OnPointerDown(null);
                    }
                }
                else
                {
                    Vector3 mousePos = _mainCamera.ScreenToWorldPoint(mouseScreenPos);
                    mousePos.z = transform.position.z;
                    if (Vector3.Distance(transform.position, mousePos) <= GetComponent<SphereCollider>().radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y))
                    {
                        OnPointerDown(null);
                    }
                }
            }
            else if (isMouseHeld)
            {
                if (_isDragging)
                {
                    OnDrag(null);
                }
            }
            else if (isMouseUp)
            {
                if (_isDragging)
                {
                    OnPointerUp(null);
                }
            }
        }
    }
}
