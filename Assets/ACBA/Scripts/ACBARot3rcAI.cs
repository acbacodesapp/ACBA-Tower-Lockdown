using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

namespace ACBA
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class ACBARot3rcAI : MonoBehaviour
    {
        public enum State { Patrol, Investigate, Chase, Search, Stunned }

        [Header("Detection")]
        public Transform[] patrolPoints;
        public float sightDistance = 19f;
        [Range(20f, 180f)] public float sightAngle = 105f;
        public float hearingDistance = 13f;
        public float searchDuration = 9f;
        public float captureDistance = 1.5f;
        public LayerMask visionMask = ~0;
        public bool detectCrouchedPlayer = true;
        public float crouchedSightMultiplier = 0.65f;

        [Header("Movement")]
        public float patrolSpeed = 2.0f;
        public float chaseSpeed = 4.8f;
        public float investigateSpeed = 3.2f;
        public float searchSpeed = 2.7f;

        [Header("Hiding search")]
        public float hidingSearchRadius = 2.2f;
        public float hidingSearchInterval = 0.5f;

        [Header("Stun")]
        public float stunSeconds = 10f;

        public State CurrentState { get; private set; } = State.Patrol;
        NavMeshAgent agent;
        Transform player;
        Vector3 lastKnownPosition;
        float searchTimer;
        float hidingTimer;
        int patrolIndex = -1;
        bool stunned;
        readonly List<ACBAHidingSpot> previouslyCheckedSpots = new List<ACBAHidingSpot>();

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        void Start()
        {
            FindPlayer();
            if (agent) agent.speed = patrolSpeed;
            GoToNextPatrol();
        }

        void Update()
        {
            if (!agent || stunned) return;
            if (!player) FindPlayer();
            if (!player) { Patrol(); return; }

            bool seesPlayer = CanSeePlayer();
            if (seesPlayer)
            {
                lastKnownPosition = player.position;
                CurrentState = State.Chase;
            }

            switch (CurrentState)
            {
                case State.Chase:
                    agent.speed = chaseSpeed;
                    if (seesPlayer)
                    {
                        lastKnownPosition = player.position;
                        agent.isStopped = false;
                        agent.SetDestination(player.position);
                        TryOpenDoorAhead();
                    }
                    else
                    {
                        CurrentState = State.Search;
                        searchTimer = searchDuration;
                        agent.speed = searchSpeed;
                        agent.SetDestination(lastKnownPosition);
                    }
                    if (Vector3.Distance(transform.position, player.position) <= captureDistance)
                        CapturePlayer();
                    break;

                case State.Investigate:
                    agent.speed = investigateSpeed;
                    agent.isStopped = false;
                    agent.SetDestination(lastKnownPosition);
                    TryOpenDoorAhead();
                    if (!agent.pathPending && agent.remainingDistance < 1.1f)
                    {
                        CurrentState = State.Search;
                        searchTimer = searchDuration;
                    }
                    break;

                case State.Search:
                    agent.speed = searchSpeed;
                    searchTimer -= Time.deltaTime;
                    hidingTimer -= Time.deltaTime;
                    if (hidingTimer <= 0f)
                    {
                        SearchHidingPlaces();
                        hidingTimer = hidingSearchInterval;
                    }
                    if (!agent.pathPending && agent.remainingDistance < 1f && searchTimer > 0f)
                        SearchNearby();
                    if (searchTimer <= 0f)
                    {
                        CurrentState = State.Patrol;
                        GoToNextPatrol();
                    }
                    break;

                default:
                    Patrol();
                    break;
            }
        }

        void FindPlayer()
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found) player = found.transform;
        }

        bool CanSeePlayer()
        {
            if (!player) return false;
            Vector3 eye = transform.position + Vector3.up * 1.55f;
            Vector3 target = player.position + Vector3.up;
            Vector3 direction = target - eye;
            float effectiveDistance = sightDistance;
            ACBAPlayerController playerController = player.GetComponent<ACBAPlayerController>();
            if (detectCrouchedPlayer && playerController && playerController.IsCrouching)
                effectiveDistance *= crouchedSightMultiplier;

            if (direction.magnitude > effectiveDistance || Vector3.Angle(transform.forward, direction) > sightAngle * 0.5f)
                return false;

            RaycastHit hit;
            if (Physics.Raycast(eye, direction.normalized, out hit, effectiveDistance, visionMask, QueryTriggerInteraction.Ignore))
                return hit.transform == player || hit.transform.IsChildOf(player);
            return false;
        }

        void Patrol()
        {
            CurrentState = State.Patrol;
            if (!agent) return;
            agent.speed = patrolSpeed;
            if (patrolPoints == null || patrolPoints.Length == 0) return;
            if (!agent.pathPending && (!agent.hasPath || agent.remainingDistance < 0.8f))
                GoToNextPatrol();
        }

        void GoToNextPatrol()
        {
            if (!agent || patrolPoints == null || patrolPoints.Length == 0) return;
            for (int attempts = 0; attempts < patrolPoints.Length; attempts++)
            {
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                if (patrolPoints[patrolIndex])
                {
                    agent.isStopped = false;
                    agent.SetDestination(patrolPoints[patrolIndex].position);
                    return;
                }
            }
        }

        void TryOpenDoorAhead()
        {
            Vector3 direction = agent.desiredVelocity.sqrMagnitude > 0.05f ? agent.desiredVelocity.normalized : transform.forward;
            Vector3 origin = transform.position + Vector3.up;
            RaycastHit hit;
            if (Physics.SphereCast(origin, 0.35f, direction, out hit, 1.4f))
            {
                ACBADoor door = hit.collider.GetComponentInParent<ACBADoor>();
                if (door && !door.locked && !door.broken) door.ForceOpen();
                else if (door && door.canBeBroken && !door.broken) door.BeginBreaking();
            }
        }

        void SearchHidingPlaces()
        {
            ACBAHidingSpot[] spots = FindObjectsOfType<ACBAHidingSpot>();
            ACBAHidingSpot closest = null;
            float closestDistance = hidingSearchRadius;
            for (int i = 0; i < spots.Length; i++)
            {
                ACBAHidingSpot spot = spots[i];
                if (!spot || !spot.IsOccupied) continue;
                float d = Vector3.Distance(transform.position, spot.transform.position);
                if (d < closestDistance)
                {
                    closest = spot;
                    closestDistance = d;
                }
            }

            if (closest)
            {
                if (!previouslyCheckedSpots.Contains(closest)) previouslyCheckedSpots.Add(closest);
                GameObject revealed = closest.SearchAndReveal();
                if (revealed)
                {
                    lastKnownPosition = revealed.transform.position;
                    CurrentState = State.Chase;
                    agent.speed = chaseSpeed;
                    agent.SetDestination(lastKnownPosition);
                }
            }
        }

        void SearchNearby()
        {
            Vector3 offset = new Vector3(Random.Range(-5f, 5f), 0f, Random.Range(-5f, 5f));
            Vector3 candidate = lastKnownPosition + offset;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(candidate, out hit, 5f, NavMesh.AllAreas))
                agent.SetDestination(hit.position);
            searchTimer = Mathf.Max(1f, searchTimer - 1.5f);
        }

        public void HearNoise(Vector3 position, float loudness = 1f)
        {
            if (stunned || !agent || CurrentState == State.Chase) return;
            float range = hearingDistance * Mathf.Max(0f, loudness);
            if (Vector3.Distance(transform.position, position) <= range)
            {
                lastKnownPosition = position;
                CurrentState = State.Investigate;
                agent.isStopped = false;
                agent.SetDestination(position);
            }
        }

        public void Stun() { StunFor(stunSeconds); }

        public void StunFor(float duration)
        {
            if (stunned || !isActiveAndEnabled) return;
            StartCoroutine(StunRoutine(duration));
        }

        IEnumerator StunRoutine(float duration)
        {
            stunned = true;
            CurrentState = State.Stunned;
            if (agent) agent.isStopped = true;
            yield return new WaitForSeconds(Mathf.Max(0.1f, duration));
            stunned = false;
            if (agent)
            {
                agent.isStopped = false;
                CurrentState = State.Search;
                searchTimer = searchDuration;
                agent.SetDestination(lastKnownPosition);
            }
        }

        void CapturePlayer()
        {
            if (!player) return;
            ACBAPlayerCaught escape = player.GetComponent<ACBAPlayerCaught>();
            if (escape && !escape.IsCaught)
            {
                escape.CaughtBy(this);
            }
        }
    }
}
