
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public Animator animator;
    private Vector2 movement;

    public float Health, MaxHealth;

    [SerializeField] private HealthUI healthBar;
    [SerializeField] private GameManager gameManager;

    private bool isGameOver;

    void Start()
    {
        // Inicializar la vida del jugador
        Health = MaxHealth;

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(MaxHealth);
            healthBar.SetHealth(Health);
        }

        if (gameManager == null)
            gameManager = FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        if (isGameOver)
            return;

        // Nuevo Input System
        movement = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
                movement.x = -1;

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
                movement.x = 1;

            if (Keyboard.current.sKey.isPressed ||
                Keyboard.current.downArrowKey.isPressed)
                movement.y = -1;

            if (Keyboard.current.wKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed)
                movement.y = 1;
        }

        if (movement != Vector2.zero)
        {
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving", false);
        }
    }

    private void FixedUpdate()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (isGameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement.normalized * moveSpeed;
    }

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);
        healthBar.SetHealth(Health);

        if (Health <= 0)
        {
            if (!isGameOver)
            {
                isGameOver = true;

                if (gameManager != null)
                    gameManager.PlayerDefeated();
            }

            return;
        }
    }
}


