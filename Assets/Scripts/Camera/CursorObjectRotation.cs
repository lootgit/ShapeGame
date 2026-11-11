using UnityEngine;
using UnityEngine.InputSystem;

public class CursorObjectRotation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera _playerCamera;
    [SerializeField] private Transform[] _objects = new Transform[3];

    [Header("Settings")]
    [SerializeField] private float _maxDistance = 100f;
    [SerializeField] private float _rotationSpeed = 15f;
    [SerializeField] private LayerMask _aimLayer = ~0;

    

    private void Update()
    {
        if (_playerCamera == null)
            return;

        if (Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = _playerCamera.ScreenPointToRay(mousePosition);

        Vector3 targetPosition;

        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _aimLayer))
        {
            targetPosition = hit.point;
        }
        else
        {
            targetPosition = ray.origin + ray.direction * _maxDistance;
        }

        RotateObjects(targetPosition);
    }

    private void RotateObjects(Vector3 targetPosition)
    {
        foreach (Transform obj in _objects)
        {
            if (obj == null)
                continue;

            Vector3 direction = obj.position - targetPosition;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                continue;

            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);

            obj.rotation = Quaternion.Slerp(obj.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
    }
}