
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class RoomGenerator : MonoBehaviour
{
    [Header("Generation")]
    [SerializeField] private int _roomCount = 12;
    [SerializeField] private int _seed = 0;
    [SerializeField] private bool _randomSeed = true;

    [Header("Grid")]
    [SerializeField] private Vector2 _roomSize = new Vector2(20f, 20f);
    [SerializeField] private float _gridHeight = 0f;

    [Header("Layout")]
    [SerializeField, Range(0f, 1f)]
    private float _loopChance = 0f;

    [Header("Snake Generation")]
    [SerializeField, Range(0f, 1f)]
    private float _continueDirectionChance = 0.75f;

    [SerializeField, Range(0f, 1f)]
    private float _turnChance = 0.25f;

    [SerializeField, Range(0f, 1f)]
    private float _branchChance = 0.3f;

    [SerializeField, Min(1)]
    private int _maxStraightLength = 3;

    [SerializeField, Min(1)]
    private int _maxConsecutiveTurns = 2;

    [Header("Visualization")]
    [SerializeField] private bool _showGrid = true;
    // [SerializeField] private bool _showCoordinates = true;

    [Header("Room Prefabs")]
    [SerializeField] private bool _generatePrefabs = true;
    [SerializeField] private RoomInstance _startRoomPrefab;
    [SerializeField] private RoomInstance _combatRoomPrefab;
    [SerializeField] private Transform _generatedRoot;

    private readonly Dictionary<Vector2Int, RoomInstance> _roomInstances = new();

    public static RoomGenerator Instance;

    public enum RoomType
    {
        Start,
        Combat,
        WeaponUpgrade,
        Item,
        Boss
    }

    [System.Serializable]
    public class RoomSpawnSettings
    {
        public RoomType _roomType;

        [Range(0f, 100f)]
        public float _spawnChance = 50f;

        [Min(0)]
        public int _minSpawn = 1;

        [Min(0)]
        public int _maxSpawn = 3;
    }

    [Header("Room Spawn Settings")]
    [SerializeField] private List<RoomSpawnSettings> _roomSpawnSettings = new List<RoomSpawnSettings>()
    {
        new RoomSpawnSettings { _roomType = RoomType.Combat, _spawnChance = 70f, _minSpawn = 3, _maxSpawn = 8 },
        new RoomSpawnSettings { _roomType = RoomType.WeaponUpgrade, _spawnChance = 40f, _minSpawn = 1, _maxSpawn = 2 },
        new RoomSpawnSettings { _roomType = RoomType.Item, _spawnChance = 40f, _minSpawn = 1, _maxSpawn = 2 }
    };

    [System.Serializable]
    public class RoomNode
    {
        public Vector2Int _gridPosition;

        public RoomType _roomType;

        public bool _north;
        public bool _south;
        public bool _east;
        public bool _west;

        public RoomNode(Vector2Int position)
        {
            _gridPosition = position;
        }
    }
    

    private void Awake()
    {
        Instance = this;
    }

    [SerializeField]
    private List<RoomNode> _rooms = new List<RoomNode>();

    private readonly Vector2Int[] _directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.right,
        Vector2Int.left
    };

    private struct BranchTip
    {
        public RoomNode _room;
        public Vector2Int _direction;
        public int _straightCount;
        public int _turnCount;

        public BranchTip(
            RoomNode room,
            Vector2Int direction,
            int straightCount,
            int turnCount)
        {
            _room = room;
            _direction = direction;
            _straightCount = straightCount;
            _turnCount = turnCount;
        }
    }

    [ContextMenu("Generate Layout")]
    public void GenerateLayout()
    {
#if UNITY_EDITOR
        Undo.RecordObject(this, "Generate Room Layout");
#endif

        _rooms.Clear();

        if (_randomSeed)
            _seed = Random.Range(1, int.MaxValue);

        Random.InitState(_seed);

        RoomNode startRoom = new RoomNode(Vector2Int.zero);
        _rooms.Add(startRoom);

        List<BranchTip> branches = new List<BranchTip>();

        Vector2Int firstDirection = _directions[Random.Range(0, _directions.Length)];

        Vector2Int secondDirection = Random.value < 0.5f
            ? GetLeft(firstDirection)
            : GetRight(firstDirection);

        Vector2Int[] startDirections = { firstDirection, secondDirection };

        foreach (Vector2Int direction in startDirections)
        {
            if (!TryCreateRoom(startRoom, direction, out RoomNode newRoom))
                continue;

            branches.Add(new BranchTip(newRoom, direction, 0, 0));
        }

        while (_rooms.Count < _roomCount && branches.Count > 0)
        {
            int branchIndex = Random.Range(0, branches.Count);
            BranchTip branch = branches[branchIndex];

            Vector2Int direction = GetBranchDirection(branch, out int straightCount, out int turnCount);

        if (!TryCreateRoom(branch._room, direction, out RoomNode newRoom))
        {
            List<Vector2Int> alternatives = new List<Vector2Int>();

            bool canGoStraight = branch._straightCount < _maxStraightLength;
            bool canTurn = branch._turnCount < _maxConsecutiveTurns;

            if (canGoStraight)
                alternatives.Add(branch._direction);

            if (canTurn)
            {
                alternatives.Add(GetLeft(branch._direction));
                alternatives.Add(GetRight(branch._direction));
            }

            for (int i = alternatives.Count - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);

                Vector2Int temp = alternatives[i];
                alternatives[i] = alternatives[randomIndex];
                alternatives[randomIndex] = temp;
            }

            bool created = false;

            foreach (Vector2Int alternative in alternatives)
            {
                if (!TryCreateRoom(branch._room, alternative, out newRoom))
                    continue;

                direction = alternative;

                straightCount = direction == branch._direction ? branch._straightCount + 1 : 0;

                turnCount = direction == branch._direction ? 0 : branch._turnCount + 1;

                created = true;
                break;
            }

            if (!created)
            {
                branches.RemoveAt(branchIndex);
                continue;
            }
        }
            branches[branchIndex] = new BranchTip(newRoom, direction, straightCount, turnCount);

            if (Random.value < _branchChance && branches.Count < _roomCount)
            {
                Vector2Int branchDirection = Random.value < 0.5f ? GetLeft(direction) : GetRight(direction);

                if (IsValidExpansion(newRoom, branchDirection))
                {
                    branches.Add(new BranchTip(newRoom, branchDirection, 0, 0));
                }
            }
        }

        GenerateLoops();
        GenerateRoomTypes();

        if (_generatePrefabs)
        {
            BuildRooms();
        }
        else
        {
            ClearGeneratedPrefabs();
        }

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        SceneView.RepaintAll();
#endif

        Debug.Log("Generated " + _rooms.Count + " rooms. Seed: " + _seed);
    }

    private Vector2Int GetBranchDirection(BranchTip branch, out int straightCount, out int turnCount)
    {
        Vector2Int currentDirection = branch._direction;

        bool forceTurn = branch._straightCount >= _maxStraightLength;
        bool forceStraight = branch._turnCount >= _maxConsecutiveTurns;

        bool shouldTurn = false;

        if (forceTurn)
        {
            shouldTurn = true;
        }
        else if (forceStraight)
        {
            shouldTurn = false;
        }
        else
        {
            float totalChance = _continueDirectionChance + _turnChance;
            float roll = Random.value * totalChance;

            shouldTurn = roll >= _continueDirectionChance;
        }

        if (shouldTurn)
        {
            straightCount = 0;
            turnCount = branch._turnCount + 1;

            return Random.value < 0.5f ? GetLeft(currentDirection) : GetRight(currentDirection);
        }

        straightCount = branch._straightCount + 1;
        turnCount = 0;

        return currentDirection;
    }

    private Vector2Int GetLeft(Vector2Int direction)
    {
        return new Vector2Int(-direction.y, direction.x);
    }

    private Vector2Int GetRight(Vector2Int direction)
    {
        return new Vector2Int(direction.y, -direction.x);
    }

    private bool TryCreateRoom(RoomNode parent, Vector2Int direction, out RoomNode newRoom)
    {
        newRoom = null;

        if (!IsValidExpansion(parent, direction))
            return false;

        Vector2Int position = parent._gridPosition + direction;

        newRoom = new RoomNode(position);

        ConnectRooms(parent, newRoom, direction);

        _rooms.Add(newRoom);

        return true;
    }

    private bool IsValidExpansion(RoomNode parent, Vector2Int direction)
    {
        Vector2Int targetPosition = parent._gridPosition + direction;

        if (GetRoom(targetPosition) != null)
            return false;

        if (WouldCreateLongStraightLine(targetPosition, direction))
            return false;

        foreach (Vector2Int checkDirection in _directions)
        {
            RoomNode neighbor = GetRoom(targetPosition + checkDirection);

            if (neighbor != null && neighbor != parent)
                return false;
        }

        return true;
    }

    private void GenerateRoomTypes()
    {
        foreach (RoomNode room in _rooms)
            room._roomType = RoomType.Combat;

        RoomNode startRoom = GetRoom(Vector2Int.zero);

        if (startRoom != null)
            startRoom._roomType = RoomType.Start;

        RoomNode bossRoom = GetFarthestEndRoom();

        if (bossRoom != null && bossRoom != startRoom)
        {
            bossRoom._roomType = RoomType.Boss;

            foreach (Vector2Int direction in _directions)
            {
                if (!HasConnection(bossRoom, direction))
                    continue;

                RoomNode previousRoom = GetRoom(bossRoom._gridPosition + direction);

                if (previousRoom != null && previousRoom != startRoom)
                {
                    previousRoom._roomType = RoomType.WeaponUpgrade;
                    break;
                }
            }
        }

        foreach (RoomSpawnSettings settings in _roomSpawnSettings)
        {
            if (settings._roomType == RoomType.Start ||
                settings._roomType == RoomType.Boss)
                continue;

            int targetCount = Random.Range(
                settings._minSpawn,
                settings._maxSpawn + 1
            );

            int placedCount = 0;

            List<RoomNode> candidates = new List<RoomNode>();

            foreach (RoomNode room in _rooms)
            {
                if (room._roomType == RoomType.Combat)
                    candidates.Add(room);
            }

            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);
                (candidates[i], candidates[randomIndex]) =
                    (candidates[randomIndex], candidates[i]);
            }

            foreach (RoomNode candidate in candidates)
            {
                if (placedCount >= targetCount)
                    break;

                if (Random.Range(0f, 100f) > settings._spawnChance)
                    continue;

                if (!CanPlaceRoomType(candidate, settings._roomType))
                    continue;

                candidate._roomType = settings._roomType;
                placedCount++;
            }

            Debug.Log($"{settings._roomType}: {placedCount}/{targetCount} rooms spawned.");
        }
    }

    private bool CanPlaceRoomType(RoomNode room, RoomType type)
    {
        if (type == RoomType.Combat)
            return true;

        foreach (Vector2Int direction in _directions)
        {
            RoomNode neighbor = GetRoom(room._gridPosition + direction);

            if (neighbor == null)
                continue;

            if (neighbor._roomType == RoomType.WeaponUpgrade ||
                neighbor._roomType == RoomType.Item)
                return false;
        }

        return true;
    }

    private RoomNode GetFarthestEndRoom()
    {
        RoomNode startRoom = GetRoom(Vector2Int.zero);

        if (startRoom == null)
            return null;

        Dictionary<Vector2Int, int> distances = new Dictionary<Vector2Int, int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        distances[startRoom._gridPosition] = 0;
        queue.Enqueue(startRoom._gridPosition);

        RoomNode farthestRoom = null;
        int farthestDistance = -1;

        while (queue.Count > 0)
        {
            Vector2Int position = queue.Dequeue();
            RoomNode current = GetRoom(position);

            int connections = 0;

            foreach (Vector2Int direction in _directions)
            {
                if (!HasConnection(current, direction))
                    continue;

                connections++;

                Vector2Int nextPosition = position + direction;

                if (distances.ContainsKey(nextPosition))
                    continue;

                RoomNode next = GetRoom(nextPosition);

                if (next == null)
                    continue;

                distances[nextPosition] = distances[position] + 1;
                queue.Enqueue(nextPosition);
            }

            if (connections == 1 && distances[position] > farthestDistance)
            {
                farthestDistance = distances[position];
                farthestRoom = current;
            }
        }

        return farthestRoom;
    }

    private void GenerateLoops()
    {
        foreach (RoomNode room in _rooms)
        {
            Vector2Int[] directions = {Vector2Int.up, Vector2Int.right};

            foreach (Vector2Int direction in directions)
            {
                RoomNode neighbor = GetRoom(room._gridPosition + direction);

                if (neighbor == null)
                    continue;

                if (HasConnection(room, direction))
                    continue;

                if (Random.value >= _loopChance)
                    continue;

                ConnectRooms(room, neighbor, direction);
            }
        }
    }

    private void ConnectRooms(RoomNode roomA, RoomNode roomB, Vector2Int direction)
    {
        if (direction == Vector2Int.up)
        {
            roomA._north = true;
            roomB._south = true;
        }
        else if (direction == Vector2Int.down)
        {
            roomA._south = true;
            roomB._north = true;
        }
        else if (direction == Vector2Int.right)
        {
            roomA._east = true;
            roomB._west = true;
        }
        else if (direction == Vector2Int.left)
        {
            roomA._west = true;
            roomB._east = true;
        }
    }

    private bool WouldCreateLongStraightLine(Vector2Int position, Vector2Int direction)
    {
        int count = 1;

        Vector2Int current = position - direction;

        while (GetRoom(current) != null)
        {
            count++;
            current -= direction;

            if (count > _maxStraightLength + 1)
                return true;
        }

        current = position + direction;

        while (GetRoom(current) != null)
        {
            count++;
            current += direction;

            if (count > _maxStraightLength + 1)
                return true;
        }

        return false;
    }
    private bool HasConnection(RoomNode room, Vector2Int direction)
    {
        if (direction == Vector2Int.up)
            return room._north;

        if (direction == Vector2Int.down)
            return room._south;

        if (direction == Vector2Int.right)
            return room._east;

        if (direction == Vector2Int.left)
            return room._west;

        return false;
    }

    private RoomNode GetRoom(Vector2Int position)
    {
        return _rooms.Find(room => room._gridPosition == position);
    }

    private void OnDrawGizmos()
    {
        if (!_showGrid || _rooms == null)
            return;

        foreach (RoomNode room in _rooms)
        {
            Vector3 center = transform.position + new Vector3(
                room._gridPosition.x * _roomSize.x,
                _gridHeight,
                room._gridPosition.y * _roomSize.y
            );

            Vector3 size = new Vector3(_roomSize.x, 0.1f, _roomSize.y);

            Gizmos.color = GetRoomColor(room._roomType);
            Gizmos.DrawCube(center, size);

            Gizmos.color = Color.black;
            Gizmos.DrawWireCube(center, size);
            DrawDoor(center, room._north, Vector3.forward, _roomSize.x);
            DrawDoor(center, room._south, Vector3.back, _roomSize.x);
            DrawDoor(center, room._east, Vector3.right, _roomSize.y);
            DrawDoor(center, room._west, Vector3.left, _roomSize.y);

            // #if UNITY_EDITOR
            // if (_showCoordinates)
            // {
            //     Handles.color = Color.white;
            //     Handles.Label(
            //         center + Vector3.up * 2f,
            //         $"{GetRoomLabel(room._roomType)}\n{room._gridPosition}"
            //     );
            // }
            // #endif
        }
    }

    private string GetRoomLabel(RoomType type)
    {
        switch (type)
        {
            case RoomType.Start: return "Start";
            case RoomType.Combat: return "Combat";
            case RoomType.WeaponUpgrade: return "Weapon Upgrade";
            case RoomType.Item: return "Item";
            case RoomType.Boss: return "Boss";
            default: return "Unknown";
        }
    }

    private Color GetRoomColor(RoomType type)
    {
        switch (type)
        {
            case RoomType.Start: return Color.gray;
            case RoomType.Combat: return Color.green;
            case RoomType.WeaponUpgrade: return new Color(0.65f, 0.2f, 1f);
            case RoomType.Item: return Color.yellow;
            case RoomType.Boss: return Color.red;
            default: return Color.white;
        }
    }

    private void DrawDoor(Vector3 center,bool connected, Vector3 direction, float roomWidth)
    {
        if (!connected)
            return;

        Vector3 position = center + direction * (roomWidth * 0.5f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(position, 0.5f);
    }


    
    private void BuildRooms()
    {
        if (_startRoomPrefab == null || _combatRoomPrefab == null)
        {
            Debug.LogError("Start Room or Combat Room prefab is missing!");
            return;
        }

        if (_generatedRoot == null)
        {
            GameObject root = new GameObject("Generated Rooms");
            _generatedRoot = root.transform;
            _generatedRoot.SetParent(transform);
            _generatedRoot.localPosition = Vector3.zero;
        }

        for (int i = _generatedRoot.childCount - 1; i >= 0; i--)
        {
            GameObject child = _generatedRoot.GetChild(i).gameObject;

            if (Application.isPlaying)
                Destroy(child);
            else
                DestroyImmediate(child);
        }

        _roomInstances.Clear();

        SpawnRoom(Vector2Int.zero);
        GenerateAdjacentRooms(Vector2Int.zero);
    }



    private void SpawnRoom(Vector2Int position)
    {
        if (_roomInstances.ContainsKey(position))
            return;

        RoomNode room = GetRoom(position);

        if (room == null)
            return;

        RoomInstance prefab = room._roomType switch
        {
            RoomType.Start => _startRoomPrefab,
            RoomType.Combat => _combatRoomPrefab,
            _ => _combatRoomPrefab
        };

        if (prefab == null)
        {
            Debug.LogError($"Missing prefab for room type: {room._roomType}");
            return;
        }

        Vector3 worldPosition = transform.position + new Vector3(position.x * _roomSize.x, _gridHeight, position.y * _roomSize.y);

        RoomInstance instance = Instantiate(prefab, worldPosition, Quaternion.identity, _generatedRoot);

        instance.Configure(room);

        _roomInstances.Add(position, instance);
    }


    public void GenerateAdjacentRooms(Vector2Int centerPosition)
    {
        Vector2Int[] directions = {Vector2Int.up, Vector2Int.down, Vector2Int.right, Vector2Int.left};

        foreach (Vector2Int direction in directions)
        {
            RoomNode room = GetRoom(centerPosition);

            if (room == null || !HasConnection(room, direction))
                continue;

            Vector2Int neighborPosition = centerPosition + direction;

            SpawnRoom(neighborPosition);
        }

        ConnectRoomDoors();
    }

    private void ConnectRoomDoors()
    {
        foreach (RoomNode room in _rooms)
        {
            if (!_roomInstances.TryGetValue(room._gridPosition, out RoomInstance current))
                continue;

            ConnectDoor(current, room, Vector2Int.up, RoomSide.North, RoomSide.South);
            ConnectDoor(current, room, Vector2Int.down, RoomSide.South, RoomSide.North);
            ConnectDoor(current, room, Vector2Int.right, RoomSide.East, RoomSide.West);
            ConnectDoor(current, room, Vector2Int.left, RoomSide.West, RoomSide.East);
        }
    }

    private void ConnectDoor(RoomInstance current, RoomNode room, Vector2Int direction, RoomSide currentSide, RoomSide destinationSide)
    {
        if (!HasConnection(room, direction))
            return;

        Vector2Int neighborPosition = room._gridPosition + direction;

        if (!_roomInstances.TryGetValue(neighborPosition, out RoomInstance neighbor))
            return;

        Transform destination = neighbor.GetEntrance(destinationSide);

        current.SetDestination(currentSide, destination, neighbor.CameraPoint, this, neighborPosition);
    }

    public void ClearGeneration()
    {
    _rooms.Clear();
    _roomInstances.Clear();

    if (_generatedRoot != null)
    {
        for (int i = _generatedRoot.childCount - 1; i >= 0; i--)
        {
            GameObject child = _generatedRoot.GetChild(i).gameObject;

            if (Application.isPlaying)
                Destroy(child);
            else
                DestroyImmediate(child);
        }
    }

    #if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        SceneView.RepaintAll();
    #endif

        Debug.Log("Room generation cleared.");
        }

        private void ClearGeneratedPrefabs()
    {
        _roomInstances.Clear();

        if (_generatedRoot == null)
            return;

        for (int i = _generatedRoot.childCount - 1; i >= 0; i--)
        {
            GameObject child = _generatedRoot.GetChild(i).gameObject;

            if (Application.isPlaying)
                Destroy(child);
            else
                DestroyImmediate(child);
        }
    }

}
