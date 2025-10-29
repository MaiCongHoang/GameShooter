using Unity.Mathematics;
using UnityEngine;
using System;


public class SpawnStar : MonoBehaviour
{
    [SerializeField] float spawnRates = 5f;
    [SerializeField] GameObject starPrefabs;

    float xMin;
    float xMax;
    float ySpawn;
    void Start()
    {
        xMin = Camera.main.ViewportToWorldPoint(new Vector3(.1f, 0, 0)).x;
        xMax = Camera.main.ViewportToWorldPoint(new Vector3(.9f, 0, 0)).x;
        ySpawn = Camera.main.ViewportToWorldPoint(new Vector3(0, 1.25f, 0)).y;

        InvokeRepeating("SpawnStars", 2, spawnRates);
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnStars()
    {
        float randX = UnityEngine.Random.Range(xMin, xMax);
        Instantiate(starPrefabs, new Vector3(randX, ySpawn, 0), Quaternion.identity);
    }
}
