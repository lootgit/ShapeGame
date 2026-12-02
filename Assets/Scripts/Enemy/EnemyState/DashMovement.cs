
using UnityEngine;

public class DashMovement : WalkMovement
{
    [Header("Dash")]
    [SerializeField] private float _dashRange = 5f;
    [SerializeField] private float _dashSpeed = 15f;
    [SerializeField] private float _dashDuration = 0.3f;

    [Header("Random Dash Cooldown")]
    [SerializeField] private float _minDashCooldown = 2f;
    [SerializeField] private float _maxDashCooldown = 5f;

    private float _dashTimer;
    private float _nextDashTime;
    private bool _isDashing;
    private Vector3 _dashDirection;

    public override void MoveToTarget(Transform target)
    {
        if (target == null)
            return;

        if (_isDashing)
        {
            UpdateDash();
            return;
        }

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= _dashRange && Time.time >= _nextDashTime)
        {
            StartDash(target);
            return;
        }

        base.MoveToTarget(target);
    }

    private void StartDash(Transform target)
    {
        _dashDirection = target.position - transform.position;
        _dashDirection.y = 0f;

        if (_dashDirection.sqrMagnitude < 0.001f)
            return;

        _dashDirection.Normalize();

        _isDashing = true;
        _dashTimer = _dashDuration;
        _nextDashTime = Time.time + Random.Range(_minDashCooldown, _maxDashCooldown);

        RotateTowards(_dashDirection);
        UpdateDash();
    }

    private void UpdateDash()
    {
        _dashTimer -= Time.deltaTime;

        _rb.linearVelocity = new Vector3(_dashDirection.x * _dashSpeed, _rb.linearVelocity.y, _dashDirection.z * _dashSpeed);

        if (_dashTimer <= 0f)
            _isDashing = false;
    }

    public override void StopMovement()
    {
        _isDashing = false;
        base.StopMovement();
    }
}
