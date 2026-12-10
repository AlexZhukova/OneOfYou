using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
public enum QTEType
{
    Classic,
    Face,
    Body
}

[RequireComponent(typeof(NavMeshAgent))]
public class GuardAI : MonoBehaviour
{
    [Header("Quick Time Event")]
    [SerializeField] private QTEType qteType = QTEType.Classic;

    public QTEType QteType => qteType;

    [System.Serializable]
    public class QTEStage
    {
        public DialogueData dialogueData;
        public QTEType qteType;
        public ItemData requiredItem;
    }

    [SerializeField] private DialogueManager dialogueManager;

    [Header("Dialogue")]
    [SerializeField] private DialogueData dialogueData;
    public DialogueData DialogueData => dialogueData;

    [SerializeField] private Transform[] patrolPoints; // Patrol waypoints
    [SerializeField] private float sightRange = 8f;    // Detection distance
    [SerializeField] private float attackRange = 1.5f; // Attack distance
    [SerializeField] private float searchTime = 3f;    // Seconds to linger where the player vanished
    [SerializeField] private Transform deatharea; // Point to reset the player position after idle
    public ItemData itemData; // Reference to the ItemData scriptable object <-- DRAG THIS INTO THE INSPECTOR
    private enum Mode { Patrol, Chase, Search, Idle, Wander }
    [SerializeField] private Mode mode = Mode.Patrol;
    private Mode previousMode = Mode.Patrol;
    [SerializeField] public UnityEvent onPatrolExtraEvent;
    [SerializeField] public UnityEvent onChaseExtraEvent;
    [SerializeField] public UnityEvent onSearchExtraEvent;
    [SerializeField] public UnityEvent onIdleExtraEvent;
    [SerializeField] public UnityEvent onWanderExtraEvent;

    [Header("QTE Sequence")]
    [SerializeField] private List<QTEStage> qteStages = new List<QTEStage>();

    public IReadOnlyList<QTEStage> QteStages => qteStages;


    private NavMeshAgent agent;
    private GameProgressManager gameProgressManager;
    private Transform player;
    private int patrolIndex = 0;
    private Vector3 lastKnownPosition;
    private float searchTimer;
    private Animator animator;
    public float stoppingDistance;
    public bool playerDead = true;
    public int npcTalkedTo;

    public static List<GuardAI> guards = new List<GuardAI>();

