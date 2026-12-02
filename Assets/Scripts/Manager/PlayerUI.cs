using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private EntityData _player;

    [Header("Health")]
    [SerializeField] private Image _healthBar;
    [SerializeField] private TMP_Text _healthText;

    [Header("Combat Progress")]
    [SerializeField] private TMP_Text _roomsBeatenText;
    [SerializeField] private TMP_Text _enemyKillsText;

    [Header("Weapon")]
    [SerializeField] private TMP_Text _weaponNameText;

    [Header("Ammo")]
    [SerializeField] private Image _ammoBar;
    [SerializeField] private TMP_Text _ammoText;

    private void Start()
    {
        if (_player == null)
            _player = FindFirstObjectByType<EntityData>();

        UpdateUI();
    }

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        UpdateHealth();
        UpdateCombatProgress();
        UpdateWeapon();
        UpdateAmmo();
    }

    private void UpdateHealth()
    {
        if (_player == null || _player._health == null)
            return;

        float maxHealth = _player._health._totalValue;
        float currentHealth = Mathf.Clamp(maxHealth - _player._heathLost, 0f, maxHealth);
        float healthPercent = maxHealth > 0f ? currentHealth / maxHealth : 0f;

        if (_healthBar != null)
            _healthBar.fillAmount = healthPercent;

        if (_healthText != null)
            _healthText.text = $"{Mathf.CeilToInt(currentHealth)}/{Mathf.CeilToInt(maxHealth)}";
    }

    private void UpdateCombatProgress()
    {
        if (GameManager.Instance == null)
            return;

        if (_roomsBeatenText != null)
            _roomsBeatenText.text = $"Rooms Beaten: {GameManager.Instance.CombatRoomsBeaten}";

        if (_enemyKillsText != null)
            _enemyKillsText.text = $"Enemies Killed: {GameManager.Instance.TotalEnemyKills}";
    }

    private void UpdateWeapon()
    {
        if (GameManager.Instance == null)
            return;

        WeaponSO weapon = GameManager.Instance.CurrentWeapon;

        if (_weaponNameText != null)
            _weaponNameText.text = weapon != null ? weapon._weaponName : "No Weapon";
    }

    private void UpdateAmmo()
    {
        if (GameManager.Instance == null)
            return;

        int currentAmmo = GameManager.Instance.CurrentAmmo;
        int maxAmmo = GameManager.Instance.MaxAmmo;

        if (_ammoBar != null)
            _ammoBar.fillAmount = maxAmmo > 0 ? (float)currentAmmo / maxAmmo : 0f;

        if (_ammoText != null)
            _ammoText.text = $"{currentAmmo}/{maxAmmo}";
    }
}