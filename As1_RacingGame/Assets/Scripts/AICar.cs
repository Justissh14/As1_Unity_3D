using UnityEngine;

public class AiCar : MonoBehaviour
{
    public WaypointPath path;
    public float speed = 10f;
    private int currentIndex = 0;

    void Update()
    {
        if (path == null || path.waypoints.Length == 0) return;

        Transform target = path.waypoints[currentIndex];
        Vector3 dir = (target.position - transform.position).normalized;

        transform.position += dir * speed * Time.deltaTime;
        transform.forward = Vector3.Lerp(transform.forward, dir, Time.deltaTime * 5f);

        if (Vector3.Distance(transform.position, target.position) < 1f)
        {
            currentIndex = (currentIndex + 1) % path.waypoints.Length;
        }
    }
}
