using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 moveInput;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 10f;
    [SerializeField] int jumpCounter = 0;

    private bool isGrounded;

    private ScoreManager ScoreManager;


    [SerializeField] private ContactFilter2D groundFilter;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        ScoreManager = FindAnyObjectByType<ScoreManager>();
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnJump()
    {
        Jump();
    }

    // Update is called once per frame
    void Update()
    {
        Move();

        FaceOtherWay();
    }

    

    private void Move()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }

    private void Jump()
    {
        if (isGrounded == true)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpCounter = 1;
            ScoreManager.AddScore();
        }
        else
        {
            if (jumpCounter == 1)
            {
                rb.AddForce(Vector2.up * 5, ForceMode2D.Impulse);
                jumpCounter--;
                ScoreManager.AddScore();
            }
        }
        
    }

    private void FixedUpdate()
    {
        isGrounded = rb.IsTouching(groundFilter);
    }

    private void FaceOtherWay()
    {
        if(moveInput.x != 0)
        {
            transform.localScale = new Vector2 (-moveInput.x, transform.localScale.y);
        }
        
    }
}