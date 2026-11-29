
using UnityEngine;

public class ShieldAbility : MonoBehaviour
{
    [Header("실드 설정")]
    [SerializeField] private int shieldCount = 1;

    private int remainingShields;

    private void OnEnable()
    {
        remainingShields = shieldCount;

        Debug.Log("에너지 실드 준비 완료! 남은 실드: " + remainingShields);
    }

    // 실드 사용
    public bool TryAbsorbHit()
    {
        if (remainingShields <= 0)
        {
            Debug.Log("실드가 모두 소모되었습니다.");
            return false;
        }

        remainingShields--;

        Debug.Log("에너지 실드 발동! 남은 실드: " + remainingShields);

        return true;
    }
}
