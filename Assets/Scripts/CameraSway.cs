using UnityEngine;

public class CameraSway : MonoBehaviour
{
    [SerializeField] private float amount = 0.04f; // насколько качает
    [SerializeField] private float speed = 1.2f;   // как быстро
    [SerializeField] private float tilt = 0.25f;   // наклон в градусах

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        float t = Time.time * speed;
        transform.position = startPos + new Vector3(0f, Mathf.Sin(t) * amount, 0f);
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t + 0.6f) * tilt);
    }
}