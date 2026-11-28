
using System.Collections.Generic;
using UnityEngine;

public class PhaseAbility : MonoBehaviour
{
    [Header("페이즈 설정")]
    [SerializeField] private float phaseDuration = 3f;
    [SerializeField] private float phaseCooldown = 15f;

    private float elapsedTime;
    private float remainingTime;
    private bool isPhasing;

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

    private void OnEnable()
    {
        elapsedTime = 0f;
        remainingTime = 0f;
        isPhasing = false;
        RestoreCollisions();
    }

    private void OnDisable()
    {
        RestoreCollisions();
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

    private void ActivatePhase()
    {
        isPhasing = true;
        remainingTime = phaseDuration;
        elapsedTime = 0f;

        Debug.Log("페이즈 발동!");
    }

    // 페이즈 중 장애물 충돌 무시
    public void IgnoreCollision(
        Collider playerCollider,
        Collider obstacleCollider)
    {
        if (!isPhasing ||
            playerCollider == null ||
            obstacleCollider == null)
            return;

        foreach (CollisionPair pair in ignoredPairs)
        {
            if (pair.player == playerCollider &&
                pair.obstacle == obstacleCollider)
                return;
        }

        Physics.IgnoreCollision(
            playerCollider,
            obstacleCollider,
            true
        );

        ignoredPairs.Add(new CollisionPair
        {
            player = playerCollider,
            obstacle = obstacleCollider
        });
    }

    // 페이즈 종료 시 충돌 복구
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
}
