
using UnityEngine;

public abstract class EnemyMovement : MonoBehaviour
{
    public abstract void MoveToTarget(Transform target);
    public abstract void StopMovement();
}
