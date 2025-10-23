using UnityEngine;

public class Spinner : MonoBehaviour
{

    [SerializeField] float xAngel = 0f;
    [SerializeField] float yAngel = 0f;
    [SerializeField] float zAngel = 0f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(xAngel, yAngel, zAngel); // chi xoay truc y
    }
}
