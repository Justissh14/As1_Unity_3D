using UnityEngine;

public class AiCarCollision : MonoBehaviour
{
    public float collisionSpeedThreshold = 50f;
    private GameObject player;
    private PlayerCar playerCar;
    private Collider carCollider;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerCar = player.GetComponent<PlayerCar>();
            carCollider = GetComponent<Collider>();
            if (carCollider != null)
                Physics.IgnoreCollision(carCollider, player.GetComponent<Collider>(), true);
        }
    }

    void Update()
    {
        if (playerCar == null || carCollider == null) return;

        float playerSpeed = playerCar._currentSpeed;
        if (playerSpeed > collisionSpeedThreshold)
            Physics.IgnoreCollision(carCollider, player.GetComponent<Collider>(), false);
        else
            Physics.IgnoreCollision(carCollider, player.GetComponent<Collider>(), true);
    }
}
