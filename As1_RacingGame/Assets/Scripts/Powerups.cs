using System.Collections;
using UnityEngine;

public class Powerups : MonoBehaviour
{
    [SerializeField] GameObject powerUp1;
    [SerializeField] GameObject aiPolice;


    void OnTriggerEnter(Collider other)
    {
        Debug.Log("PowerupCollected");
        powerUp1.SetActive(false);
        StartCountdown();


    }

    private void StartCountdown()
    {
        StartCoroutine(TimerCountdown());
        Debug.Log("CountStrtd");
    }

    private IEnumerator TimerCountdown()
    {
        aiPolice.SetActive(false);
        yield return new WaitForSeconds(10f);
        aiPolice.SetActive(true);

    }

}
