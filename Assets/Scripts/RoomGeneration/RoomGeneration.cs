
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
    private float _loopChance = 0.2f;

    [Header("Visualization")]
    [SerializeField] private bool _showGrid = true;
    [SerializeField] private bool _showCoordinates = true;

    [System.Serializable]
    public class RoomNode
    {
        public Vector2Int _gridPosition;

        public bool _north;
        public bool _south;
        public bool _east;
        public bool _west;

        public RoomNode(Vector2Int position)
        {
            _gridPosition = position;
        }
    }

    private List<RoomNode> _rooms = new List<RoomNode>();

    private readonly Vector2Int[] _directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.right,
        Vector2Int.left
    };

    [System.Serializable]
    private struct Expansion
    {
        public RoomNode room;
        public Vector2Int direction;

        public Expansion(RoomNode room, Vector2Int direction)
        {
            this.room = room;
            this.direction = direction;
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

        while (_rooms.Count < _roomCount)
        {
            List<Expansion> available = new List<Expansion>();

            foreach (RoomNode room in _rooms)
            {
                foreach (Vector2Int direction in _directions)
                {
                    Vector2Int targetPosition = room._gridPosition + direction;

                    if (GetRoom(targetPosition) != null)
                        continue;

                    available.Add(new Expansion(room, direction));
                }
            }

            if (available.Count == 0)
                break;

            Expansion expansion = available[Random.Range(0, available.Count)];

            RoomNode newRoom = new RoomNode(expansion.room._gridPosition + expansion.direction);

            ConnectRooms(expansion.room, newRoom, expansion.direction);

            _rooms.Add(newRoom);
        }

        GenerateLoops();

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        SceneView.RepaintAll();
#endif

        Debug.Log("Generated " + _rooms.Count + " rooms. Seed: " + _seed);
    }

    private void GenerateLoops()
    {
        foreach (RoomNode room in _rooms)
        {
            foreach (Vector2Int direction in _directions)
            {
                RoomNode neighbor = GetRoom(room._gridPosition + direction);

                if (neighbor == null)
                    continue;

                if (HasConnection(room, direction))
                    continue;

                if (Random.value > _loopChance)
                    continue;

                ConnectRooms(room, neighbor, direction);
            }
        }
    }

    private void ConnectRooms(
        RoomNode roomA,
        RoomNode roomB,
        Vector2Int direction)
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
            Vector3 center = transform.position + new Vector3(room._gridPosition.x * _roomSize.x, _gridHeight, room._gridPosition.y * _roomSize.y);

            Vector3 size = new Vector3(_roomSize.x, 0.1f, _roomSize.y);

            Gizmos.color = new Color(0.1f, 0.8f, 0.3f, 0.25f);
            Gizmos.DrawCube(center, size);

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(center, size);

            DrawDoor(center, room._north, Vector3.forward, _roomSize.x);
            DrawDoor(center, room._south, Vector3.back, _roomSize.x);
            DrawDoor(center, room._east, Vector3.right, _roomSize.y);
            DrawDoor(center, room._west, Vector3.left, _roomSize.y);

#if UNITY_EDITOR
            if (_showCoordinates)
            {
                Handles.Label(center + Vector3.up * 0.5f, room._gridPosition.ToString());
            }
#endif
        }
    }

    private void DrawDoor(
        Vector3 center,
        bool connected,
        Vector3 direction,
        float roomWidth)
    {
        if (!connected)
            return;

        Vector3 position = center + direction * (roomWidth * 0.5f);

        Gizmos.color = Color.yellow;

        Gizmos.DrawSphere(position, 0.5f);
    }
}
