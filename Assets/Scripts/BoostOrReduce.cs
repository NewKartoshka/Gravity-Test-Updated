using UnityEngine;

public class BoostOrReduce : MonoBehaviour
{
    public enum PlatformEffect
    {
        Boost,
        Reduce
    }

    [SerializeField] private PlatformEffect effect = PlatformEffect.Boost;

  

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag(Constants.PlayerTag)) return;

        if (effect == PlatformEffect.Boost)
        {
            PlayerMoves.Instance.SetBoosting(true);
        }
        if (effect == PlatformEffect.Reduce)
        {
            PlayerMoves.Instance.SetReducing(true);
            collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {

        if (!collision.gameObject.CompareTag(Constants.PlayerTag)) return;

        if (effect == PlatformEffect.Boost)
        {
            PlayerMoves.Instance.SetBoosting(false);
        }
        if (effect == PlatformEffect.Reduce)
        {
            PlayerMoves.Instance.SetReducing(false);
        }
    }
}
