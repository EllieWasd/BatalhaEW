using UnityEngine;

public class Moeda : MonoBehaviour
{
    void Update() => transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);
}