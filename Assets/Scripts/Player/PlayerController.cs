using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEngine.Serialization;

// คลาสสำหรับเก็บข้อมูลอนิเมชั่นของแต่ละร่าง
[System.Serializable]
public class FormSprites
{
    [Header("Idle (ยืนนิ่ง - ใช้ร่วมกันทุกทิศทาง)")]
    [FormerlySerializedAs("idleSideFrames")]
    [Tooltip("ภาพเฟรมลำตัวตอนยืนนิ่ง")]
    public Sprite[] idleFrames;
    [FormerlySerializedAs("idleSideEyeFrames")]
    [Tooltip("ภาพเฟรมตาตอนยืนนิ่ง (ควรมีจำนวนเท่ากับเฟรมลำตัว)")]
    public Sprite[] idleEyeFrames;

    [Header("Walk Side (เดินซ้าย/ขวา)")]
    [FormerlySerializedAs("walkFrames")]
    [Tooltip("ภาพเฟรมลำตัวตอนเดิน")]
    public Sprite[] walkSideFrames;
    [FormerlySerializedAs("walkEyeFrames")]
    [Tooltip("ภาพเฟรมตาตอนเดิน (ควรมีจำนวนเท่ากับเฟรมลำตัว)")]
    public Sprite[] walkSideEyeFrames;

    [Header("Run Side (วิ่งซ้าย/ขวา)")]
    public Sprite[] runSideFrames;
    public Sprite[] runSideEyeFrames;

    [Header("Down (เดินลง/หน้าตรง)")]
    public Sprite[] walkDownFrames;
    public Sprite[] walkDownEyeFrames;

    [Header("Up (เดินขึ้น/หันหลัง)")]
    public Sprite[] walkUpFrames;
    public Sprite[] walkUpEyeFrames;

