using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{
    public GameObject finishLine;
    private void OnTriggerEnter(Collider collision)
    {
        Destroy(finishLine);
        SceneManager.LoadScene("Success");
    }
}
