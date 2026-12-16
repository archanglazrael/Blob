using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(BoxCollider2D))]

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    //stats for movement
    private float horizontal;
    [Header("Movement Stats")]
    [SerializeField] public float aerialSpeed = 15f;
    [SerializeField] public float topGroundSpeed = 15f;
    [SerializeField] public float groundAcceleration = 29f;
    [SerializeField] public float jumpingPower = 16f;
    [SerializeField] private int jumpCount = 2;
    //[SerializeField] private bool canDoubleJump;
    //[SerializeField] private float jumpDelay = 2;
    private bool isFacingRight = false;
    private int currentJumpCount;
    //if you delete this, everything breaks. trust me, dont delete it
    public float final_placeholder_real;

    //stats for the Dash
    [Header("Dash Stats")]
    [SerializeField] private float dashPower;
    [SerializeField] private float dashingTime;
    [SerializeField] private float dashingCooldown;
    //[SerializeField] public int dashCharges = 1;
    private Animator _animator;
    private bool canDash = true;
    private bool isDashing = false;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    [Header("Ground Check")]
    [SerializeField] private Vector2 groundCheckOffset;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private LayerMask groundLayer;

    //wall check stuffs
    [Header("Wall Check")]
    [SerializeField] private Vector2 wallCheckOffset1;
    [SerializeField] private float wallCheckRadius1;

    private bool CanJump => currentJumpCount > 0;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _animator.SetBool("IsGrounded", true);
        currentJumpCount = jumpCount;

    }

    // Update is called once per frame
    void Update()
    {
        //ground check
        if (IsGrounded())
        {
            //Debug.Log("great oogily boogily");
            currentJumpCount = jumpCount;
            _animator.SetBool("IsGrounded", true);
            _animator.SetBool("IsInAir", false);
            _animator.SetFloat("YVelocity", 0f);
        }
        else if (IsOnWall())
        {
            currentJumpCount = jumpCount;
            _animator.SetBool("IsGrounded", false);
            _animator.SetBool("IsInAir", true);
            _animator.SetFloat("YVelocity", 0f);
        }

        if (!IsGrounded() && !IsOnWall())
        {
            _animator.SetBool("IsGrounded", false);
            _animator.SetBool("IsInAir", true);
        }

        if (rb.linearVelocityY < 0.01f)
        {
            Fall();
        }
        else if (Mathf.Abs(rb.linearVelocityY) < 0.00001f)
        {
            _animator.SetFloat("YVelocity", 0f);
            
        }
        else if (rb.linearVelocityY > 0.01f)
        {
            Jump();
        }

            Flip();
    }

   

    public void Move(InputAction.CallbackContext ctx)
    {
        horizontal = ctx.ReadValue<Vector2>().x;

    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (!ctx.started)
            return;

        //ground jump
        if (IsGrounded() && !isDashing && CanJump)
        {
            rb.linearVelocityY = jumpingPower;
            _animator.SetBool("IsInAir", true);
            _animator.SetBool("IsGrounded", false);
            Jump();
            
        }
        //wall jump
        else if (IsOnWall() && !isDashing && CanJump)
        {
            rb.linearVelocityY = jumpingPower;
            _animator.SetBool("IsGrounded", false);
            _animator.SetBool("IsInAir", true);
        }
        //double jump
        else if ((!IsGrounded() && !IsOnWall()) && !isDashing && CanJump)
        {
            currentJumpCount--;
            //Debug.Log("-jump");
            rb.linearVelocityY = jumpingPower;
            _animator.SetBool("IsInAir", true);
        }
    }

    public void Dash(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        //dash
        if (canDash && !isDashing)
        {

            StartCoroutine(Dash());
        }
    }

    //flips sprite
    private float getDirection()
    {
        return sprite.flipX ? 1f : -1f;
    }

    private void Jump()
    {
        
          _animator.SetFloat("YVelocity", 1);
          
        
    }
    private void Fall()
    {
        
          _animator.SetFloat("YVelocity", -1);
          
        
    }

    //dash coroutine
    private IEnumerator Dash()
    {
        bool airDash = !IsGrounded();

        canDash = false;
        isDashing = true;
        if (IsGrounded())
            _animator.SetBool("IsDashing", true);
        else
        {
            _animator.SetBool("IsInAir", true);
            _animator.SetBool("IsDashing", true);
            _animator.SetBool("IsGrounded", false);
        }
        //dashCharges--;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        float dashDirection = getDirection();
        rb.linearVelocity = new Vector2(-dashDirection * dashPower, 0f);
        Debug.Log("i dashed");
        yield return new WaitForSeconds(dashingTime);
        rb.gravityScale = originalGravity;
        isDashing = false;
        if (IsGrounded())
            _animator.SetBool("IsDashing", false);
        else
        {
            _animator.SetBool("IsInAir", false);
            _animator.SetBool("IsDashing", false);
            _animator.SetBool("IsGrounded", true);
        }

        yield return new WaitForSeconds(dashingCooldown);
        while (!canDash)
        {
            if (IsGrounded() || IsOnWall())
                canDash = true;

            yield return null;
        }

    }

    //controls the movement
    private void FixedUpdate()
    {
        //when on ground, you are accelerated by groundAcceleration up to a max speed of topGroundSpeed
        if (isDashing) return;
        rb.AddForceX(horizontal * (IsGrounded() ? groundAcceleration : final_placeholder_real));


        if (IsGrounded())
        {
            rb.linearVelocityX = Mathf.Clamp(rb.linearVelocityX, -topGroundSpeed, topGroundSpeed);


        }
        //when in air, this sets your velocity to the max value instantly with no friction
        else
        {
            rb.linearVelocityX = horizontal * aerialSpeed;
        }

    }

    //ground check bool
    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(transform.position + (Vector3)groundCheckOffset, groundCheckRadius, groundLayer);

    }


    //wall check bool
    public bool IsOnWall()
    {
        if (Physics2D.OverlapCircle(transform.position + (Vector3)wallCheckOffset1, wallCheckRadius1, groundLayer) || Physics2D.OverlapCircle(transform.position - (Vector3)wallCheckOffset1, wallCheckRadius1, groundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }

    }

    //flips left and right
    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            sprite.flipX = !isFacingRight;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position + (Vector3)groundCheckOffset, groundCheckRadius);
        Gizmos.DrawWireSphere(transform.position + (Vector3)wallCheckOffset1, wallCheckRadius1);
        Gizmos.DrawWireSphere(transform.position - (Vector3)wallCheckOffset1, wallCheckRadius1);
        //Gizmos.DrawLine(transform.position, transform.position * getDirection());

    }
}