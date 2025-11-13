using UnityEngine;
using System.Collections;

public class TrafficManager : MonoBehaviour
{
    [System.Serializable]
    public class Lane
    {
        public Transform spawnPoint;
        public WaypointPath path;
        public float minSpeed;
        public float maxSpeed;
        public GameObject[] carPrefabs;
        public float spawnInterval = 3f;
    }

    public Lane[] lanes;
    

    void Start()
    {
        foreach (Lane lane in lanes)
        {
            StartCoroutine(SpawnCars(lane));
        }
    }

    private IEnumerator SpawnCars(Lane lane)
    {
        while (true)
        {
            SpawnCar(lane);
            yield return new WaitForSeconds(lane.spawnInterval);
        }
    }

    private void SpawnCar(Lane lane)
    {
        if (lane.carPrefabs.Length == 0) return;

        GameObject carPrefab = lane.carPrefabs[Random.Range(0, lane.carPrefabs.Length)];
        GameObject car = Instantiate(carPrefab, lane.spawnPoint.position, lane.spawnPoint.rotation);

        AiCar ai = car.GetComponent<AiCar>();
        if (ai != null)
        {
            ai.path = lane.path;
            ai.speed = Random.Range(lane.minSpeed, lane.maxSpeed);
        }

        car.AddComponent<CarEndDestroy>().endPoint = lane.path.waypoints[lane.path.waypoints.Length - 1];
    }
}

public class CarEndDestroy : MonoBehaviour
{
    public Transform endPoint;
    public float destroyDistance = 2f;

    void Update()
    {
        if (Vector3.Distance(new Vector3(transform.position.x, 0, transform.position.z),
                             new Vector3(endPoint.position.x, 0, endPoint.position.z)) < destroyDistance)
        {
            Destroy(gameObject);
        }
    }
}
