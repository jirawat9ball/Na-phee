using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target to Follow")]
    public Transform target;
    
    [Header("Follow Settings")]
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(0, 0, -10f); // à¸£à¸°à¸¢à¸°à¸«à¹ˆà¸²à¸‡à¹à¸à¸™ Z à¸žà¸·à¹‰à¸™à¸à¸²à¸™à¸‚à¸­à¸‡à¸à¸¥à¹‰à¸­à¸‡ 2D

    private void LateUpdate()
    {
        if (target == null) return;

        // à¸„à¸³à¸™à¸§à¸“à¸•à¸³à¹à¸«à¸™à¹ˆà¸‡à¸—à¸µà¹ˆà¸à¸¥à¹‰à¸­à¸‡à¸„à¸§à¸£à¸ˆà¸°à¹„à¸›à¸­à¸¢à¸¹à¹ˆ
        Vector3 desiredPosition = target.position + offset;
        
        // à¸—à¸³à¹ƒà¸«à¹‰à¸à¸²à¸£à¹€à¸¥à¸·à¹ˆà¸­à¸™à¸à¸¥à¹‰à¸­à¸‡à¸¡à¸µà¸„à¸§à¸²à¸¡à¸ªà¸¡à¸¹à¸—à¸™à¸¸à¹ˆà¸¡à¸™à¸§à¸¥ (Lerp)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        
        transform.position = smoothedPosition;
    }
}

