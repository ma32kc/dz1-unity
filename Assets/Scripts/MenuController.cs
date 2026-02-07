using UnityEngine;

public class MenuController : MonoBehaviour
{
    public string level1SceneName = "Level1";

    public void Play()
    {
        if (GameSession.Instance != null)
        {
            Destroy(GameSession.Instance.gameObject);
        }

        SceneLoader.LoadScene(level1SceneName);
    }

    public void Exit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
