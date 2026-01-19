using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FruitSpawner_for_Menu : MonoBehaviour
{
    public GameObject[] fruitPrefabs; // Array of fruit prefabs
    public float spawnDelay = 1f; // Delay between spawns
    public float minVelocity = 5f; // Minimum velocity
    public float maxVelocity = 10f; // Maximum velocity
    public float minAngle = 30f; // Minimum angle
    public float maxAngle = 60f; // Maximum angle

    void Start()
    {
        StartCoroutine(SpawnFruits());
    }

    IEnumerator SpawnFruits()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnDelay);

            // Randomly select a fruit prefab
            GameObject fruitPrefab = fruitPrefabs[Random.Range(0, fruitPrefabs.Length)];

            
            GameObject fruit = Instantiate(fruitPrefab, transform.position, Quaternion.identity);

            
            float randomVelocity = Random.Range(minVelocity, maxVelocity);

            
            float randomAngle = Random.Range(minAngle, maxAngle);
            Vector2 direction = new Vector2(Mathf.Cos(randomAngle * Mathf.Deg2Rad), Mathf.Sin(randomAngle * Mathf.Deg2Rad));

            
            Rigidbody2D rb = fruit.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = direction * randomVelocity;
            }
        }
    }
}
