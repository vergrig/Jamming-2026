using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pauseMenuRoot;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;

    [Header("Targets")]
    [SerializeField] private FPSController fpsController;

    [Header("Defaults")]
    [SerializeField, Range(0f, 1f)] private float defaultVolume = 1f;

    [SerializeField] private float defaultMouseSensitivity = 0.08f;
    [SerializeField] private float minMouseSensitivity = 0.02f;
    [SerializeField] private float maxMouseSensitivity = 0.25f;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(false);

        float vol = PlayerPrefs.GetFloat("master_volume", defaultVolume);
        float sens = PlayerPrefs.GetFloat("mouse_sens", defaultMouseSensitivity);

        ApplyVolume(vol);
        ApplySensitivity(sens);

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = vol;
            volumeSlider.onValueChanged.AddListener(ApplyVolume);
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = minMouseSensitivity;
            sensitivitySlider.maxValue = maxMouseSensitivity;
            sensitivitySlider.value = sens;
            sensitivitySlider.onValueChanged.AddListener(ApplySensitivity);
        }
    }

    public void TogglePause()
    {
        if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        IsPaused = true;

        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (fpsController != null)
            fpsController.SetInputEnabled(false);
    }

    public void Resume()
    {
        IsPaused = false;

        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (fpsController != null)
            fpsController.SetInputEnabled(true);
    }

    public void QuitGame()
    {
        Application.Quit();

        // Time.timeScale = 1f;
        // SceneManager.LoadScene("MainMenu");
    }

    private void ApplyVolume(float v)
    {
        AudioListener.volume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat("master_volume", AudioListener.volume);
    }

    private void ApplySensitivity(float sens)
    {
        sens = Mathf.Clamp(sens, minMouseSensitivity, maxMouseSensitivity);
        if (fpsController != null)
            fpsController.SetMouseSensitivity(sens);

        PlayerPrefs.SetFloat("mouse_sens", sens);
    }

}
