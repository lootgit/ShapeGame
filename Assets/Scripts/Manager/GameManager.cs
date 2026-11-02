
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private RoomGenerator _roomGenerator;

    private void Start()
    {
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
}