    private void Awake()
    {
        guards.Add(this);
        npcTalkedTo = 0;
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        gameProgressManager = FindAnyObjectByType<GameProgressManager>();

        // Don't crash when no Player is placed (tag search can return null)
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        if (patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[patrolIndex].position);
    }
    void Update()
    {
        if (player == null || patrolPoints.Length == 0) return;

        bool canSee = Vector3.Distance(transform.position, player.position) <= sightRange;
        bool arrived = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;

        switch (mode)
        {
            case Mode.Patrol:
                if (canSee) { mode = Mode.Chase; break; }
                if (arrived)
                {
                    patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                    agent.SetDestination(patrolPoints[patrolIndex].position);
                    animator.SetBool("Patrol", true);
                    animator.SetBool("Chase", false);
                    animator.SetBool("Search", false);
                    animator.SetBool("Idle", false);
                    onPatrolExtraEvent?.Invoke();
                }
                break;

            case Mode.Chase:
                if (canSee)
                {
                    // Keep updating "last known position" while we can still see them
                    lastKnownPosition = player.position;
                    agent.stoppingDistance = attackRange;
                    agent.SetDestination(player.position);
                    animator.SetBool("Patrol", false);
                    animator.SetBool("Chase", true);
                    animator.SetBool("Search", false);
                    animator.SetBool("Idle", false);
                    if (Vector3.Distance(transform.position, player.position) <= attackRange)
                    {
                        // Attack logic here
                        Debug.Log("Dialogue with the player!");

                        agent.isStopped = true;

                        dialogueManager.StartDialogue(this);

                        mode = Mode.Idle;
                    }
                }
                else
                {
                    // Lost them -> head to the last known position and start searching
                    agent.stoppingDistance = stoppingDistance;
                    agent.SetDestination(lastKnownPosition);
                    searchTimer = searchTime;
                    mode = Mode.Search;
                    animator.SetBool("Patrol", false);
                    animator.SetBool("Chase", false);
                    animator.SetBool("Search", true);
                    animator.SetBool("Idle", false);
                    onSearchExtraEvent?.Invoke();
                }
                break;

            case Mode.Search:
                if (canSee) { mode = Mode.Chase; break; }
                if (arrived) searchTimer -= Time.deltaTime;  // Count down only after reaching the spot
                if (searchTimer <= 0f)
                {
                    agent.SetDestination(patrolPoints[patrolIndex].position);
                    mode = Mode.Patrol;
                }
                break;
            case Mode.Idle:
                animator.SetBool("Patrol", false);
                animator.SetBool("Chase", false);
                animator.SetBool("Search", false);
                animator.SetBool("Idle", true);
                onIdleExtraEvent?.Invoke();
                break;
            case Mode.Wander:
                if (arrived)
                {
                    patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                    agent.SetDestination(patrolPoints[patrolIndex].position);
                }

                animator.SetBool("Patrol", true);
                animator.SetBool("Chase", false);
                animator.SetBool("Search", false);
                animator.SetBool("Idle", false);
                break;
        }

        // Handle mode transition events
        if (mode != previousMode)
        {
            switch (mode)
            {
                case Mode.Patrol:
                    onPatrolExtraEvent?.Invoke();
                    animator.SetBool("Patrol", true);
                    animator.SetBool("Chase", false);
                    animator.SetBool("Search", false);
                    animator.SetBool("Idle", false);
                    break;
                case Mode.Chase:
                    onChaseExtraEvent?.Invoke();
                    animator.SetBool("Patrol", false);
                    animator.SetBool("Chase", true);
                    animator.SetBool("Search", false);
                    animator.SetBool("Idle", false);
                    break;
                case Mode.Search:
                    onSearchExtraEvent?.Invoke();
                    animator.SetBool("Patrol", false);
                    animator.SetBool("Chase", false);
                    animator.SetBool("Search", true);
                    animator.SetBool("Idle", false);
                    break;
                case Mode.Idle:
                    onIdleExtraEvent?.Invoke();
                    animator.SetBool("Patrol", false);
                    animator.SetBool("Chase", false);
                    animator.SetBool("Search", false);
                    animator.SetBool("Idle", true);
                    break;
                case Mode.Wander:
                    onWanderExtraEvent?.Invoke();
                    animator.SetBool("Patrol", true);
                    animator.SetBool("Chase", false);
                    animator.SetBool("Search", false);
                    animator.SetBool("Idle", false);
                    break;
            }
            previousMode = mode;
        }
    }
    public void DialogueFailed()
    {
        playerDead = true;

        if (gameProgressManager != null)
        {
            gameProgressManager.ResetProgress();
        }

        CharacterController characterController = player.GetComponent<CharacterController>();

        if (characterController != null)
            characterController.enabled = false;

        player.position = deatharea.position;

        if (characterController != null)
            characterController.enabled = true;

        agent.isStopped = false;
        agent.stoppingDistance = 1.0f;

        mode = Mode.Patrol;

        if (patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[patrolIndex].position);
    }
    public void DialogueSucceeded()
    {
        playerDead = false;

        agent.isStopped = false;
        agent.stoppingDistance = stoppingDistance;


        mode = Mode.Wander;

        if (patrolPoints.Length > 0)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
        if (gameProgressManager != null)
        {
            gameProgressManager.RegisterCompletedMonster(this);
        }
    }
    public void ResetGuard()
    {
        playerDead = true;

        mode = Mode.Patrol;

        agent.isStopped = false;
        agent.stoppingDistance = stoppingDistance;

        patrolIndex = 0;

        if (patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }

        animator.SetBool("Patrol", true);
        animator.SetBool("Chase", false);
        animator.SetBool("Search", false);
        animator.SetBool("Idle", false);

        Debug.Log("Monster reset: " + gameObject.name);
    }
}