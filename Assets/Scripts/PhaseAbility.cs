
using System.Collections.Generic;
using UnityEngine;

public class PhaseAbility : MonoBehaviour
{
    [Header("페이즈 설정")]
    [SerializeField] private float phaseDuration = 3f;
    [SerializeField] private float phaseCooldown = 15f;

    [Header("충돌 무시 범위")]
    [SerializeField] private float detectionRange = 3f;

    private float elapsedTime;
    private float remainingTime;

    private bool isPhasing;

    private Collider[] playerColliders;

    private class CollisionPair
    {
        public Collider player;
        public Collider obstacle;
    }

    private List<CollisionPair> ignoredPairs =
        new List<CollisionPair>();

    public bool IsPhasing()
    {
        return isPhasing;
    }

    private void Awake()
    {
        playerColliders = GetComponentsInChildren<Collider>();
    }

    private void OnEnable()
    {
        elapsedTime = 0f;
        remainingTime = 0f;
        isPhasing = false;

        RestoreCollisions();

        Debug.Log("페이즈 코어 준비 완료!");
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        if (isPhasing)
        {
            remainingTime -= Time.deltaTime;

            if (remainingTime <= 0f)
            {
                isPhasing = false;
                RestoreCollisions();

                Debug.Log("페이즈 종료!");
            }

            return;
        }

        if (elapsedTime >= phaseCooldown)
        {
            ActivatePhase();
        }
    }

    // 페이즈 발동
    private void ActivatePhase()
    {
        isPhasing = true;

        remainingTime = phaseDuration;
        elapsedTime = 0f;

        Debug.Log("페이즈 발동! 장애물 통과 시작!");
    }

    // 물리 충돌 전에 주변 장애물 감지
    private void FixedUpdate()
    {
        if (!isPhasing)
            return;

        Collider[] obstacles = Physics.OverlapSphere(
            transform.position,
            detectionRange
        );

        foreach (Collider obstacle in obstacles)
        {
            if (obstacle == null || obstacle.isTrigger)
                continue;

            if (obstacle.transform.IsChildOf(transform))
                continue;

            if (!IsObstacle(obstacle))
                continue;

            foreach (Collider playerCollider in playerColliders)
            {
                if (playerCollider == null || !playerCollider.enabled)
                    continue;

                IgnoreCollisionPair(playerCollider, obstacle);
            }
        }
    }

    // 장애물인지 확인
    private bool IsObstacle(Collider col)
    {
        Transform current = col.transform;

        while (current != null)
        {
            if (current.CompareTag("Obstacle"))
                return true;

            current = current.parent;
        }

        return false;
    }

    // 충돌 무시 적용
    private void IgnoreCollisionPair(
        Collider player,
        Collider obstacle)
    {
        foreach (CollisionPair pair in ignoredPairs)
        {
            if (pair.player == player &&
                pair.obstacle == obstacle)
                return;
        }

        Physics.IgnoreCollision(player, obstacle, true);

        ignoredPairs.Add(new CollisionPair
        {
            player = player,
            obstacle = obstacle
        });
    }

    // 충돌 복구
    private void RestoreCollisions()
    {
        foreach (CollisionPair pair in ignoredPairs)
        {
            if (pair.player != null &&
                pair.obstacle != null)
            {
                Physics.IgnoreCollision(
                    pair.player,
                    pair.obstacle,
                    false
                );
            }
        }

        ignoredPairs.Clear();
    }

    private void OnDisable()
    {
        RestoreCollisions();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );
    }
}
