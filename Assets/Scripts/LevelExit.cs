using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public string nextSceneName = "Level2";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        SceneLoader.LoadScene(nextSceneName);
    }
}
