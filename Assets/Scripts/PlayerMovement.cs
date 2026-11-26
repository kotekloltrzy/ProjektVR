using UnityEngine;
using UnityEngine.Splines;

public class PlayerMovement : MonoBehaviour
{
    public SplineContainer track;

    [Header("Movement")]
    public float speed = 0f;
    public float gravity = 9.81f;
    public float maxSpeed = 35f;

    [Header("Position")]
    [Range(0f, 1f)]
    public float progress = 0f;

    void Update()
    {
        float dt = Time.deltaTime;

        // Kierunek toru
        Vector3 direction =
            track.EvaluateTangent(0, progress);

        // Przyspieszenie wynikaj¹ce z nachylenia
        float acceleration =
            Vector3.Dot(Vector3.down, direction) * gravity;

        speed += acceleration * dt;

        speed = Mathf.Clamp(speed, 0f, maxSpeed);

        // Przemieszczanie wzd³u¿ toru
        float trackLength = track.CalculateLength();

        progress += speed * dt / trackLength;
        progress = Mathf.Clamp01(progress);

        // Aktualizacja pozycji
        transform.position =
            track.EvaluatePosition(0, progress);

        // Obrót zgodny z nachyleniem
        transform.rotation = Quaternion.LookRotation(
            direction,
            track.EvaluateUpVector(0, progress)
        );
    }
}