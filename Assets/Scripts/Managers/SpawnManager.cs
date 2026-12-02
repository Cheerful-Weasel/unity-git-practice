using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] EnemyPrefabs;
    public void SpawnEnemy(GameObject prefab, Vector3 position)
    {
        Enemy enemy = Instantiate(prefab, position, Quaternion.identity).GetComponent<Enemy>();
        enemy.Move();
        Destroy(enemy.gameObject, 8f);
    }

    public IEnumerator SpawnRandom()
    {
        var camera = Camera.main;
        while (true)
        {
            int side = Random.Range(0, EnemyPrefabs.Length);
            Vector3 position = camera.ViewportToWorldPoint(new Vector3(side == 0 ? 0.04f : 0.96f, Random.Range(0.2f, 0.92f), -camera.transform.position.z));
            SpawnEnemy(EnemyPrefabs[side], position);
            yield return new WaitForSeconds(0.9f);
        }
    }
}
