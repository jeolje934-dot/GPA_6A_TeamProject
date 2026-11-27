
using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("코인 사운드")]
    [SerializeField] private AudioClip coinSound;

    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 1.0f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("코인 획득!");

            AudioSource sfxAudioSource =
                other.GetComponent<AudioSource>();

            if (sfxAudioSource != null && coinSound != null)
            {
                sfxAudioSource.PlayOneShot(
                    coinSound,
                    soundVolume
                );

                Debug.Log("코인 사운드 재생 시도");
            }
            else
            {
                Debug.LogWarning(
                    "Player AudioSource 또는 Coin Sound가 없습니다."
                );
            }

            Destroy(gameObject);
        }
    }
}
