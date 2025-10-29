using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPlay : MonoBehaviour
{
    public void MainMenuPlay()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
