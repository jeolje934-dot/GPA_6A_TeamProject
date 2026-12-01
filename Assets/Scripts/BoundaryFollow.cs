
using UnityEngine;

public class BoundaryFollow : MonoBehaviour
{
    [Header("플레이어")]
    [SerializeField] private Transform player;

    [Header("벽 설정")]
    [SerializeField] private float followOffset = 40f;
    [SerializeField] private float wallLength = 100f;

    private void Start()
    {
        // 벽의 길이 설정
        Vector3 scale = transform.localScale;
        scale.z = wallLength;
        transform.localScale = scale;
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        // 플레이어의 진행 방향(Z축)만 따라가기
        Vector3 position = transform.position;
        position.z = player.position.z + followOffset;

        transform.position = position;
    }
}
