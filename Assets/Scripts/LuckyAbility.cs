
using UnityEngine;

public class LuckyAbility : MonoBehaviour
{
    [Header("럭키 코어 설정")]
    [SerializeField] private int coinMultiplier = 2;

    public int GetCoinMultiplier()
    {
        return Mathf.Max(1, coinMultiplier);
    }
}
