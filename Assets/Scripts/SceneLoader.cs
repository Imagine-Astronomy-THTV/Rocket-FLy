using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : Singleton<SceneLoader>
{
    
    [SerializeField] float delayScene = 1.5f;
  
    public void LoadLevel()
    {
        
        //this.movePlayer.enabled = false;
        Invoke(nameof(LoadNextLevel), delayScene); // G?i ph??ng th?c ReloadScene sau 2 giây


    }
    public void LoadNextLevel()
    {
        
       
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;

        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0;
        }
        SceneManager.LoadScene(nextScene);
    }
    public void ReloadLevel()
    {
        
        Invoke(nameof(ReloadScene), delayScene); // G?i ph??ng th?c ReloadScene sau 2 giây
      

    }
    public void ReloadScene()
    {
        //isControlable = false;
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
        // hoac thay current = 0 de chay scene dau tien

    }
}
