using UnityEngine;

public class UpAndDown : MonoBehaviour
{
    [SerializeField] private float speed = 2f; // T?c ?? di chuy?n
    [SerializeField] private float height = 2f; // Kho?ng cách di chuy?n

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }
    private void Update()
    {
        float newY = startPosition.y + Mathf.Sin(speed * Time.time) * height;
        transform.position  = new Vector3 (startPosition.x, newY, startPosition.z);
    }
}
