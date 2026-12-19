using UnityEngine;

public class SpikeSpawner : MonoBehaviour
{
    public GameObject spikePrefab;
    public Vector2 areaSize = new Vector2(8, 8);
    public float interval = 1.5f;
    public float activeRange = 25;

    private float nextSpawnTime;
    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;
        if (Vector3.Distance(player.position, transform.position) > activeRange) return;
        if (Time.time < nextSpawnTime) return;

        nextSpawnTime = Time.time + interval;

        float x = Random.Range(-areaSize.x / 2, areaSize.x / 2);
        float z = Random.Range(-areaSize.y / 2, areaSize.y / 2);
        Vector3 spawnPos = transform.position + new Vector3(x, 0, z);

        Instantiate(spikePrefab, spawnPos, Quaternion.identity);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(areaSize.x, 0.2f, areaSize.y));
    }
}