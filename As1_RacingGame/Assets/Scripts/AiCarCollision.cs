using UnityEngine;

public class AiCarCollision : MonoBehaviour
{
    public float reEnableCollisionSpeed = 10f;
    public float disableCollisionSpeed = 5f;

    private Collider aiCollider;
    private Collider playerCollider;
    private PlayerCar playerCar;

    private bool collisionDisabled = false;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        playerCar = player.GetComponent<PlayerCar>();
        playerCollider = player.GetComponentInChildren<Collider>();
        aiCollider = GetComponent<Collider>();

        if (aiCollider == null || playerCollider == null) return;
    }

    void Update()
    {
        if (playerCar == null) return;

        float speed = playerCar._currentSpeed;

        if (!collisionDisabled && speed <= disableCollisionSpeed)
        {
            Physics.IgnoreCollision(aiCollider, playerCollider, true);
            collisionDisabled = true;
        }

        if (collisionDisabled && speed >= reEnableCollisionSpeed)
        {
            Physics.IgnoreCollision(aiCollider, playerCollider, false);
            collisionDisabled = false;
        }
    }
}
