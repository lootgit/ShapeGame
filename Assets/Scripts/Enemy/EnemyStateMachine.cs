
using UnityEngine;

public class EnemyStateMachine : MonoBehaviour
{
    [Header("References")]
    public EntityData _entityData;
    public Transform _player;
    public EnemyMovement _movement;
    public EnemyCombat _combat;

    [Header("Player Detection")]
    [SerializeField] private string _playerTag = "Player";
    [SerializeField] private float _playerSearchInterval = 1f;

    [Header("Detection")]
    public float _detectionRange = 10f;

    public EnemyBaseState _currentState;

    public EnemyIdleState _idleState = new EnemyIdleState();
    public EnemyChaseState _chaseState = new EnemyChaseState();
    public EnemyAttackState _attackState = new EnemyAttackState();

    private float _nextPlayerSearchTime;

    private void Awake()
    {
        if (_entityData == null)
            _entityData = GetComponent<EntityData>();

        if (_movement == null)
            _movement = GetComponent<EnemyMovement>();

        if (_combat == null)
            _combat = GetComponent<EnemyCombat>();

        FindPlayer();
    }

    private void Start()
    {
        ChangeState(_idleState);
    }

    private void Update()
    {
        if (_player == null && Time.time >= _nextPlayerSearchTime)
        {
            FindPlayer();
            _nextPlayerSearchTime = Time.time + _playerSearchInterval;
        }

        _currentState?.UpdateState(this);
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(_playerTag);

        if (playerObject != null)
        {
            _player = playerObject.transform;
        }
    }

    public void ChangeState(EnemyBaseState newState)
    {
        if (_currentState == newState)
            return;

        _currentState?.ExitState(this);

        _currentState = newState;

        _currentState.EnterState(this);
    }

    public bool IsPlayerDetected()
    {
        return _player != null &&
               Vector3.Distance(transform.position, _player.position)
               <= _detectionRange;
    }
}
