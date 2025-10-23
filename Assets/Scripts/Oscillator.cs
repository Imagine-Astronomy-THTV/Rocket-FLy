using UnityEngine;

public class Oscillator : VanMonoBeha
{
    [SerializeField ]Vector3 movementVector; // khoang canh bao xa
    [SerializeField] float speed;

    [Header("START AND END POSITION")]
    Vector3 startPosition;
    Vector3 endPosition; 
    float movementFactor;

    protected override void Start()
    {
        base.Start();
        startPosition = transform.position;
        endPosition = startPosition + movementVector;   
    }
    private void Update()
    {
        movementFactor = Mathf.PingPong(Time.time * speed, 1f);
        transform.position = Vector3.Lerp(startPosition, endPosition, movementFactor);
    }

}
