using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public void LoadGame()
    { 
        LevelMaintain.levelNumber = 1;
        SceneManager.LoadScene(1); 
    }
}
