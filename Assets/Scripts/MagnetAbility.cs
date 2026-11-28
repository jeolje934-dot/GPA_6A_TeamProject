
using UnityEngine;

public class MagnetAbility : MonoBehaviour
{
    [Header("자석 설정")]
    [SerializeField] private float magnetRange = 5f;

    [SerializeField] private float magnetSpeed = 8f;

    [Header("감지 설정")]
    [SerializeField] private LayerMask coinLayer = ~0;

    private void Update()
    {
        FindCoins();
    }

    // 주변 코인 찾기
    private void FindCoins()
    {
        Collider[] coins = Physics.OverlapSphere(
            transform.position,
            magnetRange,
            coinLayer
        );

        foreach (Collider col in coins)
        {
            Coin coin = col.GetComponentInParent<Coin>();

            if (coin == null)
                continue;

            // 비활성화된 코인은 무시
            if (!coin.gameObject.activeInHierarchy)
                continue;

            // 플레이어 방향으로 코인 이동
            coin.transform.position = Vector3.MoveTowards(
                coin.transform.position,
                transform.position,
                magnetSpeed * Time.deltaTime
            );
        }
    }

    // 자석 범위 표시 (Scene 창에서 확인)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            magnetRange
        );
    }
}
