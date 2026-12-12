using UnityEngine;

/// <summary>Bezlerin/ipin rüzgârda sallanması.</summary>
public class Sway : MonoBehaviour
{
    public Vector3 axis = Vector3.forward;
    public float angle = 6f;
    public float speed = 1.3f;
    Quaternion baseRot;
    float seed;

    void Start()
    {
        baseRot = transform.localRotation;
        seed = Random.value * 10f;
    }

    void Update()
    {
        float a = (Mathf.PerlinNoise(seed, Time.time * speed * 0.5f) - 0.5f) * 2f * angle;
        transform.localRotation = baseRot * Quaternion.AngleAxis(a, axis);
    }
}
