using System.Collections;
using UnityEngine;

public class SmallEnemyHealth : MonoBehaviour
{
    [Header("Animacion")]
    [SerializeField] private Animator animator;
    [SerializeField] private float deathDuration = 1f;

    [Header("Daño al jugador")]
    [SerializeField] private float damage = 20f;

    private MinionPool pool;
    private SmallEnemy smallEnemy;
    private Collider2D enemyCollider;
    private bool isDead;

    private GameManager gameManager;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        smallEnemy = GetComponent<SmallEnemy>();
        enemyCollider = GetComponent<Collider2D>();

        gameManager = FindAnyObjectByType<GameManager>();
    }

    public void Initialize(MinionPool objectPool)
    {
        pool = objectPool;
    }

    public void TakeHit()
    {
        if (isDead)
            return;

        isDead = true;

        // Reproducir sonido de muerte
        if (gameManager != null)
        gameManager.PlayMinionDeathSound();

        // Desactivar collider antes de la animacion
        if (enemyCollider != null)
            enemyCollider.enabled = false;

        if (smallEnemy != null)
            smallEnemy.StopMoving();

        if (animator != null)
            animator.SetTrigger("Die");

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(deathDuration);

        pool.ReturnToPool(gameObject);
    }

    public void ResetHealth()
    {
        isDead = false;

        if (enemyCollider != null)
            enemyCollider.enabled = true;

        if (animator != null)
        {
            animator.ResetTrigger("Die");
            animator.Play("Move", 0, 0f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Buscar el script del jugador
            PlayerMovement player =
                collision.gameObject.GetComponent<PlayerMovement>();

            if (player != null)
            {
                // Restar 20 puntos de vida
                player.SetHealth(-damage);
            }

            // El enemigo reproduce su animacion de muerte
            TakeHit();
        }
    }
}




