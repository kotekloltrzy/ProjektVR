using UnityEngine;

public class PlayerAccelerator : MonoBehaviour
{
    [SerializeField] private PositionDetector positionDetector;
    [SerializeField] private GameObject ReferencePointL;
    [SerializeField] private GameObject ReferencePointR;
    [SerializeField] private GameObject ReferencePointH;
    [SerializeField] private Rigidbody rb;

    public float distanceL;
    public Vector3 speed;
    public float distanceR;

    [SerializeField] private float minSpeed = 2f;
    public float sumOfDistances;

    private void FixedUpdate()
    {
        distanceL = CompareDistance(ReferencePointL, positionDetector.handLPosition);
        distanceR = CompareDistance(ReferencePointR, positionDetector.handRPosition);
        speed = rb.linearVelocity;

        sumOfDistances = (distanceL + distanceR);

        Vector3 velocity = rb.linearVelocity;

        if (velocity.sqrMagnitude < 0.001f)
            return;

        Vector3 resistance = -velocity.normalized * sumOfDistances * 250f;

        rb.AddForce(resistance, ForceMode.Acceleration);

        if (rb.linearVelocity.magnitude < minSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * minSpeed;
        }
    }

    private float CompareDistance(GameObject referencePoint, Vector3 playerControllerPosition)
    {
        Vector3 referencePosition = referencePoint.transform.position;
        //float distance = Vector3.Distance(referencePosition, playerControllerPosition);
        float distance_x = Mathf.Abs(referencePosition.x - playerControllerPosition.x);
        float distance_y = Mathf.Abs(referencePosition.y - playerControllerPosition.y);
        float distance = distance_x + distance_y;
        return distance;
    }
}
