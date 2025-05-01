using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    InputAction moveAction;
    InputAction jumpAction;
    [SerializeField] float horizontalMovementMultiplier = 1f;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    bool isGrounded = false;
    [SerializeField] float jumpForceAmount = 1f;
    [SerializeField] Transform groundCheck;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movementValue = moveAction.ReadValue<Vector2>();
        transform.position = transform.position + new Vector3(movementValue.x, 0f, 0f) * horizontalMovementMultiplier * Time.deltaTime;
        
        if(jumpAction.IsPressed() && isGrounded)
        {
            Vector2 jumpValue = Vector2.up * jumpForceAmount;
            rb.AddForce(jumpValue, ForceMode2D.Impulse);
        }

        if (movementValue.x < 0f)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        Collider2D hit = Physics2D.OverlapCircle(groundCheck.position, 0.2f, LayerMask.GetMask("Ground"));
        if (hit)
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

}
