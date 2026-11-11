using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponInteractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerWeaponSlots _weaponSlots;
    [SerializeField] private Transform _interactionPoint;

    [Header("Settings")]
    [SerializeField] private float _pickupRange = 2.5f;
    [SerializeField] private LayerMask _pickupLayer;

    private PlayerInput _playerInput;

    private void Awake()
    {
        _playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        _playerInput.Player.Enable();
        _playerInput.Player.PickUp.performed += OnPickup;
    }

    private void OnDisable()
    {
        _playerInput.Player.PickUp.performed -= OnPickup;
        _playerInput.Player.Disable();
    }

    private void OnDestroy()
    {
        _playerInput.Dispose();
    }

    private void OnPickup(InputAction.CallbackContext context)
    {
        TryPickup();
    }

    private void TryPickup()
    {
        Vector3 position = _interactionPoint != null ? _interactionPoint.position : transform.position;

        Collider[] hits = Physics.OverlapSphere(position, _pickupRange, _pickupLayer);

        IPickupable closestPickup = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            IPickupable pickup = hit.GetComponentInParent<IPickupable>();

            if (pickup == null)
                continue;

            float distance = Vector3.Distance(position, hit.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPickup = pickup;
            }
        }

        closestPickup?.Interact(_weaponSlots);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 position = _interactionPoint != null ? _interactionPoint.position : transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(position, _pickupRange);
    }
}