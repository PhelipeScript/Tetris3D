using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Options Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "GameScene";

    private void Start()
    {
        // Garantir que apenas o menu principal está ativo
        ShowMainMenu();

        // Carregar configurações salvas
        LoadSettings();

        AudioManager.Instance?.PlayMusic();

        // Configurar listeners dos sliders
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);

        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    /// <summary>
    /// Botão PLAY
    /// </summary>
    public void OnPlayButton()
    {
        AudioManager.Instance?.PlaySFX("Move");
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>
    /// Botão OPTIONS
    /// </summary>
    public void OnOptionsButton()
    {
        AudioManager.Instance?.PlaySFX("Move");
        ShowOptions();
    }

    /// <summary>
    /// Botão CONTROLS
    /// </summary>
    public void OnControlsButton()
    {
        AudioManager.Instance?.PlaySFX("Move");
        ShowControls();
    }

    /// <summary>
    /// Botão QUIT
    /// </summary>
    public void OnQuitButton()
    {
        AudioManager.Instance?.PlaySFX("GameOver");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    /// <summary>
    /// Botão BACK
    /// </summary>
    public void OnBackButton()
    {
        AudioManager.Instance?.PlaySFX("Move");
        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    private void ShowOptions()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(true);
        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    private void ShowControls()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(true);
    }

    // Callbacks dos sliders
    private void OnMasterVolumeChanged(float value)
    {
        AudioManager.Instance?.SetMasterVolume(value);
        SaveSettings();
    }

    private void OnMusicVolumeChanged(float value)
    {
        AudioManager.Instance?.SetMusicVolume(value);
        SaveSettings();
    }

    private void OnSFXVolumeChanged(float value)
    {
        AudioManager.Instance?.SetSFXVolume(value);
        SaveSettings();
    }

    // Salvar/Carregar configurações
    private void SaveSettings()
    {
        if (masterVolumeSlider != null)
            PlayerPrefs.SetFloat("MasterVolume", masterVolumeSlider.value);

        if (musicVolumeSlider != null)
            PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);

        if (sfxVolumeSlider != null)
            PlayerPrefs.SetFloat("SFXVolume", sfxVolumeSlider.value);

        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        float masterVol = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);

        if (masterVolumeSlider != null)
            masterVolumeSlider.value = masterVol;

        if (musicVolumeSlider != null)
            musicVolumeSlider.value = musicVol;

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = sfxVol;

        // Aplicar volumes no AudioManager
        AudioManager.Instance?.SetMasterVolume(masterVol);
        AudioManager.Instance?.SetMusicVolume(musicVol);
        AudioManager.Instance?.SetSFXVolume(sfxVol);
    }
}