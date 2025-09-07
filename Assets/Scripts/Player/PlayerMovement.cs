using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputReaderSO inputReader;
    [SerializeField] private VoidEventSO togglePlayerMovement;
    [SerializeField] private float movementSpeed;

    private Rigidbody2D rb;
    private bool canMove = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        inputReader.Movement.OnEventRaised += OnMovement;
        togglePlayerMovement.OnEventRaised += OnTogglePlayerMovement;
    }

    private void OnDisable()
    {
        inputReader.Movement.OnEventRaised -= OnMovement;
        togglePlayerMovement.OnEventRaised -= OnTogglePlayerMovement;
    }

    private void OnMovement(Vector2 directions)
    {
        if(canMove) rb.linearVelocity = directions * movementSpeed;
    }

    private void OnTogglePlayerMovement()
    {
        canMove = !canMove;

        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
        }

    }

}
