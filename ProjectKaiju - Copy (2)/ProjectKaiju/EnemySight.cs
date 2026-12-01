using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using UnityEngine;

namespace ProjectKaiju
{
    public class EnemySight : MonoBehaviour
    {
        [Header("Detection")]
        public Transform player;
        public float sightRange = 8f;
        public float fieldOfView = 90f;
        public float loseSightTime = 3f;

        [Header("State")]
        public bool canSeePlayer;
        public bool isChasing;

        private float lastSeenTimer;

        private void Update()
        {
            DetectPlayer();

            if (canSeePlayer)
            {
                isChasing = true;
                lastSeenTimer = loseSightTime;

                ChasePlayer();
            }
            else if (isChasing)
            {
                lastSeenTimer -= Time.deltaTime;

                if (lastSeenTimer <= 0)
                {
                    isChasing = false;
                    ReturnToPatrol();
                }
            }
        }

        private void DetectPlayer()
        {
            canSeePlayer = false;

            Vector2 directionToPlayer =
                (player.position -
                transform.position).normalized;

            float distance =
                Vector2.Distance(transform.position,
                player.position);

            if (distance > sightRange)
                return;

            float angle =
                Vector2.Angle(transform.up,
                firectionToPlayer);

            if (angle > fieldOfView / 2)
                return;

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                directionToPlayer,
                sightRange);

            if (hit.collider != null &&
                hit.collider.CompareTag("Player"))
            {
                canSeePlayer = true;
            }
        }

        private void ChasePlayer()
        {
            float moveSpeed = 3f;

            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime);

            Vector2 lookDirection =
                (player.position -
                transform.position).normalized;

            transform.up = lookDirection;
        }

        private void ReturnToPatrol()
        {
            Debug.Log("Player lost. Returning to patrol.");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.Yellow;
            Gizmos.DrawWireSphere(transform.position,
                sightRange);

            Vector3 leftBoundary =
                Quaternion.Euler(0, 0, fieldOfView / 2)

                transform.up;

            Vector3 rightBoundary = 
                Quaternion.Euler(0, 0, -fieldOfView / 2)

                transform.up;

            Gizmos.color = Color.Red;

            Gizmos.DrawLine(
                transform.position,
                transform.position + leftBoundary *
                sightRange);
        }
    }
}