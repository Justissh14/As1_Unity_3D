using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{
    public GameObject finishLine;
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player crossed finish line!");
            if (finishLine != null)
                Destroy(finishLine);

            SceneManager.LoadScene("Success");
        }

        else if (other.CompareTag("Police"))
        {
            Debug.Log("Police crossed finish line!");
            if (finishLine != null)
                Destroy(finishLine);
            SceneManager.LoadScene("LevelOne");
        }
    }
}