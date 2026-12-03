using UnityEngine;
using UnityEngine.UI;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private CapsuleCollider playerCollider;
    [SerializeField] private BoxCollider jumpCollider;
    [SerializeField] private Rigidbody rb;

    [Header("Jump Settings")]
    [SerializeField] private float minJumpForce;
    [SerializeField] private float maxJumpForce;

    [Header("Charge Settings")]
    [SerializeField] private Image chargeBar;
    [SerializeField] private float chargeTime = 1f;
    [SerializeField] private float dischargeTime = 1f;

    private float charge = 0f;
    public bool canJump = false;
    private int jumpCount = 1;
    private bool isPressed = false;
    // Update is called once per frame
    void Update()
    {
        bool triggerValue = OVRInput.Get(OVRInput.Axis1D.SecondaryIndexTrigger) >= 0.25f;

        if (triggerValue && !isPressed)
        {
            isPressed = true;
        }

        if(triggerValue && charge < 1f)
        {
            charge += Time.deltaTime / chargeTime;
            charge = Mathf.Clamp01(charge);
        }

        if(!triggerValue && isPressed)
        {
            isPressed=false;
            if (canJump)
            {
                float finalJumpForce = Mathf.Lerp(minJumpForce, maxJumpForce, charge);

                rb.AddForce(Vector3.up * finalJumpForce, ForceMode.Impulse);

                charge = 0f;
            }
        }
        chargeBar.fillAmount = charge;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jump")){
            canJump = true;
            Debug.Log("wszedl");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Jump"))
        {
            canJump = false;
            Debug.Log("wyszedl");
        }
    }
}
