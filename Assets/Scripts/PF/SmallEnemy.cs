using UnityEngine;
using AI.SteeringBehaviours;

[RequireComponent(typeof(Rigidbody2D))]
public class SmallEnemy : MonoBehaviour, IAgent
{
    [Header("Movimiento")]
    [SerializeField] private float maxSpeed = 4f;
    [SerializeField] private float maxForce = 10f;

    private Rigidbody2D rb;
    private Transform player;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public float MaxSpeed { get; set; }
    public float MaxForce { get; set; }
    public Vector3 Position { get; set; }
    public Vector3 Velocity { get; set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        MaxSpeed = maxSpeed;
        MaxForce = maxForce;

        Position = transform.position;
        Velocity = Vector3.zero;
    }

    private void FixedUpdate()
    {


        if (player == null)
            return;

        Position = new Vector3(
            rb.position.x,
            rb.position.y,
            0f
        );

        Velocity = rb.linearVelocity;

        Vector3 steering = SteeringBehaviours.Seek(
            this,
            player.position
        );

        Velocity = Vector3.ClampMagnitude(
            Velocity + steering * Time.fixedDeltaTime,
            MaxSpeed
        );

        rb.linearVelocity = new Vector2(
            Velocity.x,
            Velocity.y
        );
        
        if (player.position.x > transform.position.x)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }

    public void Activate(Transform target)
    {
        player = target;

        Velocity = Vector3.zero;
        rb.linearVelocity = Vector2.zero;

        gameObject.SetActive(true);
    }

    public void StopMoving()
    {
        player = null;

        Velocity = Vector3.zero;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    public void Deactivate()
    {
        player = null;

        Velocity = Vector3.zero;
        rb.linearVelocity = Vector2.zero;
    }

}


