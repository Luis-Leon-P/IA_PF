using UnityEngine;

namespace AI.SteeringBehaviours
{
    public static class SteeringBehaviours
    {
        public static Vector3 Seek(IAgent agent, Vector3 target)
        {
            Vector3 desired = (target - agent.Position).normalized * agent.MaxSpeed;
            Vector3 steer = Vector3.ClampMagnitude(desired - agent.Velocity, agent.MaxForce);
            return steer;
        }

        public static Vector3 Flee(IAgent agent, Vector3 target)
        {
            Vector3 desired = (agent.Position - target).normalized * agent.MaxSpeed;
            Vector3 steer = Vector3.ClampMagnitude(desired - agent.Velocity, agent.MaxForce);
            return steer;
        }

        public static Vector3 Arrive(IAgent agent, Vector3 target, float arriveRadius)
        {
            Vector3 desired = (target - agent.Position).normalized * agent.MaxSpeed;

            if(Vector3.Distance(agent.Position, target) < arriveRadius)
            {
                desired *= Vector3.Distance(agent.Position, target) / arriveRadius;
            }
            Vector3 steer = Vector3.ClampMagnitude(desired - agent.Velocity, agent.MaxForce);
            return steer;
        }
        public static Vector3 Wander(IAgent agent, float circleDistance, float circleRadius, ref float wanderAngle, float angleChangeDegrees)
        {
            Vector3 circleCenter = agent.Velocity.normalized * circleDistance;
            Vector3 displacement = Vector3.forward * circleRadius;
            displacement = SetAngle(displacement, wanderAngle);
            float angleChangeRadians = angleChangeDegrees * Mathf.Deg2Rad;
            wanderAngle += Random.Range(-angleChangeRadians, angleChangeRadians);
            
            Vector3 desired = circleCenter + displacement;
            Vector3 steer = Vector3.ClampMagnitude(desired - agent.Velocity, agent.MaxForce);
            return steer;
        }
        private static Vector3 SetAngle(Vector3 displacement, float angleRad)
        {
            float length = displacement.magnitude;
            return new Vector3(Mathf.Cos(angleRad), 0, Mathf.Sin(angleRad) * length);
        }

        public static Vector3 ObstacleAvoidance(IAgent agent, Transform[] obstacles, float aheadDistance, float obstacleRadius, float maxAvoidForce)
        {
            Vector3 velocityNormalized = agent.Velocity.normalized;

            Vector3 ahead = agent.Position + velocityNormalized * aheadDistance;
            Vector3 ahead2 = agent.Position + velocityNormalized * (aheadDistance * 0.5f);

            Transform mostThreatening = FindMostThreateningObstacle(agent, obstacles, ahead, ahead2, obstacleRadius);
            Vector3 avoidance = Vector3.zero;
            if(mostThreatening)
            {
                avoidance = ahead - mostThreatening.position;
                avoidance.Normalize();
                avoidance *= maxAvoidForce;
            }
            return avoidance;
        }

        private static Transform FindMostThreateningObstacle(IAgent agent, Transform[] obstacles, Vector3 ahead, Vector3 ahead2, float obstacleRadius)
        {
            Transform mostThreatening = null;
            for(int i = 0; i < obstacles.Length; i++)
            {
                Transform obstacle = obstacles[i];
                if (!obstacle) continue;
                bool collision = Vector3.Distance(ahead, obstacle.position) < obstacleRadius || 
                                 Vector3.Distance(ahead2, obstacle.position) < obstacleRadius;
                
                if (collision && (mostThreatening == null || 
                    Vector3.Distance(agent.Position, obstacle.position) < 
                    Vector3.Distance(agent.Position, mostThreatening.position)))
                {
                    mostThreatening = obstacle;
                }
            }
            return mostThreatening;
        }
        public static Vector3 FollowPath(IAgent agent, Transform[] pathNodes, ref int currentIndex, float nodeRadius, float weight)
        {
            if(pathNodes == null || pathNodes.Length == 0) return Vector3.zero;
            Transform target = pathNodes[currentIndex];
            if(Vector3.Distance(agent.Position, target.position) < nodeRadius)
            {
                currentIndex++;
                if(currentIndex >= pathNodes.Length) currentIndex = 0;
            }
            return Seek(agent, target.position) * weight;
        }
        public static Vector3 Pursue(IAgent agent, IAgent target)
        {
            Vector3 toTarget = target.Position - agent.Position;
            float distance = toTarget.magnitude;
            float speed = agent.MaxSpeed;
            float predictionTime = distance / speed;

            Vector3 futurePosition = target.Position + target.Velocity * predictionTime;
            return Seek(agent, futurePosition);
        }


        public static Vector3 Cohesion(IAgent boid, IAgent[] neighbours, float cohesionRadius)
        {
            Vector3 center = Vector3.zero;
            int count = 0;
            int neighborCount = neighbours.Length;

            for (int i = 0; i < neighborCount; i++)
            {
                IAgent neighbour = neighbours[i];
                float distance = Vector3.Distance(neighbour.Position, boid.Position);
                if (distance < cohesionRadius && distance > Mathf.Epsilon)
                {
                    center += neighbour.Position;
                    count++;
                } 
            }
            if (count == 0) return Vector3.zero;
                center /= count;
                return Seek(boid, center);
        }
        public static Vector3 Separation(IAgent boid, IAgent[] neighbours, float separationRadius)
        {
            Vector3 steer = Vector3.zero;
            int count = 0;
            int neighbourCount = neighbours.Length;
            float sqrRadius = separationRadius * separationRadius;

            for (int i = 0; i < neighbourCount; i++)
            {
                IAgent neighbour = neighbours[i];
                Vector3 offset = boid.Position - neighbour.Position;

                float sqrDistance = offset.sqrMagnitude;
                if (sqrDistance < sqrRadius && sqrDistance > Mathf.Epsilon)
                {
                    float distance = Mathf.Sqrt(sqrDistance);
                    Vector3 direction = offset / distance;
                    steer += direction / Mathf.Max(distance, Mathf.Epsilon);
                    count++;
                }
            }
            if (count > 0)
            {
                steer = steer.normalized * boid.MaxSpeed;
            }
            return steer;
        }
        public static Vector3 Alignment(IAgent boid, IAgent[] neighbours, float alignmentRadius)
        {
            Vector3 averageVelocity = Vector3.zero;
            int count = 0;
            int neighbourCount = neighbours.Length;
            float sqrRadius = alignmentRadius * alignmentRadius;

            for (int i = 0; i < neighbourCount; i++)
            {
                IAgent neighbour = neighbours[i];
                float sqrDistance = (boid.Position - neighbour.Position).sqrMagnitude;
                if (sqrDistance < sqrRadius && sqrDistance > Mathf.Epsilon)
                {
                    averageVelocity += neighbour.Velocity;
                    count++;
                }
            }
            if (count == 0) return Vector3.zero;
            averageVelocity /= count;
            return averageVelocity.normalized * boid.MaxSpeed - boid.Velocity;
        }
    }
}