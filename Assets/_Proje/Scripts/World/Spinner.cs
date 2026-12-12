using UnityEngine;

/// <summary>Sürekli döner (değirmen kanatları vb.).</summary>
public class Spinner : MonoBehaviour
{
    public Vector3 axis = Vector3.forward;
    public float speed = 20f;
    void Update() => transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
}
