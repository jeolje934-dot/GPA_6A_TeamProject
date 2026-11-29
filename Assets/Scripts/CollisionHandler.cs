
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    private bool isDead = false;

    [Header("Game Over UI")]
    [SerializeField] private GameOverUI gameOverUI;

    [SerializeField] private BGMController bgmController;

    private void Start()
    {
        Time.timeScale = 1f;
    }

    // 장애물 충돌 처리

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;

        // 장애물 확인
        Transform hitObject = collision.collider.transform;

        bool isObstacle = false;

        while (hitObject != null)
        {
            if (hitObject.CompareTag("Obstacle"))
            {
                isObstacle = true;
                break;
            }

            hitObject = hitObject.parent;
        }

        if (!isObstacle)
            return;

        // 페이즈 코어 확인
        PhaseAbility phase = GetComponent<PhaseAbility>();

        if (phase != null &&
            phase.enabled &&
            phase.IsPhasing())
        {
            Debug.Log("페이즈 발동 중!");
            return;
        }

        // 에너지 실드 확인
        ShieldAbility shield = GetComponent<ShieldAbility>();

        if (shield != null && shield.enabled)
        {
            if (shield.TryAbsorbHit())
            {
                Debug.Log("실드로 충돌 방어 성공!");
                return;
            }
        }

        // 방어 실패 시 게임 오버
        Die();
    }


    // 코인 및 치장 아이템 획득
    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager를 찾을 수 없습니다.");
            return;
        }

        // 코인 획득
        Coin coin = other.GetComponentInParent<Coin>();

        if (coin != null)
        {
            int coinAmount = 1;

            // 럭키 코어 확인
            LuckyAbility lucky = GetComponent<LuckyAbility>();

            if (lucky != null && lucky.enabled)
            {
                coinAmount *= lucky.GetCoinMultiplier();
            }

            // 코인 지급
            GameManager.Instance.AddCoins(coinAmount);

            // 게임오버 화면에 획득량 전달
            if (gameOverUI != null)
            {
                gameOverUI.AddCoins(coinAmount);
            }

            // 코인 사운드 및 비활성화
            coin.Collect(gameObject);

            Debug.Log("코인 획득량: " + coinAmount);

            return;
        }

        // 치장 아이템 획득
        CosmeticPickup cosmetic =
            other.GetComponent<CosmeticPickup>();

        if (cosmetic != null)
        {
            cosmetic.Collect(GameManager.Instance);
        }
    }

    // 게임 오버
    public void Die()
    {
        if (isDead) return;

        isDead = true;

        Debug.Log("게임 오버!");

        if (bgmController != null)
        {
            bgmController.StopBGM();
        }

        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }

        Time.timeScale = 0f;
    }

    // 재시작
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
