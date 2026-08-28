using UnityEngine;

[CreateAssetMenu(fileName = "New WarpData", menuName = "System/WarpData")]
public class WarpData : ScriptableObject
{
    [Tooltip("ชื่อของฉากที่จะทำการโหลด")]
    public string targetScene;
    
    [Tooltip("ไอดีของจุดเกิด (SpawnPoint) ในฉากปลายทาง")]
    public string spawnPointId;
}
