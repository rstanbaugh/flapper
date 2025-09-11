using UnityEngine;

public class PipeSpawn : MonoBehaviour
{
    [Header("Prefab to spawn")]
    public GameObject pipe;

    [Header("Timing")]
    public float spawnRate = 3.0f;

    [Header("Spawn Placement")]
    public float offscreenMargin = 1f;  // how far off the right edge to spawn
    public float topMargin = 0f;        // visual cushion from screen top
    public float heightOffset = 10f;    // vertical offset from center

    private float timer = 0.0f;

    // ensure heightOffset is always positive
    void OnValidate()
    {
        if (heightOffset <= 1f) heightOffset = 10f;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // position the spawner just off the right side of the screen
        Camera cam = Camera.main;                       // get the main camera
        float halfHeight = cam.orthographicSize;        // vertical size is half the height
        float halfWidth = halfHeight * cam.aspect;      // horizontal size is half the width
        float spawnX = cam.transform.position.x + halfWidth + offscreenMargin;  // X to spawn at
        transform.position = new Vector3(spawnX, 0, 0f);    // move spawner to this X

        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
    {
        if (timer < spawnRate)      // not yet time to spawn
        {
            timer += Time.deltaTime;
        }
        else                        // time to spawn
        {
            SpawnPipe();
            timer = 0.0f;
        }
    }    }
    void SpawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        float spawnY = Random.Range(lowestPoint, highestPoint);
        Debug.Log($"PipeSpawnScript: Spawning pipe at y={spawnY}");

        Instantiate(pipe, new Vector3(transform.position.x, spawnY, 0), transform.rotation);
    
    }
}
