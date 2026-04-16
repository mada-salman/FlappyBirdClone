using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePair;
    public float spawnRate = 2f;
    public float heightOffset = 2f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnRate)
        {
            SpawnPipe();
            timer = 0;
        }
    }

    void SpawnPipe()
    {
        float y = Random.Range(-heightOffset, heightOffset);
        Instantiate(pipePair, new Vector3(6, y, 0), Quaternion.identity);
    }
}
