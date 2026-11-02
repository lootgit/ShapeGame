
using UnityEngine;

public class ArrowMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector3 _moveOffset = new Vector3(0f, 1f, 0f);
    [SerializeField] private float _moveSpeed = 2f;

    [Header("Rotation")]
    [SerializeField] private float _rotationSpeed = 90f;

    private Vector3 _startPosition;

    private void Start()
    {
        _startPosition = transform.localPosition;
    }

    private void Update()
    {
        float movement = (Mathf.Sin(Time.time * _moveSpeed) + 1f) * 0.5f;

        transform.localPosition = _startPosition + _moveOffset * movement;

        transform.Rotate(Vector3.forward, _rotationSpeed * Time.deltaTime, Space.Self);
    }
}
