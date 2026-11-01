
using UnityEngine;
using System.Collections;

public class RoomCameraTransition : MonoBehaviour
{
    public static RoomCameraTransition Instance;

    [SerializeField] private float _transitionDuration = 0.6f;

    private Coroutine _transitionCoroutine;

    private void Awake()
    {
        Instance = this;
    }

    public void MoveTo(Transform target)
    {
        if (target == null)
        {
            Debug.LogError("Camera target is NULL!");
            return;
        }

        Debug.Log("Moving camera to: " + target.position);

        if (_transitionCoroutine != null)
            StopCoroutine(_transitionCoroutine);

        _transitionCoroutine = StartCoroutine(Transition(target));
    }

    public void SnapTo(Transform target)
    {
        if (target == null)
            return;

        if (_transitionCoroutine != null)
            StopCoroutine(_transitionCoroutine);

        transform.SetPositionAndRotation(target.position, target.rotation);

        _transitionCoroutine = null;
    }

    private IEnumerator Transition(Transform target)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        float elapsed = 0f;

        while (elapsed < _transitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / _transitionDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(startPosition, target.position, t);

            transform.rotation = Quaternion.Slerp(startRotation, target.rotation, t);

            yield return null;
        }

        transform.SetPositionAndRotation(target.position, target.rotation);

        _transitionCoroutine = null;
    }
}
