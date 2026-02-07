using UnityEngine;

public class LevelExit3D : MonoBehaviour
{
    public string nextSceneName = "Level2";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        SceneLoader.LoadScene(nextSceneName);
    }
}
