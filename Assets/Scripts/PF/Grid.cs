using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Grid : MonoBehaviour
{
    [SerializeField] private UnityEngine.Grid tilemapGrid;
    [SerializeField] private Tilemap walkableTilemap;
    [SerializeField] private Tilemap obstacleTilemap;
    [SerializeField] private LayerMask unwalkableMask = -1;
    [SerializeField, Min(0f)] private float obstacleCheckRadius = 0.3f;

    private Node[,] grid;
    [System.NonSerialized] public List<Node> path;

    private BoundsInt cellBounds;
    private int gridSizeX;
    private int gridSizeY;
    private Vector3 cellWorldSize;

    private void Awake()
    {
        if (tilemapGrid == null)
            tilemapGrid = GetComponent<UnityEngine.Grid>();

        if (tilemapGrid == null || walkableTilemap == null)
        {
            return;
        }

        cellBounds = walkableTilemap.cellBounds;
        gridSizeX = cellBounds.size.x;
        gridSizeY = cellBounds.size.y;
        cellWorldSize = tilemapGrid.cellSize;

        if (gridSizeX == 0 || gridSizeY == 0)
        {
            return;
        }

        CreateGrid();
    }

    private void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector3Int cell = new Vector3Int(cellBounds.xMin + x, cellBounds.yMin + y, cellBounds.zMin);
                Vector3 worldPosition = walkableTilemap.GetCellCenterWorld(cell);
                bool walkable = walkableTilemap.HasTile(cell) &&
                                (obstacleTilemap == null || !obstacleTilemap.HasTile(cell)) &&
                                !HasStaticObstacle(worldPosition);

                grid[x, y] = new Node(walkable, worldPosition, x, y);
            }
        }
    }

    private bool HasStaticObstacle(Vector3 worldPosition)
    {
        if (unwalkableMask.value == 0)
            return false;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(worldPosition, obstacleCheckRadius, unwalkableMask);
        foreach (Collider2D obstacle in colliders)
        {
            if (obstacle != null && !obstacle.isTrigger && obstacle.attachedRigidbody == null)
                return true;
        }

        return false;
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                    continue;

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX < 0 || checkX >= gridSizeX || checkY < 0 || checkY >= gridSizeY)
                    continue;

                if (x != 0 && y != 0 &&
                    (!grid[node.gridX + x, node.gridY].walkable ||
                     !grid[node.gridX, node.gridY + y].walkable))
                    continue;

                neighbours.Add(grid[checkX, checkY]);
            }
        }

        return neighbours;
    }

    public Node NodeFromWorldPoint(Vector3 worldPosition)
    {
        if (grid == null)
            return null;

        Vector3Int cell = tilemapGrid.WorldToCell(worldPosition);
        int x = Mathf.Clamp(cell.x - cellBounds.xMin, 0, gridSizeX - 1);
        int y = Mathf.Clamp(cell.y - cellBounds.yMin, 0, gridSizeY - 1);
        return grid[x, y];
    }

    public Node ClosestWalkableNode(Vector3 worldPosition)
    {
        if (grid == null)
            return null;

        Node closestNode = null;
        float closestDistanceSquared = float.MaxValue;

        foreach (Node node in grid)
        {
            if (!node.walkable)
                continue;

            float distanceSquared = (node.worldPosition - worldPosition).sqrMagnitude;
            if (distanceSquared < closestDistanceSquared)
            {
                closestNode = node;
                closestDistanceSquared = distanceSquared;
            }
        }

        return closestNode;
    }

    public void ResetPathfindingData()
    {
        if (grid == null)
            return;

        foreach (Node node in grid)
        {
            node.gCost = int.MaxValue;
            node.hCost = 0;
            node.parent = null;
        }
    }

    public bool TryGetRandomWalkablePosition(out Vector3 position)
    {
        List<Node> walkableNodes = new List<Node>();
        if (grid != null)
        {
            foreach (Node node in grid)
            {
                if (node.walkable)
                    walkableNodes.Add(node);
            }
        }

        if (walkableNodes.Count == 0)
        {
            position = Vector3.zero;
            return false;
        }

        position = walkableNodes[Random.Range(0, walkableNodes.Count)].worldPosition;
        return true;
    }


    public bool TryGetFleeTargetPosition(
        Vector3 enemyPosition,
        Vector3 playerPosition,
        Vector3 fleeDirection,
        float minDistance,
        out Vector3 targetPosition)
    {
        targetPosition = Vector3.zero;

        if (grid == null)
            return false;

        Node startNode = ClosestWalkableNode(enemyPosition);

        if (startNode == null)
            return false;

        Queue<Node> queue = new Queue<Node>();
        HashSet<Node> visited = new HashSet<Node>();

        queue.Enqueue(startNode);
        visited.Add(startNode);

        Node bestForwardNode = null;
        Node bestSideNode = null;

        float bestForwardScore = float.MinValue;
        float bestSideScore = float.MinValue;

        float maxDistance = minDistance * 2.5f;

        fleeDirection.z = 0f;
        fleeDirection.Normalize();

        float currentPlayerDistance =
            Vector3.Distance(enemyPosition, playerPosition);

        while (queue.Count > 0)
        {
            Node currentNode = queue.Dequeue();

            Vector3 direction = currentNode.worldPosition - enemyPosition;
            float distance = direction.magnitude;

            if (distance >= minDistance && distance <= maxDistance)
            {
                direction.Normalize();

                float alignment = Vector3.Dot(direction, fleeDirection);

                float distanceFromPlayer = Vector3.Distance(
                    currentNode.worldPosition,
                    playerPosition
                );

                // Evitar destinos que acerquen al enemigo al jugador.
                if (distanceFromPlayer > currentPlayerDistance)
                {
                    // Primera opción: escapar directamente.
                    if (alignment >= 0.5f)
                    {
                        float score = alignment * 10f + distance;

                        if (score > bestForwardScore)
                        {
                            bestForwardScore = score;
                            bestForwardNode = currentNode;
                        }
                    }
                    // Segunda opción: escapar lateralmente.
                    else if (alignment >= -0.1f)
                    {
                        float score = distanceFromPlayer + distance * 0.5f;

                        if (score > bestSideScore)
                        {
                            bestSideScore = score;
                            bestSideNode = currentNode;
                        }
                    }
                }
            }

            foreach (Node neighbour in GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || visited.Contains(neighbour))
                    continue;

                visited.Add(neighbour);
                queue.Enqueue(neighbour);
            }
        }

        // Priorizar siempre la huida directa.
        Node bestNode = bestForwardNode != null
            ? bestForwardNode
            : bestSideNode;

        if (bestNode == null)
            return false;

        targetPosition = bestNode.worldPosition;
        return true;
    }


    private void OnDrawGizmos()
    {
        if (grid == null)
            return;

        foreach (Node node in grid)
        {
            Gizmos.color = node.walkable ? Color.white : Color.red;
            if (path != null && path.Contains(node))
                Gizmos.color = Color.black;

            Gizmos.DrawCube(
                node.worldPosition,
                new Vector3(cellWorldSize.x * 0.9f, cellWorldSize.y * 0.9f, 0.1f));
        }
    }
}