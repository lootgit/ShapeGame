
using UnityEngine;

public enum RoomSide
{
    North,
    South,
    East,
    West
}

public class RoomInstance : MonoBehaviour
{
    
    [Header("Doors")]
    [SerializeField] private RoomDoor _northDoor;
    [SerializeField] private RoomDoor _southDoor;
    [SerializeField] private RoomDoor _eastDoor;
    [SerializeField] private RoomDoor _westDoor;

    [Header("Entrances")]
    [SerializeField] private Transform _northEntrance;
    [SerializeField] private Transform _southEntrance;
    [SerializeField] private Transform _eastEntrance;
    [SerializeField] private Transform _westEntrance;

    [Header("Camera")]
    [SerializeField] private Transform _cameraPoint;

    public Transform CameraPoint => _cameraPoint;

    [Header("Direction Indicators")]
    [SerializeField] private GameObject _northIndicator;
    [SerializeField] private GameObject _southIndicator;
    [SerializeField] private GameObject _eastIndicator;
    [SerializeField] private GameObject _westIndicator;

    public void Configure(RoomGenerator.RoomNode room)
    {
        SetDoorActive(RoomSide.North, room._north);
        SetDoorActive(RoomSide.South, room._south);
        SetDoorActive(RoomSide.East, room._east);
        SetDoorActive(RoomSide.West, room._west);

        SetIndicatorActive(RoomSide.North, room._north);
        SetIndicatorActive(RoomSide.South, room._south);
        SetIndicatorActive(RoomSide.East, room._east);
        SetIndicatorActive(RoomSide.West, room._west);
    }

    public void SetDestination(RoomSide side, Transform destination, Transform cameraPoint, RoomGenerator generator, Vector2Int destinationPosition)
    {
        RoomDoor door = GetDoor(side);

        if (door != null)
        {
            door.SetDestination(destination, cameraPoint, generator, destinationPosition);
        }
    }

    public Transform GetEntrance(RoomSide side)
    {
        switch (side)
        {
            case RoomSide.North: return _northEntrance;
            case RoomSide.South: return _southEntrance;
            case RoomSide.East: return _eastEntrance;
            case RoomSide.West: return _westEntrance;
        }

        return null;
    }

    public RoomDoor GetDoor(RoomSide side)
    {
        switch (side)
        {
            case RoomSide.North: return _northDoor;
            case RoomSide.South: return _southDoor;
            case RoomSide.East: return _eastDoor;
            case RoomSide.West: return _westDoor;
        }

        return null;
    }

    private void SetDoorActive(RoomSide side, bool active)
    {
        RoomDoor door = GetDoor(side);

        if (door != null)
            door.gameObject.SetActive(active);
    }

    private void SetIndicatorActive(RoomSide side, bool active)
    {
        GameObject indicator = side switch
        {
            RoomSide.North => _northIndicator,
            RoomSide.South => _southIndicator,
            RoomSide.East => _eastIndicator,
            RoomSide.West => _westIndicator,
            _ => null
        };

        if (indicator != null)
            indicator.SetActive(active);
    }
}
