using UnityEngine;

// Goes on the agent prefab. Moves itself using its brain, like Dot.pde.
// Needs: Rigidbody2D, Animator, SpriteRenderer, a collider, and a child object for groundCheck.
public class Dot : MonoBehaviour
{
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");
    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int IsClimbing = Animator.StringToHash("IsClimbing");
    private static readonly int Jump = Animator.StringToHash("Jump");

    public Brain brain;

    public bool dead = false;
    public bool reachedGoal = false;
    public bool isBest = false;   // true if this dot is the champion from the last generation

    public float fitness = 0;

    public bool finished { get { return dead || reachedGoal; } }

    // movement settings
    public float moveSpeed = 3f;
    public float jumpStrength = 4f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public LayerMask ladderLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;

    private float baseGravity;
    private float elapsed;
    private float startY;
    private float bestY;

    //--------------------------------------------------------------------------------------------------
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        baseGravity = rb.gravityScale;
    }

    
    public void Init(Brain b, bool best)
    {
        brain = b;
        isBest = best;

        if (isBest) sprite.color = new Color(0.5f, 1f, 0.5f);

        startY = bestY = transform.position.y;
    }

   
    private void Update()
    {
        if (finished || brain == null) return;

        elapsed += Time.deltaTime;
        brain.step = (int)(elapsed / Brain.StepDuration);

        if (brain.step >= brain.genes.Length)  
        {
            Die();
            return;
        }

        Move(brain.genes[brain.step]);

        if (transform.position.y > bestY) bestY = transform.position.y;
    }


    private void Move(Gene gene)
    {
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        bool climbing = Physics2D.OverlapCircle(transform.position, 0.3f, ladderLayer);

        rb.linearVelocity = new Vector2(gene.move * moveSpeed, rb.linearVelocity.y);

        if (climbing)
        {
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(gene.move * moveSpeed, gene.climb * moveSpeed);
        }
        else
        {
            rb.gravityScale = baseGravity;

            if (grounded && gene.jump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpStrength);
                anim.SetTrigger(Jump);
            }
        }

        if (gene.move != 0)
            transform.localScale = new Vector3(Mathf.Sign(gene.move), 1, 1);

        anim.SetBool(IsGrounded, grounded);
        anim.SetBool(IsClimbing, climbing);
        anim.SetBool(IsRunning, gene.move != 0);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (finished) return;

        if (collision.gameObject.CompareTag("Objective"))
        {
            reachedGoal = true;
            Freeze();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die();
        }
    }
    public void Die()
    {
        if (finished) return;
        dead = true;
        Freeze();
    }

    private void Freeze()
    {
        sprite.enabled = false;
        rb.simulated = false;
    }
    public void CalculateFitness()
    {
        if (reachedGoal)
        {
            fitness = 1000f + (brain.genes.Length - brain.step) * 10f;
        }
        else
        {
            float climbed = Mathf.Max(0f, bestY - startY);
            fitness = 1f + climbed * climbed;
        }
    }

    // babies have the same brain as their parents
    public Brain GimmeBaby()
    {
        return brain.Clone();
    }
}