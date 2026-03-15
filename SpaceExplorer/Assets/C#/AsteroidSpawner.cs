using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;

    void Start()
    {
        InvokeRepeating("SpawnAsteroid", 2f, 3f);
    }

    void SpawnAsteroid()
    {
        float y = Random.Range(-4f, 4f);

        Vector3 pos = new Vector3(10f, y, 0);

        Instantiate(asteroidPrefab, pos, Quaternion.identity);
    }
}