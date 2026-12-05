using System.Collections;
using UnityEngine;

public class SlidingDoorController : MonoBehaviour
{
    [Header("Door Panels")]
    [SerializeField] private Transform _leftDoor;
    [SerializeField] private Transform _rightDoor;

    [Header("Open Positions")]
    [SerializeField] private float _leftOpenDistance = 0.9f;
    [SerializeField] private float _rightOpenDistance = -0.9f;

    [Header("Animation")]
    [SerializeField] private float _animationDuration = 1.2f;

    private Vector3 _leftClosedPosition;
    private Vector3 _rightClosedPosition;

    private Coroutine _doorCoroutine;

    private bool _isOpen;

    private void Awake()
    {
        _leftClosedPosition = _leftDoor.localPosition;
        _rightClosedPosition = _rightDoor.localPosition;
    }

    public void OpenDoor()
    {
        if (_isOpen)
            return;

        if (_doorCoroutine != null)
            StopCoroutine(_doorCoroutine);

        Vector3 leftTarget = _leftClosedPosition +
                             Vector3.right * _leftOpenDistance;

        Vector3 rightTarget = _rightClosedPosition +
                              Vector3.right * _rightOpenDistance;

        _doorCoroutine = StartCoroutine(
            AnimateDoor(leftTarget, rightTarget, true)
        );
    }

    public void CloseDoor()
    {
        if (!_isOpen)
            return;

        if (_doorCoroutine != null)
            StopCoroutine(_doorCoroutine);

        _doorCoroutine = StartCoroutine(
            AnimateDoor(
                _leftClosedPosition,
                _rightClosedPosition,
                false
            )
        );
    }

    private IEnumerator AnimateDoor(
        Vector3 leftTarget,
        Vector3 rightTarget,
        bool opening)
    {
        Vector3 leftStart = _leftDoor.localPosition;
        Vector3 rightStart = _rightDoor.localPosition;

        float elapsedTime = 0f;

        while (elapsedTime < _animationDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / _animationDuration
            );

            float smoothProgress = Mathf.SmoothStep(
                0f, 1f, progress
            );

            _leftDoor.localPosition = Vector3.Lerp(
                leftStart,
                leftTarget,
                smoothProgress
            );

            _rightDoor.localPosition = Vector3.Lerp(
                rightStart,
                rightTarget,
                smoothProgress
            );

            yield return null;
        }

        _leftDoor.localPosition = leftTarget;
        _rightDoor.localPosition = rightTarget;

        _isOpen = opening;
        _doorCoroutine = null;
    }
}