
using UnityEngine;

public class RoomDoor : MonoBehaviour
{
    [SerializeField] private Transform _destination;
    [SerializeField] private Transform _destinationCameraPoint;

    private static float _nextTeleportTime;

    private RoomGenerator _roomGenerator;
    private Vector2Int _destinationGridPosition;

    private bool _isLocked;

    private void OnTriggerEnter(Collider other)
    {
        CharacterController controller = other.GetComponentInParent<CharacterController>();

        if (controller == null || _destination == null || _isLocked)
            return;

        if (Time.time < _nextTeleportTime)
            return;

        _nextTeleportTime = Time.time + 0.5f;

        controller.enabled = false;
        controller.transform.SetPositionAndRotation(
            _destination.position,
            _destination.rotation
        );

        if (_roomGenerator != null)
            _roomGenerator.GenerateAdjacentRooms(_destinationGridPosition);

        controller.enabled = true;

        CombatRoom combatRoom = _destination.GetComponentInParent<CombatRoom>();

        if (combatRoom != null)
            combatRoom.EnterRoom();

        if (_destinationCameraPoint != null && RoomCameraTransition.Instance != null)
            RoomCameraTransition.Instance.MoveTo(_destinationCameraPoint);
    }

    public void SetLocked(bool locked)
    {
        _isLocked = locked;
    }

    public void SetDestination(
        Transform destination,
        Transform cameraPoint,
        RoomGenerator generator,
        Vector2Int destinationPosition)
    {
        _destination = destination;
        _destinationCameraPoint = cameraPoint;
        _roomGenerator = generator;
        _destinationGridPosition = destinationPosition;
    }
}
