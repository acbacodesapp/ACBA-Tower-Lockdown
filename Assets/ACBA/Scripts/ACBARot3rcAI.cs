using UnityEngine;
using UnityEngine.AI;
using System.Collections;

namespace ACBA
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class ACBARot3rcAI : MonoBehaviour
    {
        public enum State { Patrol, Investigate, Chase, Search, Stunned }
        [Header("Advanced AI")]
        public Transform[] patrolPoints;
        public float sightDistance = 19f;
        [Range(20,180)] public float sightAngle = 105f;
        public float hearingDistance = 13f;
        public float searchDuration = 9f;
        public float captureDistance = 1.5f;
        public float stunSeconds = 10f;
        public LayerMask visionMask = ~0;
        public State CurrentState { get; private set; } = State.Patrol;
        NavMeshAgent agent;
        Transform player;
        Vector3 lastKnownPosition;
        float searchTimer;
        int patrolIndex;
        bool stunned;
        void Awake() { agent = GetComponent<NavMeshAgent>(); }
        void Start() { var p=GameObject.FindGameObjectWithTag("Player"); if(p) player=p.transform; GoToNextPatrol(); }
        void Update()
        {
            if (stunned) return;
            if (!player) { var p=GameObject.FindGameObjectWithTag("Player"); if(p) player=p.transform; }
            if (!player) { Patrol(); return; }
            bool sees = CanSeePlayer();
            if (sees) { lastKnownPosition=player.position; CurrentState=State.Chase; }
            if (CurrentState == State.Chase)
            {
                if (sees) { lastKnownPosition=player.position; agent.isStopped=false; agent.SetDestination(player.position); TryOpenDoorAhead(); }
                else { CurrentState=State.Search; searchTimer=searchDuration; agent.SetDestination(lastKnownPosition); }
                if (Vector3.Distance(transform.position, player.position) <= captureDistance) CapturePlayer();
            }
            else if (CurrentState == State.Investigate)
            {
                agent.isStopped=false; agent.SetDestination(lastKnownPosition); TryOpenDoorAhead();
                if (!agent.pathPending && agent.remainingDistance < 1.1f) { CurrentState=State.Search; searchTimer=searchDuration; }
            }
            else if (CurrentState == State.Search)
            {
                searchTimer -= Time.deltaTime;
                SearchHidingPlaces();
                if (!agent.pathPending && agent.remainingDistance < 1.0f && searchTimer > 0) SearchNearby();
                if (searchTimer <= 0) { CurrentState=State.Patrol; GoToNextPatrol(); }
            }
            else Patrol();
        }
        bool CanSeePlayer()
        {
            Vector3 eye=transform.position+Vector3.up*1.55f; Vector3 target=player.position+Vector3.up*1.0f;
            Vector3 dir=target-eye; if(dir.magnitude>sightDistance || Vector3.Angle(transform.forward,dir)>sightAngle*0.5f) return false;
            if(Physics.Raycast(eye,dir.normalized,out RaycastHit hit,sightDistance,visionMask,QueryTriggerInteraction.Ignore)) return hit.transform==player || hit.transform.IsChildOf(player);
            return false;
        }
        void Patrol()
        {
            CurrentState=State.Patrol;
            if (patrolPoints==null || patrolPoints.Length==0) return;
            if (!agent.pathPending && agent.remainingDistance < 0.8f) GoToNextPatrol();
        }
        void GoToNextPatrol()
        {
            if (patrolPoints==null || patrolPoints.Length==0) return;
            patrolIndex=(patrolIndex+1)%patrolPoints.Length;
            agent.isStopped=false; agent.SetDestination(patrolPoints[patrolIndex].position);
        }
        void TryOpenDoorAhead()
        {
            Vector3 origin=transform.position+Vector3.up*1.0f;
            if(Physics.SphereCast(origin,0.35f,transform.forward,out RaycastHit hit,1.4f))
            {
                var door=hit.collider.GetComponentInParent<ACBADoor>();
                if(door && !door.locked) door.ForceOpen();
            }
        }
        void SearchHidingPlaces()
        {
            var spots=FindObjectsOfType<ACBAHidingSpot>();
            foreach(var spot in spots)
            {
                if(spot && spot.IsOccupied && Vector3.Distance(transform.position,spot.transform.position)<2.2f)
                {
                    GameObject revealed=spot.SearchAndReveal();
                    if(revealed) { lastKnownPosition=revealed.transform.position; CurrentState=State.Chase; agent.SetDestination(lastKnownPosition); return; }
                }
            }
        }
        void SearchNearby()
        {
            Vector3 offset=new Vector3(Random.Range(-5f,5f),0,Random.Range(-5f,5f));
            Vector3 candidate=lastKnownPosition+offset;
            if(NavMesh.SamplePosition(candidate,out NavMeshHit hit,5f,NavMesh.AllAreas)) agent.SetDestination(hit.position);
            searchTimer=Mathf.Max(1f,searchTimer-1.5f);
        }
        public void HearNoise(Vector3 position, float loudness=1f)
        {
            if(stunned || !player) return;
            if(Vector3.Distance(transform.position,position)<=hearingDistance*loudness && CurrentState!=State.Chase)
            { lastKnownPosition=position; CurrentState=State.Investigate; agent.isStopped=false; agent.SetDestination(position); }
        }
        public void Stun() { StunFor(stunSeconds); }
        public void StunFor(float duration)
        {
            if(stunned) return;
            StartCoroutine(StunRoutine(duration));
        }
        IEnumerator StunRoutine(float duration)
        {
            stunned=true; CurrentState=State.Stunned; agent.isStopped=true;
            yield return new WaitForSeconds(duration);
            stunned=false; agent.isStopped=false; CurrentState=State.Search; searchTimer=searchDuration; agent.SetDestination(lastKnownPosition);
        }
        void CapturePlayer()
        {
            var escape=player.GetComponent<ACBAPlayerCaught>();
            if(escape) escape.CaughtBy(this);
        }
    }
}
