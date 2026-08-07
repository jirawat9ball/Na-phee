using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    public enum EnemyState { Idle, Chasing, ConfusedWait, ReturningToSpawn, Despawned }

    [Header("Target Settings")]
    public Transform targetPlayer;

    [Header("Movement Settings")]
    public float baseMoveSpeed = 4f;
    public float currentMoveSpeed = 4f;
    public float detectionRange = 0f;

    [Header("Confused & Return Settings")]
    public float confusedWaitDuration = 2.0f;
    public float noticeTurnDelay = 1.0f;
    public Vector3 spawnPosition;

    [Header("Attack Settings")]
    public float attackCooldown = 1.5f;

    [Header("Current State")]
    public EnemyState currentState = EnemyState.Chasing;

    [Header("Events")]
    public UnityEvent onReturnedToSpawn;

    private Rigidbody2D _rb2D;
    private SpriteRenderer _spriteRenderer;
    private float _lastAttackTime = -999f;
    private bool _isWaitingConfused = false;
    private bool _isNoticingAndTurning = false;
    private Coroutine _confusedWaitCoroutine;
    private Coroutine _noticeTurnCoroutine;

    private void Awake()
    {
        _rb2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _rb2D.freezeRotation = true;
    }

    private void Start()
    {
        currentMoveSpeed = baseMoveSpeed;
        if (spawnPosition == Vector3.zero)
        {
            spawnPosition = transform.position;
        }

        if (targetPlayer == null && PlayerController.Instance != null)
        {
            targetPlayer = PlayerController.Instance.transform;
        }
    }

    public void InitSpawn(Vector3 spawnPointPos, float speedMultiplier)
    {
        spawnPosition = spawnPointPos;
        transform.position = spawnPointPos;
        currentMoveSpeed = baseMoveSpeed * speedMultiplier;
        currentState = EnemyState.Chasing;
        _isWaitingConfused = false;
        _isNoticingAndTurning = false;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (targetPlayer == null && PlayerController.Instance != null)
        {
            targetPlayer = PlayerController.Instance.transform;
        }

        CheckPlayerStatus();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            _rb2D.linearVelocity = new Vector2(0, _rb2D.linearVelocity.y);
            return;
        }

        switch (currentState)
        {
            case EnemyState.Chasing:
                if (targetPlayer != null)
                {
                    MoveTowards(targetPlayer.position.x);
                }
                break;

            case EnemyState.ReturningToSpawn:
                MoveTowards(spawnPosition.x);
                if (Mathf.Abs(transform.position.x - spawnPosition.x) < 0.5f)
                {
                    DespawnAndReset();
                }
                break;

            case EnemyState.ConfusedWait:
            case EnemyState.Idle:
            case EnemyState.Despawned:
            default:
                _rb2D.linearVelocity = new Vector2(0, _rb2D.linearVelocity.y);
                break;
        }
    }

    private void CheckPlayerStatus()
    {
        if (currentState == EnemyState.Despawned) return;
        if (PlayerController.Instance == null) return;

        if (PlayerController.Instance.IsHiding)
        {
            if (_noticeTurnCoroutine != null)
            {
                StopCoroutine(_noticeTurnCoroutine);
                _noticeTurnCoroutine = null;
                _isNoticingAndTurning = false;
            }

            if (!_isWaitingConfused && currentState != EnemyState.ReturningToSpawn && currentState != EnemyState.ConfusedWait)
            {
                if (_confusedWaitCoroutine != null) StopCoroutine(_confusedWaitCoroutine);
                _confusedWaitCoroutine = StartCoroutine(ConfusedWaitRoutine());
            }
            return;
        }

        if (currentState == EnemyState.ConfusedWait || currentState == EnemyState.ReturningToSpawn)
        {
            if (_confusedWaitCoroutine != null)
            {
                StopCoroutine(_confusedWaitCoroutine);
                _confusedWaitCoroutine = null;
                _isWaitingConfused = false;
            }

            if (IsFacingPlayer())
            {
                currentState = EnemyState.Chasing;
            }
            else
            {
                if (!_isNoticingAndTurning)
                {
                    if (_noticeTurnCoroutine != null) StopCoroutine(_noticeTurnCoroutine);
                    _noticeTurnCoroutine = StartCoroutine(NoticePlayerAndTurnRoutine());
                }
            }
            return;
        }

        if (targetPlayer != null && detectionRange > 0f)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.position);
            if (distanceToPlayer > detectionRange)
            {
                currentState = EnemyState.Idle;
            }
            else
            {
                currentState = EnemyState.Chasing;
            }
        }
    }

    private bool IsFacingPlayer()
    {
        if (targetPlayer == null) return false;
        float dirXToPlayer = targetPlayer.position.x - transform.position.x;
        float facingX = transform.localScale.x > 0 ? 1f : -1f;
        return (dirXToPlayer * facingX) > 0f;
    }

    private IEnumerator ConfusedWaitRoutine()
    {
        _isWaitingConfused = true;
        currentState = EnemyState.ConfusedWait;

        _rb2D.linearVelocity = new Vector2(0, _rb2D.linearVelocity.y);
        yield return new WaitForSeconds(confusedWaitDuration);

        currentState = EnemyState.ReturningToSpawn;
        _isWaitingConfused = false;
    }

    private IEnumerator NoticePlayerAndTurnRoutine()
    {
        _isNoticingAndTurning = true;
        currentState = EnemyState.ConfusedWait;

        _rb2D.linearVelocity = new Vector2(0, _rb2D.linearVelocity.y);
        yield return new WaitForSeconds(noticeTurnDelay);

        if (targetPlayer != null)
        {
            float dirX = targetPlayer.position.x - transform.position.x;
            if (Mathf.Abs(dirX) > 0.05f)
            {
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x) * (dirX > 0 ? 1 : -1);
                transform.localScale = scale;
            }
        }

        currentState = EnemyState.Chasing;
        _isNoticingAndTurning = false;
    }

    private void MoveTowards(float targetX)
    {
        float dirX = targetX - transform.position.x;

        if (Mathf.Abs(dirX) > 0.05f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (dirX > 0 ? 1 : -1);
            transform.localScale = scale;

            float moveDir = dirX > 0 ? 1f : -1f;
            _rb2D.linearVelocity = new Vector2(moveDir * currentMoveSpeed, _rb2D.linearVelocity.y);
        }
        else
        {
            _rb2D.linearVelocity = new Vector2(0, _rb2D.linearVelocity.y);
        }
    }

    private void DespawnAndReset()
    {
        currentState = EnemyState.Despawned;
        _rb2D.linearVelocity = Vector2.zero;
        onReturnedToSpawn?.Invoke();
        gameObject.SetActive(false);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void TryDamagePlayer(GameObject targetObj)
    {
        if (currentState != EnemyState.Chasing) return;
        if (PlayerController.Instance == null || PlayerController.Instance.IsHiding) return;

        if (targetObj.CompareTag("Player") || targetObj.GetComponent<PlayerController>() != null)
        {
            if (Time.time >= _lastAttackTime + attackCooldown)
            {
                _lastAttackTime = Time.time;
                PlayerController.Instance.TakeDamage();

                CameraFollow2D cam = FindFirstObjectByType<CameraFollow2D>();
                if (cam != null)
                {
                    cam.TriggerShake(0.25f, 0.3f);
                }
            }
        }
    }
}
