using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private float loadingTime;


    public GameObject policeCar;
    public GameObject playerCar;
    public Canvas mainMenuCanvas;
    public Canvas loadingScreen;

  
    public void OnPlay()
    {
      mainMenuCanvas.gameObject.SetActive(false);
      loadingScreen.gameObject.SetActive(true);
      StartCountdown();

    }

    //I plan on adding the new game modes here later

    public void OnQuit()
    {
        Application.Quit();
        Debug.Log("GameENded");

    }

    public void OnRetry()
    {
        SceneManager.LoadScene("LevelOne");

    }






    private void StartCountdown()
    {
        StartCoroutine(LoadingCountdown());
        Debug.Log("CountStrtd");
    }

    private IEnumerator LoadingCountdown()
    {
        yield return new WaitForSeconds(loadingTime);
        loadingScreen.gameObject.SetActive(false);
        playerCar.SetActive(true);
        policeCar.SetActive(true);
        Debug.Log("CountDone");

    }

}
