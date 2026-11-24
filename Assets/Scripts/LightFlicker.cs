using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    [SerializeField] private float minAlpha = 0.3f;
    [SerializeField] private float maxAlpha = 0.55f;
    [SerializeField] private float speed = 3f;

    private SpriteRenderer sr;
    private float seed;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        seed = Random.value * 100f; // у каждой лампы своё мерцание
    }

    private void Update()
    {
        float n = Mathf.PerlinNoise(Time.time * speed, seed);
        Color c = sr.color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, n);
        sr.color = c;
    }
}