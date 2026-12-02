
using System.Collections;
using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class RoamingTeacher : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public Transform player;
    public Transform computerScreen;
    public Transform eyePosition;

    [Header("Cameras")]
    public Camera playerCamera;
    public Camera camera2D;

    [Header("Roaming")]
    public float roamRadius = 15f;
    public float walkTimeMin = 10f;
    public float walkTimeMax = 20f;
    public float sitTimeMin = 5f;
    public float sitTimeMax = 12f;

    [Header("Vision")]
    public float visionRange = 10f;
    [Range(0f, 180f)]
    public float visionAngle = 60f;
    public float catchDistance = 5f;

    [Header("Sitting Location")]
    public Transform sitPosition;

    [Header("Sitting Settings")]
    public float sitArrivalDistance = 0.3f;

    [Header("Animations")]
    public Animator animator;
    public string walkingParameter = "IsWalking";
    public string sittingParameter = "IsSitting";
    public string catchTrigger = "Catch";
    public string yellTrigger = "Yell";

    [Header("Caught Settings")]
    public float yellDuration = 3f;
    public AudioSource yellAudio;
    public UnityEvent onGameOver;

    private float stateTimer;
    private bool isSitting;
    private bool isWalkingToChair;
    private bool isCaught;

    private void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError("RoamingTeacher requires a NavMeshAgent!");
            enabled = false;
            return;
        }

        StartWalking();
    }

    private void Update()
    {
        if (isCaught)
            return;

        // Check whether the player is using the 2D computer.
        if (camera2D != null && camera2D.gameObject.activeInHierarchy)
        {
            if (CanCatchPlayer())
            {
                CatchPlayer();
                return;
            }
        }

        UpdateMovement();
    }

    private void UpdateMovement()
    {
        stateTimer -= Time.deltaTime;

        // Teacher is sitting at her desk.
        if (isSitting)
        {
            if (stateTimer <= 0f)
                StartWalking();

            return;
        }

        // Teacher is walking back to her chair.
        if (isWalkingToChair)
        {
            if (!agent.pathPending &&
                agent.hasPath &&
                agent.remainingDistance <= sitArrivalDistance)
            {
                StartSitting();
            }

            // Stop trying to roam while heading to the chair.
            return;
        }

        // Teacher is randomly roaming the classroom.
        if (!agent.pathPending &&
            (!agent.hasPath ||
             agent.remainingDistance <= agent.stoppingDistance + 0.2f))
        {
            PickRandomDestination();
        }

        // Walking time has ended. Return to the chair.
        if (stateTimer <= 0f)
        {
            WalkToChair();
        }
    }

    private void StartWalking()
    {
        isSitting = false;
        isWalkingToChair = false;

        agent.isStopped = false;

        stateTimer = UnityEngine.Random.Range(walkTimeMin, walkTimeMax);

        SetAnimation(walkingParameter, true);
        SetAnimation(sittingParameter, false);

        PickRandomDestination();
    }

    private void WalkToChair()
    {
        if (sitPosition == null)
        {
            Debug.LogWarning("Teacher Sit Position is not assigned!");
            stateTimer = 2f;
            return;
        }

        isWalkingToChair = true;
        agent.isStopped = false;

        bool destinationSet = agent.SetDestination(sitPosition.position);

        if (!destinationSet)
        {
            Debug.LogWarning("Teacher could not find a path to her chair!");
            isWalkingToChair = false;
            stateTimer = 2f;
            return;
        }

        SetAnimation(walkingParameter, true);
        SetAnimation(sittingParameter, false);
    }

    private void StartSitting()
    {
        isWalkingToChair = false;
        isSitting = true;

        agent.isStopped = true;
        agent.ResetPath();

        // Face the direction of the sitting position.
        transform.rotation = sitPosition.rotation;

        stateTimer = UnityEngine.Random.Range(sitTimeMin, sitTimeMax);

        SetAnimation(walkingParameter, false);
        SetAnimation(sittingParameter, true);
    }

    private void PickRandomDestination()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 randomPoint = transform.position +
                UnityEngine.Random.insideUnitSphere * roamRadius;

            if (NavMesh.SamplePosition(
                randomPoint, out NavMeshHit hit, 3f, agent.areaMask))
            {
                agent.SetDestination(hit.position);
                return;
            }
        }
    }

    private bool CanCatchPlayer()
    {
        if (player == null || computerScreen == null)
            return false;

        // Teacher must be close enough to the player.
        if (Vector3.Distance(transform.position, player.position) > catchDistance)
            return false;

        // Teacher must be behind the player.
        Vector3 playerToTeacher = transform.position - player.position;
        playerToTeacher.y = 0f;

        Vector3 playerForward = player.forward;
        playerForward.y = 0f;

        if (Vector3.Dot(playerForward.normalized,
                        playerToTeacher.normalized) >= 0f)
            return false;

        // Check whether the computer screen is inside the vision cone.
        Vector3 origin = eyePosition != null
            ? eyePosition.position
            : transform.position + Vector3.up * 1.5f;

        Vector3 direction = computerScreen.position - origin;

        if (direction.magnitude > visionRange)
            return false;

        if (Vector3.Angle(transform.forward, direction) > visionAngle / 2f)
            return false;

        // Check line of sight to the actual computer screen.
        RaycastHit[] hits = Physics.RaycastAll(
            origin, direction.normalized, direction.magnitude
        );

        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            // Ignore the teacher and the player.
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform) ||
                hit.transform == player ||
                hit.transform.IsChildOf(player))
                continue;

            // The first other object must be the computer screen.
            return hit.transform == computerScreen ||
                   hit.transform.IsChildOf(computerScreen);
        }

        return false;
    }

    private void CatchPlayer()
    {
        isCaught = true;

        agent.isStopped = true;
        agent.ResetPath();

        SetAnimation(walkingParameter, false);
        SetAnimation(sittingParameter, false);

        if (animator != null && !string.IsNullOrEmpty(catchTrigger))
            animator.SetTrigger(catchTrigger);

        // Bring the player back into the 3D world.
        if (camera2D != null)
            camera2D.gameObject.SetActive(false);

        if (playerCamera != null)
            playerCamera.gameObject.SetActive(true);

        StartCoroutine(YellAndGameOver());
    }

    private IEnumerator YellAndGameOver()
    {
        if (animator != null && !string.IsNullOrEmpty(yellTrigger))
            animator.SetTrigger(yellTrigger);

        if (yellAudio != null)
            yellAudio.Play();

        yield return new WaitForSeconds(yellDuration);

        onGameOver?.Invoke();
    }

    private void SetAnimation(string parameter, bool value)
    {
        if (animator != null && !string.IsNullOrEmpty(parameter))
            animator.SetBool(parameter, value);
    }

    private void OnDrawGizmosSelected()
    {
        // Vision range.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        // Vision cone.
        Vector3 leftBoundary = Quaternion.Euler(0, -visionAngle / 2f, 0)
            * transform.forward;

        Vector3 rightBoundary = Quaternion.Euler(0, visionAngle / 2f, 0)
            * transform.forward;

        Gizmos.color = Color.red;

        Gizmos.DrawRay(transform.position, leftBoundary * visionRange);
        Gizmos.DrawRay(transform.position, rightBoundary * visionRange);
    }
}
