using UnityEngine;

public class CollectableSpawner : MonoBehaviour
{
    [SerializeField] private GameObject roomLocations;
    [SerializeField] private GameObject collectable;

    // Start is called before the first frame update
    void Start()
    {
        SpawnCollectables();
    }

    private void SpawnCollectables()
    {
        collectable.transform.position = GetRandomSpawnPoint();
    }

    private Vector3 GetRandomSpawnPoint()
    {
        var random = new System.Random();
        GameObject spawnPoint = roomLocations.transform.GetChild(random.Next(0, roomLocations.transform.childCount)).gameObject;
        return spawnPoint.transform.position;
    }
}
