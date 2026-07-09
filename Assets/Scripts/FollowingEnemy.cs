using UnityEngine;
using UnityEngine.SceneManagement;

public class FollowingEnemy : MonoBehaviour
{
    public float initialSpeed = 2f;
    public float acceleration = 0.4f;
    public float survivalTime = 30f;
    private float currentSpeed;
    private float timeElapsed = 0f;

    public TMPro.TextMeshProUGUI panelTitle;

    public GameObject levelCompletePanel;
    public GameObject restartButton;

    private Transform playerTransform;
    
    private Rigidbody2D rb;

   

    private bool levelComplete = false;
    private bool timerStarted = false;

    void Start()
    {
        playerTransform = PlayerMoves.Instance.transform;
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = initialSpeed;
    }

    void FixedUpdate()
    {
        if (levelComplete) return;

        currentSpeed += acceleration * Time.fixedDeltaTime;

        Vector2 direction = (playerTransform.position - transform.position).normalized;
        rb.linearVelocity = direction * currentSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void Update()
    {
        

        if (levelComplete) return;

        
        if (!timerStarted && (Input.GetKeyDown(KeyCode.W) ||
                              Input.GetKeyDown(KeyCode.A) ||
                              Input.GetKeyDown(KeyCode.S) ||
                              Input.GetKeyDown(KeyCode.D)))
        {
            timerStarted = true;
        }

        
        if (timerStarted)
        {
            timeElapsed += Time.unscaledDeltaTime;

            if (timeElapsed > survivalTime)
            {
                LevelComplete();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PlayerTag) && !levelComplete)
        {
            collision.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

            ShowGameOver();

            levelComplete = true;
        }
    }

    void ShowGameOver()
    {
        levelComplete = true;

        panelTitle.text = "Game Over";

        levelCompletePanel.SetActive(true);
        restartButton.SetActive(true);

        Time.timeScale = 0f;
    }

    void LevelComplete()
    {
        levelComplete = true;

        panelTitle.text = "Level Complete!";

        levelCompletePanel.SetActive(true);
        restartButton.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Scenes/MainMenu");
    }
}