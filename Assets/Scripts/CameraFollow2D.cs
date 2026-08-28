using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target to Follow")]
    public Transform target;
    
    [Header("Follow Settings")]
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(0, 0, -10f);

    [Header("Look Ahead Settings")]
    public bool enableLookAhead = true;
    public float lookAheadDistance = 2.0f;
    public float lookAheadSpeed = 3.0f;

    [Header("Camera Bounds Settings")]
    public bool useBounds = false;
    [Tooltip("ใส่ Collider2D ที่เป็นขอบเขตของฉาก (ถ้ามีจะคำนวณ min/max อัตโนมัติ)")]
    public Collider2D boundsCollider;
    public Vector2 minBounds;
    public Vector2 maxBounds;
    
    private Camera _cam;

    private float _currentLookAheadX;
    private float _targetLookAheadX;

    private float _shakeDuration = 0f;
    private float _shakeMagnitude = 0.1f;
    private Vector3 _shakeOffset = Vector3.zero;

    private void Start()
    {
        _cam = GetComponent<Camera>();
        
        if (target == null && PlayerController.Instance != null)
        {
            target = PlayerController.Instance.transform;
        }

        UpdateBounds();
    }

    public void UpdateBounds()
    {
        if (boundsCollider != null && _cam != null)
        {
            float cameraHeight = _cam.orthographicSize;
            float cameraWidth = cameraHeight * _cam.aspect;

            Bounds bounds = boundsCollider.bounds;
            
            minBounds = new Vector2(bounds.min.x + cameraWidth, bounds.min.y + cameraHeight);
            maxBounds = new Vector2(bounds.max.x - cameraWidth, bounds.max.y - cameraHeight);
            
            // กรณีที่ขนาดของฉากเล็กกว่าขนาดกล้อง ให้กล้องอยู่ตรงกลาง
            if (minBounds.x > maxBounds.x)
            {
                minBounds.x = bounds.center.x;
                maxBounds.x = bounds.center.x;
            }
            if (minBounds.y > maxBounds.y)
            {
                minBounds.y = bounds.center.y;
                maxBounds.y = bounds.center.y;
            }
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            if (PlayerController.Instance != null)
            {
                target = PlayerController.Instance.transform;
            }
            else
            {
                return;
            }
        }

        if (enableLookAhead)
        {
            float targetDirection = target.localScale.x > 0 ? 1f : -1f;
            _targetLookAheadX = targetDirection * lookAheadDistance;
            _currentLookAheadX = Mathf.Lerp(_currentLookAheadX, _targetLookAheadX, Time.deltaTime * lookAheadSpeed);
        }
        else
        {
            _currentLookAheadX = 0f;
        }

        Vector3 targetPos = target.position + offset;
        targetPos.x += _currentLookAheadX;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPos, smoothSpeed);

        if (useBounds)
        {
            smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, minBounds.x, maxBounds.x);
            smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, minBounds.y, maxBounds.y);
        }

        if (_shakeDuration > 0)
        {
            _shakeOffset = Random.insideUnitSphere * _shakeMagnitude;
            _shakeOffset.z = 0;
            _shakeDuration -= Time.deltaTime;
        }
        else
        {
            _shakeOffset = Vector3.zero;
        }

        transform.position = smoothedPosition + _shakeOffset;
    }

    public void TriggerShake(float duration = 0.2f, float magnitude = 0.2f)
    {
        _shakeDuration = duration;
        _shakeMagnitude = magnitude;
    }
}
