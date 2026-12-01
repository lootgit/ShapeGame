
using UnityEngine;

public abstract class EnemyCombat : MonoBehaviour
{
    public abstract bool IsInRange(Transform target);
    public abstract void Attack(Transform target);
}
