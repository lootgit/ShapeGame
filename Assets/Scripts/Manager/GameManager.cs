using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Room Generator")]
    [SerializeField] private RoomGenerator _roomGenerator;

    [Header("Player")]
    [SerializeField] private EntityData _player;

    [Header("Combat Progress")]
    [SerializeField] private CombatRoom _currentCombatRoom;
    [SerializeField] private int _combatRoomsBeaten;
    [SerializeField] private int _currentEnemyCount;
    [SerializeField] private int _totalEnemyKills;

    [Header("Player Weapon")]
    [SerializeField] private WeaponSO _currentWeapon;
    [SerializeField] private int _currentAmmo;
    [SerializeField] private int _maxAmmo;

    [Header("Game End")]
    [SerializeField] private GameObject _deathScreen;
    [SerializeField] private GameObject _winScreen;
    [SerializeField] private int _roomsRequiredForVictory = 5;

    private bool _gameEnded;

    public CombatRoom CurrentCombatRoom => _currentCombatRoom;
    public int CombatRoomsBeaten => _combatRoomsBeaten;
    public int CurrentEnemyCount => _currentEnemyCount;
    public int TotalEnemyKills => _totalEnemyKills;

    public WeaponSO CurrentWeapon => _currentWeapon;
    public int CurrentAmmo => _currentAmmo;
    public int MaxAmmo => _maxAmmo;

    public bool GameEnded => _gameEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (_deathScreen != null)
            _deathScreen.SetActive(false);

        if (_winScreen != null)
            _winScreen.SetActive(false);

        if (_player == null)
        {
            EntityData[] entities = FindObjectsByType<EntityData>(FindObjectsSortMode.None);

            foreach (EntityData entity in entities)
            {
                if (!entity._isEnemy)
                {
                    _player = entity;
                    break;
                }
            }
        }

        if (_player == null)
            Debug.LogError("Player EntityData not found!");

        if (_roomGenerator == null)
            _roomGenerator = FindFirstObjectByType<RoomGenerator>();

        if (_roomGenerator == null)
        {
            Debug.LogError("RoomGenerator not found!");
            return;
        }

        _roomGenerator.ClearGeneration();
        _roomGenerator.GenerateLayout();

        Debug.Log("Game initialized. Room layout generated.");
    }

    private void Update()
    {
        if (_gameEnded)
            return;

        CheckPlayerDeath();
    }

    private void CheckPlayerDeath()
    {
        if (_player == null || _player._health == null)
            return;

        float remainingHealth = _player._health._totalValue - _player._heathLost;

        if (remainingHealth <= 0f)
            EndGame(false);
    }

    private void EndGame(bool victory)
    {
        if (_gameEnded)
            return;

        _gameEnded = true;

        if (victory)
        {
            if (_winScreen != null)
                _winScreen.SetActive(true);

            Debug.Log("Victory! All required combat rooms cleared.");
        }
        else
        {
            if (_deathScreen != null)
                _deathScreen.SetActive(true);

            Debug.Log("Game Over! Player died.");
        }

        Time.timeScale = 0f;
    }

    public void RegisterCombatRoom(CombatRoom room)
    {
        if (room == null || _gameEnded)
            return;

        _currentCombatRoom = room;
        _currentEnemyCount = 0;

        Debug.Log($"Entered combat room: {room.name}");
    }

    public void UpdateEnemyCount(int count)
    {
        _currentEnemyCount = count;
    }

    public void RegisterEnemyKill(int amount = 1)
    {
        _totalEnemyKills += amount;
    }

    public void RegisterCombatRoomCleared(CombatRoom room)
    {
        if (room == null || _gameEnded)
            return;

        _combatRoomsBeaten++;

        if (_currentCombatRoom == room)
            _currentEnemyCount = 0;

        Debug.Log($"Combat rooms beaten: {_combatRoomsBeaten}");

        if (_combatRoomsBeaten >= _roomsRequiredForVictory)
            EndGame(true);
    }

    public void UpdateCurrentWeapon(WeaponSO weapon)
    {
        _currentWeapon = weapon;

        if (_currentWeapon is RangeWeaponSO rangeWeapon)
        {
            _currentAmmo = Mathf.RoundToInt(rangeWeapon._ammoCount);
            _maxAmmo = Mathf.RoundToInt(rangeWeapon._maxAmmo);
        }
        else
        {
            _currentAmmo = 0;
            _maxAmmo = 0;
        }
    }

    public void UpdateWeaponAmmo()
    {
        if (_currentWeapon is not RangeWeaponSO rangeWeapon)
            return;

        _currentAmmo = Mathf.RoundToInt(rangeWeapon._ammoCount);
        _maxAmmo = Mathf.RoundToInt(rangeWeapon._maxAmmo);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}