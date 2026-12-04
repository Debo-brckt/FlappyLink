using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{

    private float _timer = 0.0f;
    [SerializeField] private float spawnRate = 2.0f;
    [SerializeField] private GameObject pillarPrefab;

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > spawnRate)
        {
            SpawnPillar();
            _timer = 0.0f;
        }
    }

    private void SpawnPillar()
    {
        Instantiate(pillarPrefab, transform.position, transform.rotation);
    }
}
