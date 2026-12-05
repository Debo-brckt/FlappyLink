using System.Runtime.CompilerServices;
using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{

    private float _timer = 0.0f;
    [SerializeField] private float spawnRate = 2.0f;
    [SerializeField] private GameObject pillarPrefab;
    [SerializeField] private float spawnOffsetY = 2.0f;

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

        float highestPoint = transform.position.y - spawnOffsetY;
        float lowestPoint = transform.position.y + spawnOffsetY;

        // Permet de générer aléatoirement les piliers sur l'axe Y
        Vector3 PillarPosition = new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0.0f);


        Instantiate(pillarPrefab, PillarPosition, transform.rotation);
    }
}
