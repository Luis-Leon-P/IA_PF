using System.Collections.Generic;
using UnityEngine;

public class PathFinding : MonoBehaviour
{
    private Grid grid;

    private void Awake()
    {
        grid = GetComponent<Grid>();
        if (grid == null) return;
    }

    public bool TryGetRandomWalkablePosition(out Vector3 position)
    {
        if (grid == null)
        {
            position = Vector3.zero;
            return false;
        }

        return grid.TryGetRandomWalkablePosition(out position);
    }

    public bool TryGetFleeTargetPosition(
    Vector3 enemyPosition,
    Vector3 playerPosition,
    Vector3 fleeDirection,
    float minDistance,
    out Vector3 targetPosition)
    {
        if (grid == null)
        {
            targetPosition = Vector3.zero;
            return false;
        }

        return grid.TryGetFleeTargetPosition(
            enemyPosition,
            playerPosition,
            fleeDirection,
            minDistance,
            out targetPosition
        );
    }

    public List<Node> FindPath(Vector3 startPosition, Vector3 targetPosition)
    {
        List<Node> path = new List<Node>();
        if (grid == null)
            return path;

        Node startNode = grid.ClosestWalkableNode(startPosition);
        Node targetNode = grid.ClosestWalkableNode(targetPosition);
        if (startNode == null || targetNode == null)
        {
            grid.path = path;
            return path;
        }

        grid.ResetPathfindingData();
        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, targetNode);

        List<Node> openSet = new List<Node> { startNode };
        HashSet<Node> closedSet = new HashSet<Node>();

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                Node candidate = openSet[i];
                if (candidate.fCost < currentNode.fCost ||
                    (candidate.fCost == currentNode.fCost && candidate.hCost < currentNode.hCost))
                    currentNode = candidate;
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                path = RetracePath(startNode, targetNode);
                grid.path = path;
                return path;
            }

            foreach (Node neighbour in grid.GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour))
                    continue;

                int newCost = currentNode.gCost + GetDistance(currentNode, neighbour);
                if (newCost >= neighbour.gCost)
                    continue;

                neighbour.gCost = newCost;
                neighbour.hCost = GetDistance(neighbour, targetNode);
                neighbour.parent = currentNode;
                if (!openSet.Contains(neighbour))
                    openSet.Add(neighbour);
            }
        }

        grid.path = path;
        return path;
    }

    private static int GetDistance(Node first, Node second)
    {
        Vector2 firstPosition = new Vector2(first.worldPosition.x, first.worldPosition.y);
        Vector2 secondPosition = new Vector2(second.worldPosition.x, second.worldPosition.y);
        return Mathf.RoundToInt(Vector2.Distance(firstPosition, secondPosition) * 10f);
    }

    private static List<Node> RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();
        Node currentNode = endNode;
        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
            if (currentNode == null)
                return new List<Node>();
        }

        path.Reverse();
        return path;
    }
}
