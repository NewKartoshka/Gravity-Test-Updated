using UnityEngine;
//Moving objects that travel up and down or left and right, and kill the player upon contact.
public class MovingDeathZone : MonoBehaviour
{
   
    public enum MovementAxis{
        Horizontal,
        Vertical
    }

    [SerializeField] private MovementAxis axis=MovementAxis.Horizontal; //choice of vertical or horizontal

    [SerializeField] private bool startMovingPositive = true;// Moving axis on start, right/up (true), left/down (false)

    [SerializeField] private float speed = 3f;//movement speed
    [SerializeField] private float rotationSpeed = 5f;//sprite rotation speed

    //not visible in inspector
    private bool movingPositive; //is it moving to right/up (true) or up/down (false)
    private Vector3 startPosition;// initial posiiton as a reference point to limit calculation
    private Rigidbody2D rb;//reference to the compenent for movement

    void Start()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        movingPositive = startMovingPositive;//copying reference of start
    }

    void Update()
    {
        transform.Rotate(0,0,rotationSpeed);
    }

    void FixedUpdate()
    {
        Vector2 direction;
        float currentPosition;
        float startAxisPosition;
        //determine the direction of movement along the axis and which position component to track (x,y)
        if (axis==MovementAxis.Horizontal)
        {
            direction = movingPositive?Vector2.right:Vector2.left;
            currentPosition = transform.position.x;
            startAxisPosition = startPosition.x;
        }
        else
        {
            direction = movingPositive ? Vector2.up : Vector2.down;
            currentPosition = transform.position.y;
            startAxisPosition = startPosition.y;
        }
        //move at a constant speed in the determined direciton
        rb.linearVelocity = direction*speed;
       


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PlayerTag))
        {
            PlayerMoves player = collision.GetComponent<PlayerMoves>();

            player.PlayDeathSound();

            collision.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero; //make speed=0

            Portal.Instance.ShowDeathPanel();
        }
        else
        {
            //if noýt player, change the direction
            movingPositive = !movingPositive;
        }
    }
}
