using UnityEngine;

public class RoomDoor : MonoBehaviour
{
    [SerializeField] private Transform _destination;

    private static float _nextTeleportTime;

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time < _nextTeleportTime)
            return;

        CharacterController controller = other.GetComponent<CharacterController>();

        if (controller == null || _destination == null)
            return;

        _nextTeleportTime = Time.time + 0.5f;

        controller.enabled = false;
        controller.transform.position = _destination.position;
        controller.transform.rotation = _destination.rotation;
        controller.enabled = true;
    }

    public void SetDestination(Transform destination)
    {
        _destination = destination;
    }
}
