using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public TMPro.TextMeshProUGUI panelTitle;

    public string nextLevelName;

    public GameObject levelCompletePanel;
    public GameObject nextLevelButton;


    private bool isDeath=false;
    public static Portal Instance { get; private set; }
    void Awake()
    {
        Instance = this;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PlayerTag))
        {
            panelTitle.text = "Level Complete!";

            isDeath = false;

            Physics2D.gravity = Vector2.zero;

            nextLevelButton.SetActive(true);
            levelCompletePanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }


    public void ShowDeathPanel()
    {
        

        if (SkipLevel.Instance != null)
        {
            bool limitReached = SkipLevel.Instance.CheckDeathLimit(this);

            if (limitReached)
            {
                return;
            }
        }

        panelTitle.text = "Game Over";
        isDeath = true;

        Physics2D.gravity = Vector2.zero;

        nextLevelButton.SetActive(false);
        levelCompletePanel.SetActive(true);

        PlayerMoves.Instance.GetComponent<PlayerSpriteChanger>().isDead = true; 
        PlayerMoves.Instance.enabled = false;

        Time.timeScale = 0f;
    }
    public void NextLevel()
    {
        if (isDeath) return;
        SceneManager.LoadScene(nextLevelName);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(Constants.MainMenuKey);
    }

    public void RestartLevel()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void ForceLevelComplete()
    {
        DialogueController.Instance.dialoguePanel.SetActive(false);

        panelTitle.text = "Level Complete!";

        isDeath = false;

        Physics2D.gravity = Vector2.zero;

        nextLevelButton.SetActive(true);
        levelCompletePanel.SetActive(true);

        PlayerMoves.Instance.enabled = false;

        Time.timeScale = 0f;
    }
}
