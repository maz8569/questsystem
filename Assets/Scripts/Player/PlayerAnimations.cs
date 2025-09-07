using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    [SerializeField] private Vector2EventSO Movement;
    
    private Animator animator;
    private bool isWalking;
    private int idleHash;
    private int walkingHash;

    private void Awake()
    {
        animator = transform.GetChild(0).GetComponent<Animator>();

        idleHash = Animator.StringToHash("Player_Idle");
        walkingHash = Animator.StringToHash("Player_Walk");
    }

    private void OnEnable()
    {
        Movement.OnEventRaised += OnMovement;
    }

    private void OnDisable()
    {
        Movement.OnEventRaised -= OnMovement;
    }

    private void OnMovement(Vector2 directions)
    {
        bool temp = directions.magnitude != 0;
        if (temp != isWalking)
        {
            isWalking = temp;
            animator.Play(isWalking ? walkingHash : idleHash);
        }
    }
}
