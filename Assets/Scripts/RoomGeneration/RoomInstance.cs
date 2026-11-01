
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

    public void Configure(RoomGenerator.RoomNode room)
    {
        SetDoorActive(RoomSide.North, room._north);
        SetDoorActive(RoomSide.South, room._south);
        SetDoorActive(RoomSide.East, room._east);
        SetDoorActive(RoomSide.West, room._west);
    }

    public void SetDestination(RoomSide side, Transform destination, Transform cameraPoint)
    {
        RoomDoor door = GetDoor(side);

        if (door != null)
            door.SetDestination(destination, cameraPoint);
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
}