    [Header("Settings")]
    [Tooltip("ระยะเวลาต่อ 1 เฟรมสำหรับเดิน (วินาที)")]
    public float frameRate = 0.1f;
    [Tooltip("ระยะเวลาต่อ 1 เฟรมสำหรับวิ่ง (วินาที)")]
    public float runFrameRate = 0.07f;
}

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
    [Tooltip("ขนาดพื้นที่ (กว้าง, สูง) สำหรับหาของที่ Interact ได้")]
    public Vector2 interactionSize = new Vector2(2f, 2f);
    [Tooltip("ระยะเยื้อง (Offset) ของพื้นที่ Interact (แกน X จะสลับซ้ายขวาตามการหันหน้าให้อัตโนมัติ)")]
    public Vector2 interactionOffset = Vector2.zero;
    [Tooltip("จุดศูนย์กลาง (Transform) ของการหาของที่ Interact ได้ (ถ้าใส่ จะใช้อันนี้เป็นจุดตั้งต้นแทนตำแหน่ง Player)")]
    public Transform interactionPoint;
    [Tooltip("Layer ของวัตถุที่สามารถ Interact ได้")]
    public LayerMask interactableLayer;

    [Header("Visual Settings")]
    [Tooltip("SpriteRenderer หลักของตัวละคร (ถ้าไม่ใส่จะค้นหาอัตโนมัติจาก Object ลูก)")]
    public SpriteRenderer bodySpriteRenderer;
    [Tooltip("SpriteRenderer สำหรับตาของตัวละคร (ต้องลากมาใส่เอง)")]
    public SpriteRenderer eyeSpriteRenderer;

    [Header("Animation Settings")]
    [Tooltip("ตั้งค่าภาพและอนิเมชั่นของร่างปกติ")]
    public FormSprites normalForm;
    [Tooltip("ตั้งค่าภาพและอนิเมชั่นของร่างเสียแขนขา")]
    public FormSprites limbLossForm;
    [Tooltip("ตั้งค่าภาพและอนิเมชั่นของร่างหัวกะโหลก")]
    public FormSprites skullForm;

    public bool IsHiding { get; private set; }

    public enum FacingDirection { Side, Up, Down }
    public FacingDirection CurrentFacing { get; private set; } = FacingDirection.Side;

    private Rigidbody2D _rb2D;
    private Collider2D _collider;
    private IInventorySystem _inventory;

    // ตัวแปรสำหรับคุมอนิเมชั่นด้วยสคริปต์
    private float _animationTimer = 0f;
    private int _currentFrameIndex = 0;
    private bool _isMoving = false;
    private bool _isRunning = false;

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
        
        if (bodySpriteRenderer == null)
        {
            bodySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        
        _collider = GetComponent<Collider2D>();
        _inventory = GetComponent<IInventorySystem>();
        
        // ล็อคการหมุนของตัวละครไม่ให้ล้ม
        _rb2D.freezeRotation = true;
    }

    private void Start()
    {
        // บังคับอัปเดตภาพครั้งแรก
        UpdateSpriteAnimation(true);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing) 
            return;

        // อัปเดตการเล่นอนิเมชั่นสลับภาพ (ทำงานทุกเฟรม)
        if (!IsHiding)
        {
            UpdateSpriteAnimation();
        }

        CheckInteractableInRange();

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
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
            _isMoving = false;
            return;
        }

        if (IsHiding)
        {
            _rb2D.linearVelocity = Vector2.zero;
            _isMoving = false;
            return;
        }

        HandleMovement();
    }

    // --- ส่วนที่จัดการอนิเมชั่นเปลี่ยนภาพด้วยสคริปต์ ---
    private void UpdateSpriteAnimation(bool forceReset = false)
    {
        // ดึงข้อมูล Form (ร่าง) ปัจจุบันออกมา
        FormSprites currentFormSprites = GetCurrentFormSprites();
        if (currentFormSprites == null) return;

        // เลือก Array ว่าจะใช้ภาพเดิน หรือ ภาพยืนนิ่ง และอิงตามทิศทางที่หันหน้า
        Sprite[] activeFrames = null;
        Sprite[] activeEyeFrames = null;

        if (_isMoving)
        {
            if (_isRunning)
            {
                // เฉพาะตอนหันข้างเท่านั้นที่จะดึงรูปวิ่งมาใช้ ถ้าหันขึ้น/ลงจะข้ามไปใช้รูปเดินแทน
                if (CurrentFacing == FacingDirection.Side && currentFormSprites.runSideFrames != null && currentFormSprites.runSideFrames.Length > 0)
                {
                    activeFrames = currentFormSprites.runSideFrames;
                    activeEyeFrames = currentFormSprites.runSideEyeFrames;
                }
            }

            // ถ้าไม่ได้วิ่ง หรือไม่มีรูปวิ่ง ให้ใช้รูปเดินแทน (Fallback)
            if (activeFrames == null)
            {
                if (CurrentFacing == FacingDirection.Up && currentFormSprites.walkUpFrames != null && currentFormSprites.walkUpFrames.Length > 0)
                {
                    activeFrames = currentFormSprites.walkUpFrames;
                    activeEyeFrames = currentFormSprites.walkUpEyeFrames;
                }
                else if (CurrentFacing == FacingDirection.Down && currentFormSprites.walkDownFrames != null && currentFormSprites.walkDownFrames.Length > 0)
                {
                    activeFrames = currentFormSprites.walkDownFrames;
                    activeEyeFrames = currentFormSprites.walkDownEyeFrames;
                }
                else // Default to Side
                {
                    activeFrames = currentFormSprites.walkSideFrames;
                    activeEyeFrames = currentFormSprites.walkSideEyeFrames;
                }
            }
        }
        else
        {
            // ใช้ Idle หลักอันเดียวสำหรับทุกทิศทาง
            activeFrames = currentFormSprites.idleFrames;
            activeEyeFrames = currentFormSprites.idleEyeFrames;
        }
        
        // ถ้าไม่มีภาพลำตัวใส่ไว้เลยก็ข้ามไป
        if (activeFrames == null || activeFrames.Length == 0) return;

        // จับเวลาเพื่อเปลี่ยนเฟรม
        _animationTimer += Time.deltaTime;

        // ถ้านับเวลาครบกำหนด (หรือสั่งบังคับรีเซ็ต เช่น เปลี่ยนร่าง หรือ สลับจากเดินเป็นหยุด)
        float currentFrameRate = (_isMoving && _isRunning) ? currentFormSprites.runFrameRate : currentFormSprites.frameRate;
        if (_animationTimer >= currentFrameRate || forceReset)
        {
            _animationTimer = 0f;
            
            if (!forceReset)
            {
                // เลื่อนไปภาพต่อไป ถ้าถึงภาพสุดท้ายให้กลับไปภาพแรก (Loop)
                _currentFrameIndex = (_currentFrameIndex + 1) % activeFrames.Length;
            }
            else
            {
                // บังคับเริ่มที่ภาพแรกสุด
                _currentFrameIndex = 0;
            }

            // 1. สั่งเปลี่ยนภาพลำตัว
            if (bodySpriteRenderer != null)
            {
                bodySpriteRenderer.sprite = activeFrames[_currentFrameIndex];
            }

            // 2. สั่งเปลี่ยนภาพตา (ถ้าตั้งค่าเอาไว้)
            if (eyeSpriteRenderer != null)
            {
                if (activeEyeFrames != null && activeEyeFrames.Length > 0)
                {
                    // เผื่อในกรณีที่เผลอใส่จำนวนรูปตาไม่เท่ากับรูปลำตัว จะได้ดึงภาพตามาวน Loop ได้แบบไม่ Error
                    int eyeIndex = _currentFrameIndex % activeEyeFrames.Length;
                    eyeSpriteRenderer.sprite = activeEyeFrames[eyeIndex];
                }
                else
                {
                    // ถ้าช่องนี้ไม่มีภาพตา ก็ให้ลบรูปตาทิ้งชั่วคราว
                    eyeSpriteRenderer.sprite = null;
                }
            }
        }
    }

    private FormSprites GetCurrentFormSprites()
    {
        switch (CurrentState)
        {
            case HPState.Normal: return normalForm;
            case HPState.LimbLoss: return limbLossForm;
            case HPState.Skull: return skullForm;
            default: return normalForm;
        }
    }

    [Header("Inventory Status")]
    [SerializeField]
    [Tooltip("ช่องเก็บของที่เลือกอยู่ (0 = ช่องแรก, 1 = ช่องสอง, 2 = ช่องสาม)")]
    private int _selectedSlotIndex = 0;

    private void HandleInventoryInput()
    {
        if (_inventory == null || Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) _selectedSlotIndex = 0;
        if (Keyboard.current.digit2Key.wasPressedThisFrame) _selectedSlotIndex = 1;
        if (Keyboard.current.digit3Key.wasPressedThisFrame) _selectedSlotIndex = 2;
        
        if (Keyboard.current.qKey.wasPressedThisFrame) _inventory.DropItem(_selectedSlotIndex);
    }

    private void HandleMovement()
    {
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
        
        FacingDirection newFacing = CurrentFacing;

        if (moveX != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (moveX > 0 ? 1 : -1);
            transform.localScale = scale;
            newFacing = FacingDirection.Side;
        }
        else if (moveY > 0)
        {
            newFacing = FacingDirection.Up;
        }
        else if (moveY < 0)
        {
            newFacing = FacingDirection.Down;
        }

        float speedMultiplier = 1f;
        switch (CurrentState)
        {
            case HPState.Normal: speedMultiplier = 1.0f; break;
            case HPState.LimbLoss: speedMultiplier = 1.2f; break;
            case HPState.Skull: speedMultiplier = 1.5f; break;
        }

        float currentSpeed = (isRunning ? baseRunSpeed : baseWalkSpeed) * speedMultiplier;
        
        Vector2 moveDir = new Vector2(moveX, moveY).normalized;
        _rb2D.linearVelocity = moveDir * currentSpeed;

        // อัปเดตสถานะการเดิน เพื่อให้ UpdateSpriteAnimation() รู้ว่าต้องใช้ชุดภาพไหน
        bool wasMoving = _isMoving;
        _isMoving = moveDir.sqrMagnitude > 0;
        bool wasRunning = _isRunning;
        _isRunning = _isMoving && isRunning; // จะเป็นวิ่งได้ ต้องมีการขยับตัวด้วย

        // ถ้าเพิ่งเริ่มเดิน หรือเพิ่งหยุดเดิน เปลี่ยนทิศทาง หรือสลับวิ่ง/เดิน ให้บังคับรีเซ็ตอนิเมชั่นทันที จะได้ไม่หน่วงรอ
        if (wasMoving != _isMoving || wasRunning != _isRunning || newFacing != CurrentFacing)
        {
            CurrentFacing = newFacing;
            UpdateSpriteAnimation(true);
        }
    }

    // --- Health Methods ---
    public void SetFacingDirection(bool faceRight)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (faceRight ? 1 : -1);
        transform.localScale = scale;
        
        CurrentFacing = FacingDirection.Side;
        UpdateSpriteAnimation(true);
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
        
        // บังคับเปลี่ยนภาพทันทีที่สลับร่าง
        UpdateSpriteAnimation(true);
        
        OnStateChanged?.Invoke(CurrentState);
        Debug.Log($"[PlayerController] State changed to: {CurrentState}");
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

    private Vector2 GetInteractionCenter()
    {
        Vector2 center = transform.position;
        if (interactionPoint != null)
        {
            center = interactionPoint.position;
        }
        
        // ถ้าตัวละครหันซ้าย (localScale.x ติดลบ) ให้กลับด้าน Offset X ด้วย
        float facingMultiplier = transform.localScale.x > 0 ? 1f : -1f;
        center += new Vector2(interactionOffset.x * facingMultiplier, interactionOffset.y);
        
        return center;
    }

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

        Vector2 checkPosition = GetInteractionCenter();
        Collider2D hit = Physics2D.OverlapBox(checkPosition, interactionSize, 0f, interactableLayer);
        
        if (hit != null)
        {
            IInteractable interactable = hit.GetComponent<IInteractable>();
            
            if (_currentInteractable != null && _currentInteractable != interactable)
            {
                _currentInteractable.ShowIndicator(false);
            }
            _currentInteractable = interactable;

            if (interactable != null)
            {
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

    private bool TryInteract()
    {
        Vector2 checkPosition = GetInteractionCenter();
        
        Collider2D hit = Physics2D.OverlapBox(checkPosition, interactionSize, 0f, interactableLayer);
        
        if (hit != null)
        {
            IInteractable interactable = hit.GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact(this.gameObject);
                return true; 
            }
        }
        
        return false; 
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 center = transform.position;
        if (interactionPoint != null)
        {
            center = interactionPoint.position;
        }
        float facingMultiplier = transform.localScale.x > 0 ? 1f : -1f;
        center += new Vector2(interactionOffset.x * facingMultiplier, interactionOffset.y);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(center, interactionSize);
    }

    // --- Stealth Methods ---
    public void SetHidingState(bool hiding, HideableObject.HideType type)
    {
        IsHiding = hiding;
        if (hiding)
        {
            Debug.Log($"[PlayerController] Player is now hiding. Type: {type}");
            if (bodySpriteRenderer != null) bodySpriteRenderer.enabled = false;
            if (eyeSpriteRenderer != null) eyeSpriteRenderer.enabled = false;
            if (_collider != null) _collider.enabled = false;
        }
        else
        {
            Debug.Log("[PlayerController] Player stopped hiding.");
            if (bodySpriteRenderer != null) bodySpriteRenderer.enabled = true;
            if (eyeSpriteRenderer != null) eyeSpriteRenderer.enabled = true;
            if (_collider != null) _collider.enabled = true;
        }
    }
}
