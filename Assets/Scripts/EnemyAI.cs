using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState
    {
        Patrolling,
        Chasing,
        Attacking
    }
    public NavMeshAgent _enemyAgent;
    [SerializeField] Transform[] _patrolPoints;

    public EnemyState currentState;

    void Awake()
    {
        _enemyAgent = GetComponent<NavMeshAgent>();
    }
    void Start()
    {
        currentState = EnemyState.Patrolling;
    }

    // Update is called once per frame
    void Update()
    {
        switch(currentState)
        {
            case
            EnemyState.Patrolling:

                Patrolling();

                break;

            case

            EnemyState.Chasing:
                Chasing();
                break;
            case

            EnemyState.Attacking:
                Attacking();
                break;

            default: Patrolling();
                break;
        }
    }

    void Patrolling()
    {
        if(_enemyAgent.remainingDistance < 0.5f)
        {
            PatrolingPoints();
        }
        
    }

    void Chasing()
    {

    }
    void Attacking()
    {

    }

    void PatrolingPoints()
    {
        _enemyAgent.SetDestination(_patrolPoints[Random.Range(0, _patrolPoints.Length)].position);
    }
}
