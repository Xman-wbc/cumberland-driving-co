using UnityEngine;
using TMPro;

public class CarController : MonoBehaviour
{
    public float acceleration = 500f;
    public float maxSpeed = 3f;
    public float maxReverseSpeed = 10f;
    public float turnSpeed = 50f;
    public float brakeForce = 1000f;
    public float friction = 0.5f; 
    public float sideGrip = 0.9f; 

    private Rigidbody rb;
    private bool isReversing = false;
    private float currentSpeed = 0f;

    public TMP_Text speedText;
    public TMP_Text gearText;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 0f;
        gearText.text = "Gear: Drive";
    }

    void FixedUpdate()
    {
      
        bool wPressed = Input.GetKey(KeyCode.W);
        bool sPressed = Input.GetKey(KeyCode.S);
        bool shiftPressed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        float turnInput = Input.GetAxis("Horizontal");
       

       
        float speed = rb.linearVelocity.magnitude * 2;
        speedText.text = "Speed: " + speed.ToString("F1") + " mph";

        if (Input.GetKeyDown(KeyCode.R))
        {
            isReversing = !isReversing;
            Debug.Log(isReversing ? "REVERSE mode" : "FORWARD mode");
            gearText.text = "Gear: " + (isReversing ? "Reverse" : "Drive");
        }

        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
        localVelocity.x *= sideGrip;
        rb.linearVelocity = transform.TransformDirection(localVelocity);

        if (shiftPressed)
        {
            if (!isReversing)
            {
                currentSpeed += acceleration * Time.deltaTime;
                currentSpeed = Mathf.Clamp(currentSpeed, 0f, maxSpeed);
            }
            else
            {
                currentSpeed += acceleration * Time.deltaTime;
                currentSpeed = Mathf.Clamp(currentSpeed, 0f, maxReverseSpeed);
            }
        }

        if (!isReversing)
        {
            if (wPressed)
            {
                rb.linearVelocity = transform.forward * currentSpeed;
            }
            else if (sPressed)
            {
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.deltaTime * 5f);
            }
            else
            {
                rb.linearVelocity = rb.linearVelocity.normalized * currentSpeed;
            }
        }
        else
        {
            if (sPressed)
            {
                rb.linearVelocity = -transform.forward * currentSpeed;
            }
            else if (wPressed)
            {
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.deltaTime * 5f);
            }
            else
            {
                rb.linearVelocity = rb.linearVelocity.normalized * currentSpeed;
            }
        }

        if (!wPressed && !sPressed && !shiftPressed)
        {
            currentSpeed = Mathf.Lerp(currentSpeed, 0f, Time.deltaTime * friction);
        }

        if (rb.linearVelocity.magnitude > 0.1f)
        {
            float direction = Vector3.Dot(rb.linearVelocity, transform.forward) >= 0 ? 1f : -1f;
            transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime * direction);
        }
    }
}
