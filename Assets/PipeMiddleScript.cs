using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public LogicScript logic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Debug.Log("PipeMiddleScript: Finding Logic object");
        logic = GameObject.FindGameObjectsWithTag("Logic")[0].GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 6)    // Bird layer
        {
            // Debug.Log($"PipeMiddleScript: Bird passed through layer pipe {gameObject.name} on layer {collision.gameObject.layer}");
            logic.addScore(1);
        }
    }
}
