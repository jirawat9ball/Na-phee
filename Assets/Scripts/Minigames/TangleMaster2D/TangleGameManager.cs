using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TangleMaster2D
{
    public class TangleGameManager : MonoBehaviour
    {
        public static TangleGameManager Instance { get; private set; }

        [Header("Game Elements")]
        [Tooltip("เชือกทั้งหมดในด่าน")]
        public List<RopeController> allRopes = new List<RopeController>();

        [Header("Events")]
        public UnityEvent OnGameWon;

        private bool _isGameWon = false;
        public bool IsGameWon => _isGameWon;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            if (allRopes.Count == 0)
                allRopes = new List<RopeController>(FindObjectsByType<RopeController>(FindObjectsSortMode.None));

            Invoke(nameof(CheckWinCondition), 2f);
        }

        public bool IsTouching(RopeController r1, RopeController r2)
        {
            // ตรวจสอบว่าเชือกสองเส้นตัดกันในมุมมอง XY หรือไม่ (ละเว้นแกน Z)
            foreach (var col1 in r1.segmentColliders)
            {
                if (col1 == null) continue;
                Vector2 pos1 = new Vector2(col1.transform.position.x, col1.transform.position.y);
                float r1Radius = col1.radius;

                foreach (var col2 in r2.segmentColliders)
                {
                    if (col2 == null) continue;
                    Vector2 pos2 = new Vector2(col2.transform.position.x, col2.transform.position.y);
                    float r2Radius = col2.radius;

                    if (Vector2.Distance(pos1, pos2) < (r1Radius + r2Radius) * 0.8f) 
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public void CheckWinCondition()
        {
            if (_isGameWon) return;
            bool isTangled = false;

            for (int i = 0; i < allRopes.Count; i++)
            {
                for (int j = i + 1; j < allRopes.Count; j++)
                {
                    if (IsTouching(allRopes[i], allRopes[j]))
                    {
                        isTangled = true;
                        break;
                    }
                }
                if (isTangled) break;
            }

            if (!isTangled && allRopes.Count > 0)
            {
                _isGameWon = true;
                Debug.Log("🎉 Level Solved! All ropes are untangled.");
                OnGameWon?.Invoke();
            }
        }
    }
}
