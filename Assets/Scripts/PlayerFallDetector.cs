
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerFallDetector : MonoBehaviour
{
    [Header("낙하 설정")]
    [SerializeField] private float fallLimit = -5f;

    [Header("게임 오버 UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameOverUI gameOverUI;

    private bool isGameOver = false;

    private void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (isGameOver)
            return;

        // 맵 아래로 떨어졌을 때만 게임 오버
        if (transform.position.y < fallLimit)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        Debug.Log("플레이어 낙하! 게임 오버!");

        Time.timeScale = 0f;

        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
        else if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("게임 오버 UI가 연결되지 않았습니다.");
        }
    }

    public void RestartGame()
    {
        Debug.Log("다시 시작 버튼 클릭!");

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
