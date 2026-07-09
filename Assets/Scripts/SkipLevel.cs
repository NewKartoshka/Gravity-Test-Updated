using UnityEngine;

public class SkipLevel : MonoBehaviour
{
   
    public int deathLimit = 3;
    private static int deathCount = 0;

   

    public static SkipLevel Instance { get; private set; }
    void Awake()
    {
        Instance = this;
    }
    public bool CheckDeathLimit(Portal portal)
    {
        deathCount++;

        if (deathCount >= deathLimit)
        {
            DialogueController.Instance.ShowSingleMessage(
                "This level was already too difficult for your experience. You can move on to the next one if you want.",
                portal.ForceLevelComplete
            );

            return true;
        }

        return false;
    }
}
