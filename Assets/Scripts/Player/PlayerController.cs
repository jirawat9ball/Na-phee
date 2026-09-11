using UnityEngine;
using UnityEngine.InputSystem;
using System;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    public enum HPState { Normal, LimbLoss, Skull }
    
    [Header("Health Settings")]
    public HPState CurrentState = HPState.Normal;
    public event Action<HPState> OnStateChanged;

    [Header("Movement Settings")]
    public float baseWalkSpeed = 3f;
    public float baseRunSpeed = 6f;

    [Header("Interaction Settings")]
    public float interactionRange = 1.5f;
    [Tooltip("จุดศูนย์กลางของการหาของที่ Interact ได้ (ถ้าไม่ใส่จะใช้ตำแหน่งของ Player)")]
    public Transform interactionPoint;
    [Tooltip("Layer ของวัตถุที่สามารถ Interact ได้")]
    public LayerMask interactableLayer;

    [Header("Visual Settings")]
    [Tooltip("ใช้ Animator แทนการเปลี่ยนภาพ Sprite แบบเดิม")]
    // (ตอนนี้ไม่จำเป็นต้องใช้ Sprite แล้วเพราะ Animator จะจัดการให้)
    // แต่เก็บไว้เป็น Comment หรือลบทิ้งได้เลย
    // public Sprite normalSprite; ...

    public bool IsHiding { get; private set; }

    private Rigidbody2D _rb2D;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Collider2D _collider;
    
    private IInventorySystem _inventory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _rb2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponent<Collider2D>();
        _inventory = GetComponent<IInventorySystem>();
        
        // ล็อคการหมุนของตัวละครไม่ให้ล้ม
        _rb2D.freezeRotation = true;
    }

    private void Start()
    {
        // อัปเดตอนิเมชั่นครั้งแรกตอนเริ่มเกม
        UpdateAnimationState();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing) 
            return;

        // เช็คว่ามีของที่ Interact ได้อยู่ใกล้ๆ ไหม เพื่อแสดง UI
        CheckInteractableInRange();

        // กด E เพื่อ Interact หรือ ใช้ไอเทม
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            // ถ้า TryInteract() คืนค่า false (แปลว่าไม่ได้เก็บของหรือคุยกับใคร) ให้ถือว่าเป็นการกด "ใช้ไอเทม"
            if (!TryInteract())
            {
                if (_inventory != null) _inventory.UseItem(_selectedSlotIndex);
            }
        }

        HandleInventoryInput();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing) 
        {
            _rb2D.linearVelocity = Vector2.zero;
            return;
        }

        if (IsHiding)
        {
            _rb2D.linearVelocity = Vector2.zero;
            return;
        }

        HandleMovement();
    }

    [Header("Inventory Status")]
    [SerializeField]
    [Tooltip("ช่องเก็บของที่เลือกอยู่ (0 = ช่องแรก, 1 = ช่องสอง, 2 = ช่องสาม)")]
    private int _selectedSlotIndex = 0;

    private void HandleInventoryInput()
    {
        if (_inventory == null || Keyboard.current == null) return;

        // เลือกสล็อต (กด 1, 2, 3)
        if (Keyboard.current.digit1Key.wasPressedThisFrame) _selectedSlotIndex = 0;
        if (Keyboard.current.digit2Key.wasPressedThisFrame) _selectedSlotIndex = 1;
        if (Keyboard.current.digit3Key.wasPressedThisFrame) _selectedSlotIndex = 2;
        
        // ทิ้งไอเทมในสล็อตที่เลือก (กด Q)
        if (Keyboard.current.qKey.wasPressedThisFrame) _inventory.DropItem(_selectedSlotIndex);
    }

    private void HandleMovement()
    {
        // รับค่าจาก W, A, S, D หรือ ลูกศร สำหรับการเดินแบบ 8 ทิศทาง (ใช้ New Input System)
        float moveX = 0f;
        float moveY = 0f;
        bool isRunning = false;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveY += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveY -= 1f;
            
            isRunning = Keyboard.current.leftShiftKey.isPressed;
        }
        
        // หันหน้าตัวละครตามทิศทางที่เดิน (เฉพาะแกน X)
        if (moveX != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (moveX > 0 ? 1 : -1);
            transform.localScale = scale;
        }

        float speedMultiplier = 1f;
        switch (CurrentState)
        {
            case HPState.Normal:
                speedMultiplier = 1.0f;
                break;
            case HPState.LimbLoss:
                speedMultiplier = 1.2f;
                break;
            case HPState.Skull:
                speedMultiplier = 1.5f;
                break;
        }

        float currentSpeed = (isRunning ? baseRunSpeed : baseWalkSpeed) * speedMultiplier;
        
        // Normalize เพื่อไม่ให้การเดินทแยงมุมเร็วเกินไป
        Vector2 moveDir = new Vector2(moveX, moveY).normalized;
        _rb2D.linearVelocity = moveDir * currentSpeed;

        // อัปเดตอนิเมชั่นการเดิน
        if (_animator != null)
        {
            bool isMoving = moveDir.sqrMagnitude > 0;
            _animator.SetBool("IsMoving", isMoving);
        }
    }

    // --- Health Methods ---
    public void SetFacingDirection(bool faceRight)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (faceRight ? 1 : -1);
        transform.localScale = scale;
    }

    public void TakeDamage()
    {
        if (CurrentState == HPState.Normal)
        {
            ChangeState(HPState.LimbLoss);
            DropBodyPart();
        }
        else if (CurrentState == HPState.LimbLoss)
        {
            ChangeState(HPState.Skull);
            DropBodyPart();
        }
        else if (CurrentState == HPState.Skull)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeState(GameManager.GameState.GameOver);
            }
        }
    }

    public void RestoreState(HPState newState)
    {
        if (newState < CurrentState)
        {
            ChangeState(newState);
        }
    }

    public void ForceSetState(HPState newState)
    {
        ChangeState(newState);
    }

    private void ChangeState(HPState newState)
    {
        CurrentState = newState;
        UpdateAnimationState(); // อัปเดตอนิเมชั่นทันทีที่สถานะเปลี่ยน
        OnStateChanged?.Invoke(CurrentState);
        Debug.Log($"[PlayerController] State changed to: {CurrentState}");
    }

    private void UpdateAnimationState()
    {
        if (_animator != null)
        {
            // ส่งค่า Enum เข้า Animator (0 = Normal, 1 = LimbLoss, 2 = Skull)
            _animator.SetInteger("FormState", (int)CurrentState);
        }
    }

    private void DropBodyPart()
    {
        Debug.Log("[PlayerController] Dropped a body part at current location.");
    }

    // --- Restoration Methods ---
    public void PickUpBodyPart()
    {
        if (CurrentState == HPState.Skull)
        {
            RestoreState(HPState.LimbLoss);
        }
        else if (CurrentState == HPState.LimbLoss)
        {
            RestoreState(HPState.Normal);
        }
        Debug.Log("[PlayerController] Picked up body part.");
    }

    public void UseHealingItem()
    {
        PickUpBodyPart(); // Restores one state up
        Debug.Log("[PlayerController] Used a healing item.");
    }

    public void HealFully()
    {
        RestoreState(HPState.Normal);
        Debug.Log("[PlayerController] Fully healed at save point.");
    }

    // --- Interaction Methods ---
    private IInteractable _currentInteractable;

    private void CheckInteractableInRange()
    {
        if (IsHiding)
        {
            if (_currentInteractable != null)
            {
                _currentInteractable.ShowIndicator(false);
                _currentInteractable = null;
            }
            return;
        }

        Vector2 checkPosition = interactionPoint != null ? interactionPoint.position : transform.position;
        Collider2D hit = Physics2D.OverlapCircle(checkPosition, interactionRange, interactableLayer);
        
        if (hit != null)
        {
            IInteractable interactable = hit.GetComponent<IInteractable>();
            
            // ปิด Indicator ของอันเก่าถ้าเป้าหมายเปลี่ยน
            if (_currentInteractable != null && _currentInteractable != interactable)
            {
                _currentInteractable.ShowIndicator(false);
            }
            _currentInteractable = interactable;

            if (interactable != null)
            {
                // สั่งให้โชว์ไอคอนที่ตัว Object นอกเหนือจาก UI
                interactable.ShowIndicator(true);
            }
        }
        else
        {
            if (_currentInteractable != null)
            {
                _currentInteractable.ShowIndicator(false);
                _currentInteractable = null;
            }
        }
    }

    // --- Interaction Methods ---
    private bool TryInteract()
    {
        Vector2 checkPosition = interactionPoint != null ? interactionPoint.position : transform.position;
        
        // ใช้ Physics2D สร้างวงกลมเพื่อตรวจจับวัตถุ 2D ในระยะ
        Collider2D hit = Physics2D.OverlapCircle(checkPosition, interactionRange, interactableLayer);
        
        if (hit != null)
        {
            // เช็กว่าเป็นของที่ Interact ได้ (เช่น เก็บไอเทม, พูดคุย, ซ่อนตัว) หรือไม่
            IInteractable interactable = hit.GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact(this.gameObject);
                return true; // ทำงานสำเร็จ
            }
        }
        
        return false; // ไม่เจอวัตถุอะไรเลย
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 checkPosition = interactionPoint != null ? interactionPoint.position : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkPosition, interactionRange);
    }

    // --- Stealth Methods ---
    public void SetHidingState(bool hiding, HideableObject.HideType type)
    {
        IsHiding = hiding;
        if (hiding)
        {
            Debug.Log($"[PlayerController] Player is now hiding. Type: {type}");
            // ปิดการแสดงผล
            if (_spriteRenderer != null) _spriteRenderer.enabled = false;
            // ปิดการชน
            if (_collider != null) _collider.enabled = false;
        }
        else
        {
            Debug.Log("[PlayerController] Player stopped hiding.");
            // เปิดการแสดงผลกลับมา
            if (_spriteRenderer != null) _spriteRenderer.enabled = true;
            // เปิดการชนกลับมา
            if (_collider != null) _collider.enabled = true;
        }
    }
}
