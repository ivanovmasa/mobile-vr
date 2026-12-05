using UnityEngine;

public class CollectableSpawner : MonoBehaviour
{
    [SerializeField] private GameObject roomLocations;
    [SerializeField] private GameObject collectable;
    private GameObject spawnPoint;

    // Start is called before the first frame update
    void Start()
    {
        SpawnCollectables();
    }

    private void SpawnCollectables()
    {
        GetRandomSpawnPoint();
        collectable.transform.position = spawnPoint.transform.position;
        collectable.transform.rotation = spawnPoint.transform.rotation;
    }

    private void GetRandomSpawnPoint()
    {
        var random = new System.Random();
        spawnPoint = roomLocations.transform.GetChild(random.Next(0, roomLocations.transform.childCount)).gameObject;
    }
}
