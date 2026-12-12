using System.Collections.Generic;
using UnityEngine;
using AI.SteeringBehaviours;

public class EnemyFSM : MonoBehaviour, IAgent
{
    private enum EnemyState
    {
        Patrol,
        Spawning,
        Fleeing
    }

    [Header("Referencias")]
    [SerializeField] private PlayerMovement player;
    [SerializeField] private PathFinding pathFinding;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameManager gameManager;

    [Header("Configuracion")]
    [SerializeField] private int enemyHealth = 100;
    [SerializeField, Min(0f)] private float detectionRadius = 10f;
    [SerializeField, Min(0.01f)] private float patrolInterval = 5f;
    [SerializeField, Min(0.01f)] private float pathRefreshInterval = 0.35f;
    [SerializeField, Min(0.01f)] private float waypointReachDistance = 0.25f;

    [Header("Huida")]
    [SerializeField, Min(0.1f)] private float fleeTargetMinDistance = 3f;

    [Header("Movimiento")]
    [SerializeField, Min(0f)] private float maxSpeed = 3f;
    [SerializeField, Min(0f)] private float maxForce = 8f;

    [Header("Invocacion de enemigos")]
    [SerializeField] private MinionPool minionPool;
    [SerializeField, Min(0.01f)] private float spawnInterval = 5f;

    [Header("Estado actual")]
    [SerializeField] private EnemyState currentState = EnemyState.Patrol;

    private float nextSpawnTime;

    public float MaxSpeed { get; set; }
    public float MaxForce { get; set; }
    public Vector3 Position { get; set; }
    public Vector3 Velocity { get; set; }

    private Transform patrolTarget;
    private readonly List<Node> currentPath = new List<Node>();

    private int currentPathIndex;
    private float patrolTimer;
    private float pathTimer;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        MaxSpeed = maxSpeed;
        MaxForce = maxForce;

