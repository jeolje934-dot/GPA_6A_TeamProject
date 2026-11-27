
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class SettingsUI : MonoBehaviour
{
    [Header("설정창")]
    [SerializeField] private GameObject settingsPanel;

    [Header("볼륨 슬라이더")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("사운드 매니저")]
    [SerializeField] private BGMController bgmController;

    private bool isOpen = false;

    private void Start()
    {
        // 설정창 처음에는 닫기
        settingsPanel.SetActive(false);

        // 저장된 볼륨 불러오기
        float bgm = PlayerPrefs.GetFloat("BGMVolume", 0.8f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 0.8f);

        bgmSlider.value = bgm;
        sfxSlider.value = sfx;

        // 볼륨 적용
        bgmController.SetBGMVolume(bgm);
        bgmController.SetSFXVolume(sfx);

        // 슬라이더 이벤트 연결
        bgmSlider.onValueChanged.AddListener(
            bgmController.SetBGMVolume
        );

        sfxSlider.onValueChanged.AddListener(
            bgmController.SetSFXVolume
        );
    }

    private void Update()
    {
        // ESC 키 입력 확인
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleSettings();
        }
    }

    // 설정창 열기 / 닫기
    public void ToggleSettings()
    {
        isOpen = !isOpen;

        settingsPanel.SetActive(isOpen);

        if (isOpen)
        {
            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // 설정창 닫기 버튼
    public void CloseSettings()
    {
        if (isOpen)
        {
            ToggleSettings();
        }
    }
}
