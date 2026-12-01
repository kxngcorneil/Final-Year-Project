
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class newPlayerAI : MonoBehaviour
{
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");
    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int IsClimbing = Animator.StringToHash("IsClimbing");
    private static readonly int Jump = Animator.StringToHash("Jump");
    private static readonly int Win = Animator.StringToHash("Win");
    private static readonly int Death = Animator.StringToHash("Death");

    [Header("AI Elements")]
    public bool aiControlled = false;
    public float aiHorizontal; 
    public float aiVertical;
    public bool aiJump;
    public System.Action<bool> OnFinished;


    public float moveSpeed = 3f;
    public float jumpStrength = 4f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public LayerMask ladderLayer;

    private Rigidbody2D rb;
    private Animator anim;
    public float baseGravity;
    private bool grounded;
    private bool climbing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        baseGravity = rb.gravityScale;
    }

    private void Update()
    {
        grounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        climbing = Physics2D.OverlapCircle(transform.position, 0.3f, ladderLayer);

        float horizontal = aiControlled ? aiHorizontal : Input.GetAxis("Horizontal");
        float vertical = aiControlled ? aiVertical : Input.GetAxis("Vertical");
        bool jumpPressed = aiControlled ? aiJump : Input.GetButtonDown("Jump");

        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);

        if (climbing)
        {
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(horizontal * moveSpeed, vertical * moveSpeed);
        }
        else
        {
            rb.gravityScale = baseGravity;

            if (grounded && jumpPressed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpStrength);
                anim.SetTrigger(Jump);
            }
        }

        if (horizontal != 0)
            transform.localScale = new Vector3(Mathf.Sign(horizontal), 1, 1);

        anim.SetBool(IsGrounded, grounded);
        anim.SetBool(IsClimbing, climbing);
        anim.SetBool(IsRunning, Mathf.Abs(horizontal) > 0.01f);
    }


 private void OnCollisionEnter2D(Collision2D collision)
{
    bool reachedObjective = collision.gameObject.CompareTag("Objective");
    bool hitObstacle      = collision.gameObject.CompareTag("Obstacle");
    if (!reachedObjective && !hitObstacle) return;   // ignore floors, walls, ladders

    enabled = false;

    if (aiControlled)
    {
        rb.linearVelocity = Vector2.zero;
        OnFinished?.Invoke(reachedObjective);
        return;
    }

    if (reachedObjective) GameManager.Instance.LevelComplete();
    else                  GameManager.Instance.LevelFailed();
}
}
