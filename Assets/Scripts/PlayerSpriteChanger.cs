using UnityEngine;

public class PlayerSpriteChanger : MonoBehaviour
{
    public DialogueController dialogueController;

    public SpriteRenderer spriteRenderer;

    private PlayerMoves playerMoves;

    public Sprite idleSprite;
    public Sprite leftSprite;
    public Sprite rightSprite;
    public Sprite topSprite;
    public Sprite botSprite;
    public Sprite boostedLeftSprite;
    public Sprite boostedRightSprite;
    public Sprite boostedTopSprite;
    public Sprite boostedBotSprite;
    public Sprite reducedLeftSprite;
    public Sprite reducedRightSprite;
    public Sprite reducedTopSprite;
    public Sprite reducedBotSprite;
    public Sprite deathSprite;

    public bool isDead = false;



    void Start()
    {
        playerMoves = GetComponent<PlayerMoves>();

    }
   
    void Update()
    {

        if (Time.timeScale == 0f)
            return;

        if (dialogueController != null && dialogueController.IsDialogueOpen)
            return;

        if (isDead)
        {
            spriteRenderer.sprite = deathSprite;
            return;
        }


        if (playerMoves.IsReducing == true)
        {

            if (Input.GetKeyDown(KeyCode.D))
            {
                spriteRenderer.sprite = reducedLeftSprite;
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                spriteRenderer.sprite = reducedRightSprite;
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                spriteRenderer.sprite = reducedTopSprite;
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                spriteRenderer.sprite = reducedBotSprite;
            }

        }
        if (playerMoves.IsBoosting==true)
        {

            if (Input.GetKeyDown(KeyCode.D))
            {
                spriteRenderer.sprite = boostedLeftSprite;
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                spriteRenderer.sprite = boostedRightSprite;
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                spriteRenderer.sprite = boostedTopSprite;
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                spriteRenderer.sprite = boostedBotSprite;
            }

        }

        if (playerMoves.IsBoosting == false && playerMoves.IsReducing == false)
        {
            if (Input.GetKeyDown(KeyCode.D))
            {
                spriteRenderer.sprite = leftSprite;
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                spriteRenderer.sprite = rightSprite;
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                spriteRenderer.sprite = topSprite;
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                spriteRenderer.sprite = botSprite;
            }

        }

       

     
        
        if (
            !Input.GetKey(KeyCode.W) &&
            !Input.GetKey(KeyCode.A) &&
            !Input.GetKey(KeyCode.S) &&
            !Input.GetKey(KeyCode.D)
           )
        {
            spriteRenderer.sprite = idleSprite;
        }
    }
}