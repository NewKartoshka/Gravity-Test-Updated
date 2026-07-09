using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    public TextMeshProUGUI loadingText;
    private string[] dots = { ".", "..", "..." };
    
    void Start()
    {
        StartCoroutine(LoadLevel());
    }

    IEnumerator LoadLevel()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync("Level1");

        operation.allowSceneActivation = false;

        int dotIndex = 0;

        while (!operation.isDone)
        {
            loadingText.text = "Simulation Initializing" + dots[dotIndex];

            dotIndex = (dotIndex + 1) % dots.Length;

            if (operation.progress>=0.9f) {
                yield return new WaitForSeconds(0.5f);
                operation.allowSceneActivation=true;
            
            }
            yield return new WaitForSeconds(0.3f);


        }
    }
}
