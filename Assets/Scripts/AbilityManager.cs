
using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    [Header("능력 스크립트")]
    [SerializeField] private MagnetAbility magnetAbility;
    [SerializeField] private LuckyAbility luckyAbility;
    [SerializeField] private ShieldAbility shieldAbility;
    [SerializeField] private PhaseAbility phaseAbility;

    private void Start()
    {
        ApplyAbilities();
    }

    // 장착된 능력 적용
    public void ApplyAbilities()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager를 찾을 수 없습니다.");
            return;
        }

        // ID 1 : 코인 자석
        bool magnetEquipped =
            GameManager.Instance.HasEquippedAbility(1);

        // ID 2 : 럭키 코어
        bool luckyEquipped =
            GameManager.Instance.HasEquippedAbility(2);

        // ID 3 : 에너지 실드
        bool shieldEquipped =
            GameManager.Instance.HasEquippedAbility(3);

        // ID 4 : 페이즈 코어
        bool phaseEquipped =
            GameManager.Instance.HasEquippedAbility(4);

        if (magnetAbility != null)
            magnetAbility.enabled = magnetEquipped;

        if (luckyAbility != null)
            luckyAbility.enabled = luckyEquipped;

        if (shieldAbility != null)
            shieldAbility.enabled = shieldEquipped;

        if (phaseAbility != null)
            phaseAbility.enabled = phaseEquipped;

        Debug.Log("장착 능력 적용 완료!");
    }
}
