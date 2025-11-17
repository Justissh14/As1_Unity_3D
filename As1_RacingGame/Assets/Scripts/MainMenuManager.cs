using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
  
    public void OnPlay()
    {
      gameObject.SetActive(false);
    }

    //I plan on adding the new game modes here later

    public void OnQuit()
    {
        Application.Quit();
    }

}
