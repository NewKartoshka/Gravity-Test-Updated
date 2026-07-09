using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject menuCanvas;
    public GameObject dialoguePanel;
    public GameObject mainPanel;
    public GameObject soundPanel;
    public GameObject howToPlayPanel;

    public Slider musicSlider;
    public Slider effectsSlider;

    private bool isPaused = false;

    void Start()
    {
        if (menuCanvas != null)
            menuCanvas.SetActive(false);

        mainPanel.SetActive(true);
        soundPanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        musicSlider.value = PlayerPrefs.GetFloat(Constants.MusicVolumeKey, 1f);
        effectsSlider.value = PlayerPrefs.GetFloat(Constants.EffectsVolumeKey, 1f);
    }

   void Update()
{
    if (dialoguePanel != null && dialoguePanel.activeSelf)
    {
        return;
    }

    if (Input.GetKeyDown(KeyCode.Escape))
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }
}

    public void PauseGame()
    {
        isPaused = true;

        menuCanvas.SetActive(true);
        mainPanel.SetActive(true);
        soundPanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;

        menuCanvas.SetActive(false);

        Time.timeScale = 1f;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("LoadingScreen");
    }

    public void OpenSoundPanel()
    {
        mainPanel.SetActive(false);

        soundPanel.SetActive(true);
    }
    public void OpenHowToPlayPanel()
    {
        mainPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void BackToMainPanel()
    {
        soundPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void ChangeMusicVolume()
    {
        PlayerPrefs.SetFloat(Constants.MusicVolumeKey, musicSlider.value);



        if (MusicManager.instance != null)
        {
            MusicManager.instance.SetMusicVolume(musicSlider.value);
        }
    }

    public void ChangeEffectsVolume()
    {
        PlayerPrefs.SetFloat(Constants.EffectsVolumeKey, effectsSlider.value);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Constants.MainMenuKey);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}