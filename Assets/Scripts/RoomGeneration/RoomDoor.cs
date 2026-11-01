using UnityEngine;

public class RoomDoor : MonoBehaviour
{
    [SerializeField] private Transform _destination;
    [SerializeField] private Transform _destinationCameraPoint;

    private static float _nextTeleportTime;

    private void OnTriggerEnter(Collider other)
    {
        CharacterController controller = other.GetComponentInParent<CharacterController>();

        if (controller == null || _destination == null)
            return;

        if (Time.time < _nextTeleportTime)
            return;

        _nextTeleportTime = Time.time + 0.5f;

        controller.enabled = false;
        controller.transform.SetPositionAndRotation(_destination.position, _destination.rotation);
        controller.enabled = true;

        Debug.Log("Player entered new room. Moving camera to: " + _destinationCameraPoint.name);

        RoomCameraTransition.Instance.MoveTo(_destinationCameraPoint);
    }

    public void SetDestination(Transform destination, Transform cameraPoint)
    {
        _destination = destination;
        _destinationCameraPoint = cameraPoint;
    }
}