using UnityEngine;

public class DeathZone : MonoBehaviour
{



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PlayerTag))
        { collision.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

            PlayerMoves player = collision.GetComponent<PlayerMoves>();

            player.PlayDeathSound();
            Portal.Instance.ShowDeathPanel();
        }  



    }
}
