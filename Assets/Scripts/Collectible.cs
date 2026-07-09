using UnityEngine;

public class Collectible : MonoBehaviour
{

    public float rotationSpeed = 5f;

    void Update()
    {
        transform.Rotate(0, 0, rotationSpeed);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
       

        if (collision.CompareTag(Constants.PlayerTag))
        {

            PlayerMoves player = collision.GetComponent<PlayerMoves>();

            player.audioSource.PlayOneShot(player.collectSound);

            ScoreManager.instance.AddScore(1);

            Destroy(gameObject);
        }
    }

}
