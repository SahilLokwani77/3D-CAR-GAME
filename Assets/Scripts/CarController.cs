using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    public Rigidbody theRB;

    public float forwardAccel = 8f, reverseAccel = 4f, maxSpeed = 50f, turnStrength = 180, gravityForce = 10f, dragOnGround = 3f;

    public float minSpeedToTurn = 3f;   // forward speed at which steering reaches full strength

    private float speedInput, turnInput;

    private bool grounded;          
    public LayerMask whatIsGround;
    public float groundRayLength = .5f;
    public Transform groundRayPoint;

    // Start is called before the first frame update
    void Start()
    {
        if (theRB == null || groundRayPoint == null)
        {
            Debug.LogError("CarController: assign 'theRB' and 'groundRayPoint' in the Inspector.", this);
            enabled = false;
            return;
        }

        theRB.transform.parent = null;
    }

    // Update is called once per frame
    void Update()
    {
        speedInput = 0f;                  
        if(Input.GetAxis("Vertical") > 0)
        {
            speedInput = Input.GetAxis("Vertical") * forwardAccel * 1000f;
        } else if(Input.GetAxis("Vertical") < 0)
        {
            speedInput = Input.GetAxis("Vertical") * reverseAccel * 1000f;
        }

        turnInput = Input.GetAxis("Horizontal");  

        if (grounded)
        {
            // Steering scales with signed forward speed: no turning while standing still,
            // works while coasting, and is reversed automatically when the car rolls backward.
            float forwardSpeed = Vector3.Dot(theRB.velocity, transform.forward);
            float steerFactor = Mathf.Clamp(forwardSpeed / minSpeedToTurn, -1f, 1f);
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + new Vector3(0f, turnInput * turnStrength * Time.deltaTime * steerFactor, 0f));
        }

        transform.position = theRB.transform.position;   
    }

    private void FixedUpdate()
    {
        grounded = false;      
        RaycastHit hit;

        if(Physics.Raycast(groundRayPoint.position, -transform.up, out hit, groundRayLength, whatIsGround))
        {
            grounded = true;

            transform.rotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation; 
        }

        if (grounded)
        {
            theRB.drag = dragOnGround;      
            if(Mathf.Abs(speedInput) > 0)
            {
                theRB.AddForce(transform.forward * speedInput);
            }

            if (theRB.velocity.magnitude > maxSpeed)
            {
                theRB.velocity = theRB.velocity.normalized * maxSpeed;
            }
        } else
        {
            theRB.drag = 0.1f;               
            theRB.AddForce(Vector3.up * -gravityForce * 100f);
        }
        
    }
}
