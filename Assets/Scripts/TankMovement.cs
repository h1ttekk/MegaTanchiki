using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(TankInput))]
public class TankMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float reverseSpeedMultiplier = 0.6f; 
    public float rotationSpeed = 100f;

    public float acceleration = 3f;
    public float deceleration = 5f;
    public float turnAcceleration = 6f;

    Rigidbody rb;
    TankInput input;

    float currentMove;
    float currentTurn;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<TankInput>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        SmoothInput();
        MoveAndRotate();
    }

    void SmoothInput()
    {
        float speedChange = acceleration;
        if (input.MoveInput == 0f)
        {
            speedChange = deceleration;
        }

        currentMove = Mathf.MoveTowards(currentMove, input.MoveInput, speedChange * Time.fixedDeltaTime);
        currentTurn = Mathf.MoveTowards(currentTurn, input.TurnInput, turnAcceleration * Time.fixedDeltaTime);
    }

    void MoveAndRotate()
    {
        
        float turnAmount = currentTurn * rotationSpeed * Time.fixedDeltaTime;
        Quaternion newRotation = rb.rotation * Quaternion.Euler(0f, turnAmount, 0f);

        
        float speed = moveSpeed;
        if (currentMove < 0f)
        {
            speed = moveSpeed * reverseSpeedMultiplier;
        }

        Vector3 direction = newRotation * Vector3.forward;
        Vector3 newPosition = rb.position + direction * currentMove * speed * Time.fixedDeltaTime;

        rb.MoveRotation(newRotation);
        rb.MovePosition(newPosition);
    }
}