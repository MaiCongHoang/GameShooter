using Unity.Mathematics;
using UnityEngine;
using System;


public class SpawnMateor : MonoBehaviour
{
    [SerializeField] float spawnRate = 2f;
    [SerializeField] GameObject meteorPrefabs;

    float xMin;
    float xMax;
    float ySpawn;
    void Start()
    {
        xMin = Camera.main.ViewportToWorldPoint(new Vector3(.1f, 0, 0)).x;
        xMax = Camera.main.ViewportToWorldPoint(new Vector3(.9f, 0, 0)).x;
        ySpawn = Camera.main.ViewportToWorldPoint(new Vector3(0, 1.25f, 0)).y;

        InvokeRepeating("SpawnMeteor", 0, spawnRate);
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnMeteor()
    {
        float randX = UnityEngine.Random.Range(xMin, xMax);
        Instantiate(meteorPrefabs, new Vector3(randX, ySpawn, 0), Quaternion.identity);
    }
}
