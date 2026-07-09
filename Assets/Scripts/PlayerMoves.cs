using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoves : MonoBehaviour
{

    public AudioSource audioSource;

    public DialogueController dialogueController;

    public AudioClip reduceZoneSound;
    public AudioClip boostZoneSound;
    public AudioClip reverseZoneSound;
    public AudioClip deathSound;
    public AudioClip collectSound;
    public AudioClip normalMoveSound;

    public float gravityStr = 20f;
    public float maxSpeed = 20f;
    public float boostMultiplier = 30f;
    public float reduceMultiplier = 0.05f;

    private Rigidbody2D rb;

    private bool wasBoosting = false;
    private bool wasReducing = false;
    private bool wasInReverseZone = false;
    private bool gameStarted = false;

    public bool IsBoosting { get; private set; }
    public bool IsReducing { get; private set; }
    public bool IsInReverseZone { get; private set; }

    private Vector2 currentDir;

    public static PlayerMoves Instance { get; private set; }

    public void SetBoosting(bool value)
    {
        IsBoosting = value;
    }

    public void SetReducing(bool value)
    {
        IsReducing = value;
    }

    public void SetReverseZone(bool value)
    {
        IsInReverseZone = value;
    }

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        currentDir = Vector2.down;

        audioSource = GetComponent<AudioSource>();

        if (dialogueController == null)
            dialogueController = DialogueController.Instance;

        Physics2D.gravity = Vector2.zero;

        Time.timeScale = 0f;

        gameStarted = false;
    }

    public void PlayDeathSound()
    {
        audioSource.PlayOneShot(deathSound,PlayerPrefs.GetFloat(Constants.EffectsVolumeKey, 1f));
    }
    void FixedUpdate()
    {
       
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void Update()
    {

        if (dialogueController == null)
            dialogueController = DialogueController.Instance;
        if (Time.timeScale == 0f && gameStarted)
            return;

        if (dialogueController != null && dialogueController.IsDialogueOpen)
            return;

        bool pressedMovementKey = false;

        if (!gameStarted && (Keyboard.current.wKey.wasPressedThisFrame ||
                            Keyboard.current.aKey.wasPressedThisFrame ||
                            Keyboard.current.sKey.wasPressedThisFrame ||
                            Keyboard.current.dKey.wasPressedThisFrame))
        {
            gameStarted = true;
            Time.timeScale = 1f;
        }

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            currentDir = Vector2.up;
            pressedMovementKey = true;
        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            currentDir = Vector2.down;
            pressedMovementKey = true;
        }

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            currentDir = Vector2.left;
            pressedMovementKey = true;
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            currentDir = Vector2.right;
            pressedMovementKey = true;
        }

        if (IsBoosting && !wasBoosting)
        {
            audioSource.PlayOneShot(boostZoneSound, PlayerPrefs.GetFloat(Constants.EffectsVolumeKey, 1f));
        }

        if (IsReducing && !wasReducing)
        {
            audioSource.PlayOneShot(reduceZoneSound, PlayerPrefs.GetFloat(Constants.EffectsVolumeKey, 1f));
        }

        if (IsInReverseZone && !wasInReverseZone)
        {
            audioSource.PlayOneShot(reverseZoneSound, PlayerPrefs.GetFloat(Constants.EffectsVolumeKey, 1f));
        }

        
        if (!IsInReverseZone && wasInReverseZone)
        {
            audioSource.PlayOneShot(reverseZoneSound, PlayerPrefs.GetFloat(Constants.EffectsVolumeKey, 1f));
        }

        
        if (pressedMovementKey)
        {
            audioSource.PlayOneShot(normalMoveSound, PlayerPrefs.GetFloat(Constants.EffectsVolumeKey, 1f));
        }

        
        wasBoosting = IsBoosting;
        wasReducing = IsReducing;
        wasInReverseZone = IsInReverseZone;

        float g = gravityStr;

        if (IsReducing)
            g *= reduceMultiplier;
        else if (IsBoosting)
            g *= boostMultiplier;

        Vector2 finalDir = currentDir;

        if (IsInReverseZone)
            finalDir *= -1;

        Physics2D.gravity = finalDir * g;
    }

}
