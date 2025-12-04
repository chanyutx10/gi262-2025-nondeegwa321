using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StealthGame
{
    public class WaypointPatrol : MonoBehaviour
    {
        public float moveSpeed = 1.0f;
        public Transform[] waypoints;

        public Transform player1;        // ผู้เล่น 1
        public Transform player2;        // ผู้เล่น 2

        public float detectDistance = 4f;   // ระยะเริ่มไล่
        public float loseDistance = 7f;     // ระยะหยุดไล่

        private Rigidbody m_RigidBody;
        private int m_CurrentWaypointIndex;

        private enum State { Patrol, Chase, Return }
        private State currentState = State.Patrol;

        private Vector3 returnPoint;
        private Transform targetPlayer;      // ผู้เล่นที่กำลังไล่ตอนนี้

        void Start()
        {
            m_RigidBody = GetComponent<Rigidbody>();
            returnPoint = waypoints[0].position;
        }

        void FixedUpdate()
        {
            // เลือกผู้เล่นที่ใกล้ที่สุดทุกเฟรม
            targetPlayer = GetNearestPlayer();

            float distanceToTarget = Vector3.Distance(m_RigidBody.position, targetPlayer.position);

            switch (currentState)
            {
                case State.Patrol:
                    Patrol(distanceToTarget);
                    break;

                case State.Chase:
                    Chase(distanceToTarget);
                    break;

                case State.Return:
                    ReturnToWaypoint();
                    break;
            }
        }

       
        Transform GetNearestPlayer()
        {
            float dist1 = Vector3.Distance(m_RigidBody.position, player1.position);
            float dist2 = Vector3.Distance(m_RigidBody.position, player2.position);

            return (dist1 < dist2) ? player1 : player2;
        }
        

        void Patrol(float distanceToPlayer)
        {
            if (distanceToPlayer <= detectDistance)
            {
                currentState = State.Chase;
                return;
            }

            Transform currentWaypoint = waypoints[m_CurrentWaypointIndex];
            Vector3 currentToTarget = currentWaypoint.position - m_RigidBody.position;

            if (currentToTarget.magnitude < 0.1f)
            {
                returnPoint = currentWaypoint.position;
                m_CurrentWaypointIndex = (m_CurrentWaypointIndex + 1) % waypoints.Length;
            }

            MoveTowards(currentToTarget);
        }

        void Chase(float distanceToPlayer)
        {
            if (distanceToPlayer > loseDistance)
            {
                currentState = State.Return;
                return;
            }

            Vector3 chaseDirection = targetPlayer.position - m_RigidBody.position;
            MoveTowards(chaseDirection);
        }

        void ReturnToWaypoint()
        {
            Vector3 returnDir = returnPoint - m_RigidBody.position;

            if (returnDir.magnitude < 0.1f)
            {
                currentState = State.Patrol;
                return;
            }

            MoveTowards(returnDir);
        }

        void MoveTowards(Vector3 direction)
        {
            Quaternion forwardRotation = Quaternion.LookRotation(direction);
            m_RigidBody.MoveRotation(forwardRotation);

            m_RigidBody.MovePosition(
                m_RigidBody.position + direction.normalized * moveSpeed * Time.deltaTime
            );
        }
    }
}
