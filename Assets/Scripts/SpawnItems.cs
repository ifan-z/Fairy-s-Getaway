using UnityEngine;

public class SpawnItems : MonoBehaviour
{
    public GameObject obstacle;
    public GameObject collectible;
    public float maxX;
    public float minX;
    public float maxY;
    public float minY;
    public float timeBetweenSpawnObstacle;
    public float timeBetweenSpawnCollectible;
    private float spawnTimeObstacle;
    private float spawnTimeCollectible;
    private float radius = 0.4f;
    private float moveDist = 1f;

    // Update is called once per frame
    void Update()
    {
        if (Time.time > spawnTimeObstacle && GameObject.FindGameObjectWithTag("Player") != null)
        {
            SpawnObstacle();
            spawnTimeObstacle = Time.time + timeBetweenSpawnObstacle;
        }
        if (Time.time > spawnTimeCollectible && GameObject.FindGameObjectWithTag("Player") != null)
        {
            SpawnCollectible();
            spawnTimeCollectible = Time.time + timeBetweenSpawnCollectible;
        }
    }

    void SpawnObstacle()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        Vector3 newpos = transform.position + new Vector3(randomX, randomY, 0);
        var checkResult = Physics2D.OverlapAreaAll(newpos, new Vector2(moveDist/2, moveDist/2));
        if (checkResult.Length != 0)
        {
            float randomSide = Random.Range(-1, 1);
            if ((randomSide > 0 && newpos.y + moveDist < maxY - moveDist/2) || newpos.y - moveDist > minY + moveDist/2)
            {
                newpos.y += moveDist;
            } else
            {
                newpos.y -= moveDist;
            }
        }

        Instantiate(obstacle, transform.position + new Vector3(randomX, randomY, 0), transform.rotation);
    }

    void SpawnCollectible()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        Vector3 newpos = transform.position + new Vector3(randomX, randomY, 0);
        var checkResult = Physics2D.OverlapCircleAll(newpos, radius);
        if (checkResult.Length != 0)
        {
            float randomSide = Random.Range(-1, 1);
            if ((randomSide > 0 && newpos.y + moveDist < maxY - radius) || newpos.y - moveDist > minY + radius)
            {
                newpos.y += moveDist;
            } else
            {
                newpos.y -= moveDist;
            }
        }

        Instantiate(collectible, newpos, transform.rotation);
    }
}
