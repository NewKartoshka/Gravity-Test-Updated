using UnityEngine;

public class ReverseZone : MonoBehaviour
{
   

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PlayerTag))
        {
         
            PlayerMoves.Instance.SetReverseZone(true);

            Physics2D.gravity = -Physics2D.gravity;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PlayerTag))
        {
            PlayerMoves.Instance.SetReverseZone(false);

            Physics2D.gravity = -Physics2D.gravity;
        }
    }
}