        Position = transform.position;
        Velocity = Vector3.zero;
    }

    private void Start()
    {
        if (gameManager == null)
            gameManager = FindAnyObjectByType<GameManager>();

        if (player == null)
            player = FindAnyObjectByType<PlayerMovement>();

        if (pathFinding == null)
            pathFinding = FindAnyObjectByType<PathFinding>();

        if (pathFinding == null)
            return;

        SelectPatrolTarget();

        patrolTimer = patrolInterval;
        pathTimer = 0f;
    }

    private void Update()
    {
        if (gameManager != null && gameManager.GameEnded)
            return;

        if (enemyHealth <= 0)
        {
            DefeatBoss();
            return;
        }

        if (player == null)
            return;

        float distanceSquared = PlanarDistanceSquared(
            transform.position,
            player.transform.position
        );

        float detectionRadiusSquared =
            detectionRadius * detectionRadius;

        switch (currentState)
        {
        case EnemyState.Patrol:

            if (distanceSquared <= detectionRadiusSquared)
            {
                if (Time.time >= nextSpawnTime)
                {
                    ChangeState(EnemyState.Spawning);
                }
                else
                {
                    ChangeState(EnemyState.Fleeing);
                }
            }

            break;

            case EnemyState.Spawning:

                // Invocar seis enemigos pequeños.
                if (minionPool != null)
                {
                    minionPool.SpawnMinions(player.transform);
                }
                else
                {
                    Debug.LogError(
                        "No se ha asignado MinionPool en EnemyFSM."
                    );
                }

                // Programar la siguiente invocacion.
                nextSpawnTime = Time.time + spawnInterval;

                // Despues de invocar, comenzar a huir.
                ChangeState(EnemyState.Fleeing);

                break;

            case EnemyState.Fleeing:

                // Si el jugador sale del radio, volver a patrullar.
                if (distanceSquared > detectionRadiusSquared)
                {
                    ChangeState(EnemyState.Patrol);
                }
                // Si pasan cinco segundos, volver a invocar.
                else if (Time.time >= nextSpawnTime)
                {
                    ChangeState(EnemyState.Spawning);
                }

                break;
        }

        // Actualizar el destino de patrullaje.
        if (currentState == EnemyState.Patrol)
        {
            patrolTimer -= Time.deltaTime;

            if (patrolTimer <= 0f)
            {
                SelectPatrolTarget();

                patrolTimer = patrolInterval;
                pathTimer = 0f;
            }
        }
    }

    private void FixedUpdate()
    {
        if (gameManager != null && gameManager.GameEnded)
        {
            StopMovement();
            return;
        }

        Position = rb != null
            ? new Vector3(rb.position.x, rb.position.y, 0f)
            : new Vector3(transform.position.x, transform.position.y, 0f);

        if (rb != null)
        {
            Velocity = new Vector3(
                rb.linearVelocity.x,
                rb.linearVelocity.y,
                0f
            );
        }

        if (player == null || pathFinding == null)
        {
            StopMovement();
            return;
        }

        // No moverse durante la invocacion.
        if (currentState == EnemyState.Spawning)
        {
            StopMovement();
            return;
        }

        pathTimer -= Time.fixedDeltaTime;

        // Actualizar el destino periodicamente.
        if (pathTimer <= 0f)
        {
            Vector3 targetPosition;

            if (currentState == EnemyState.Fleeing)
            {
                Vector3 playerPosition = new Vector3(
                    player.transform.position.x,
                    player.transform.position.y,
                    0f
                );

                // Calcular la direccion de huida.
                Vector3 fleeSteering = SteeringBehaviours.Flee(
                    this,
                    playerPosition
                );

                Vector3 fleeDirection;

                if (fleeSteering.sqrMagnitude > 0.001f)
                {
                    fleeDirection = fleeSteering.normalized;
                }
                else
                {
                    fleeDirection =
                        (Position - playerPosition).normalized;
                }

                // Buscar un destino transitable.
                bool foundTarget =
                    pathFinding.TryGetFleeTargetPosition(
                        Position,
                        playerPosition,
                        fleeDirection,
                        fleeTargetMinDistance,
                        out targetPosition
                    );

                if (!foundTarget)
                {
                    StopMovement();
                    return;
                }
            }
            else
            {
                // Destino de patrullaje.
                if (patrolTarget == null)
                {
                    StopMovement();
                    return;
                }

                targetPosition = patrolTarget.position;
            }

            // Calcular la ruta mediante A*.
            currentPath.Clear();

            currentPath.AddRange(
                pathFinding.FindPath(Position, targetPosition)
            );

            currentPathIndex = 0;
            pathTimer = pathRefreshInterval;
        }

        // Avanzar por los nodos de la ruta.
        while (currentPathIndex < currentPath.Count &&
               PlanarDistanceSquared(
                   Position,
                   currentPath[currentPathIndex].worldPosition
               ) <= waypointReachDistance * waypointReachDistance)
        {
            currentPathIndex++;
        }

        if (currentPathIndex >= currentPath.Count)
        {
            StopMovement();
            return;
        }

        // Seek para seguir la ruta calculada por A*.
        Vector3 steering = SteeringBehaviours.Seek(
            this,
            currentPath[currentPathIndex].worldPosition
        );

        Velocity = Vector3.ClampMagnitude(
            Velocity + steering * Time.fixedDeltaTime,
            MaxSpeed
        );

        ApplyMovement();
    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        currentPath.Clear();
        currentPathIndex = 0;

        pathTimer = 0f;

        if (newState == EnemyState.Patrol)
        {
            SelectPatrolTarget();
            patrolTimer = patrolInterval;
        }
    }

    private void SelectPatrolTarget()
    {
        if (pathFinding == null)
            return;

        if (!pathFinding.TryGetRandomWalkablePosition(
            out Vector3 targetPosition))
        {
            return;
        }

        if (patrolTarget == null)
        {
            patrolTarget =
                new GameObject("Enemy Patrol Target").transform;
        }

        patrolTarget.position = targetPosition;
    }

    private void ApplyMovement()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(
                Velocity.x,
                Velocity.y
            );
        }
        else
        {
            transform.position += Velocity * Time.fixedDeltaTime;
        }
    }

    private void StopMovement()
    {
        Velocity = Vector3.zero;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private void OnDestroy()
    {
        if (patrolTarget != null)
            Destroy(patrolTarget.gameObject);
    }

    private static float PlanarDistanceSquared(
        Vector3 first,
        Vector3 second)
    {
        float deltaX = first.x - second.x;
        float deltaY = first.y - second.y;

        return deltaX * deltaX + deltaY * deltaY;
    }

    public void DefeatBoss()
    {
        if (gameManager != null)
            gameManager.BossDefeated();

        StopMovement();
        gameObject.SetActive(false);
    }
}



