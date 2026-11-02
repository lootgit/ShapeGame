using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponInput : MonoBehaviour
{
    private PlayerInput _playerInput;
    private PlayerWeaponSlots _weaponSlots;

    private void Awake()
    {
        _playerInput = new PlayerInput();
        _weaponSlots = GetComponent<PlayerWeaponSlots>();
    }

    private void OnEnable()
    {
        _playerInput.Player.Enable();
    }

    private void OnDisable()
    {
        _playerInput.Player.Disable();
    }

    private void Update()
    {
        if (_playerInput.Player.Melee.IsPressed())
            _weaponSlots.MeleeAttack();

        if (_playerInput.Player.Range.IsPressed())
            _weaponSlots.RangeAttack();

        if (_playerInput.Player.Special.IsPressed())
            _weaponSlots.SpecialAttack();
    }

    private void OnDestroy()
    {
        _playerInput.Dispose();
    }
}