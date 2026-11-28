
using UnityEngine;

public class ShieldAbility : MonoBehaviour
{
    [Header("실드 설정")]
    [SerializeField] private int shieldCount = 1;

    private int remainingShields;

    private void OnEnable()
    {
        // 게임 시작 시 실드 충전
        remainingShields = shieldCount;

        Debug.Log("에너지 실드 준비 완료!");
    }

    // 장애물 충돌 시 실드 사용
    public bool TryAbsorbHit()
    {
        if (remainingShields <= 0)
            return false;

        remainingShields--;

        Debug.Log("에너지 실드 발동! 남은 실드: " + remainingShields);

        return true;
    }
}
