using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// This class defines a method to trigger scene changes.
/// </summary>
public class TriggerSceneChange : MonoBehaviour
{
    /// <summary>
    /// Method to load a new scene by its name using Unity's SceneManagement.
    /// </summary>
    /// <param name="sceneName">The name of the scene to move to</param>
    public void LoadNewScene(string sceneName)
    {
        Debug.Log("Loading new scene: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }
}
