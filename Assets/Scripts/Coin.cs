
using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("코인 사운드")]
    [SerializeField] private AudioClip coinSound;

    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 1.0f;

    // 코인 획득 처리
    public void Collect(GameObject player)
    {
        if (player != null && coinSound != null)
        {
            AudioSource sfxAudioSource =
                player.GetComponent<AudioSource>();

            if (sfxAudioSource != null)
            {
                sfxAudioSource.PlayOneShot(
                    coinSound,
                    soundVolume
                );

                Debug.Log("코인 사운드 재생!");
            }
            else
            {
                Debug.LogWarning("Player AudioSource가 없습니다.");
            }
        }

        // 코인 비활성화
        gameObject.SetActive(false);
    }
}
