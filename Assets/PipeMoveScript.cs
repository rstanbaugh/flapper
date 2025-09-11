using UnityEngine;

public class PipeMove : MonoBehaviour
{
    public float moveSpeed = 5f;        // speed at which the pipe moves left
    public float deadZone = -30.0f;     // x position at which the pipe will be destroyed


    // Update is called once per frame
    void Update()
    {
        // move the pipe left
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < deadZone)
        {
            Debug.Log($"PipeMoveScript: Destroying pipe {gameObject.name} at x={transform.position.x}");
            Destroy(gameObject);
        } 
    }
}
