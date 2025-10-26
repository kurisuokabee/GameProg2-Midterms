using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform enemyContainer;
    [SerializeField] float spawnInterval;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {   
            
            SpawnEnemies();
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    void SpawnEnemies()
    {
        int randomNumber = Random.Range(1, 3);

        for (int i = 0; i < randomNumber; i++)
        {   
            Vector2 randomPoint = GetRandomPointOnCircle(7f);
            GameObject go = Instantiate(enemyPrefab, randomPoint, Quaternion.identity);
            go.transform.SetParent(enemyContainer);
        }

    }
    
    Vector2 GetRandomPointOnCircle(float radius)
    {
        float angle = Random.Range(0f, Mathf.PI * 2); // Random angle in radians
        float x = Mathf.Cos(angle) * radius;
        float y = Mathf.Sin(angle) * radius;

        return new Vector2(x, y);
    }
}
