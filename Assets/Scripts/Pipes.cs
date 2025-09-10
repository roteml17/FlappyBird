using UnityEngine;

public class Pipes : MonoBehaviour
{
    public float speed = 5f;
    private float leftBound = -20f;

    private void Start()
    {
        leftBound = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;
    }
    private void Update()
    {
        // Move the pipes to the left
        transform.position += Vector3.left * speed * Time.deltaTime;
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
    }
}
