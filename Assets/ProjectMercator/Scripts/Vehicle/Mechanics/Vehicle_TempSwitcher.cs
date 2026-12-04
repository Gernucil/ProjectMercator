using UnityEngine;

public class Vehicle_TempSwitcher : MonoBehaviour, IMouseInteractable
{
    [SerializeField] private Transform _zeroDistanceLimiter;
    [SerializeField] private Transform _firstDistanceLimiter;
    [SerializeField] private Transform _regulator;
    [SerializeField] private float _sensivity;
    [SerializeField] private float _currentPosition;

    private float _minX;
    private float _maxX;

    private void Awake()
    {
        _minX = Mathf.Min(_zeroDistanceLimiter.position.x, _firstDistanceLimiter.position.x);
        _maxX = Mathf.Max(_zeroDistanceLimiter.position.x, _firstDistanceLimiter.position.x);
        _currentPosition = Mathf.Clamp(_regulator.position.x, _minX, _maxX);
    }

    public void MouseInteract(Vector2 mouseDelta)
    {
        _currentPosition = Mathf.Clamp(
            _currentPosition + -mouseDelta.x * _sensivity,
            _minX, _maxX);

        Vector3 p = _regulator.position;
        _regulator.position = new Vector3(_currentPosition, p.y, p.z);
    }


    public void MouseEnter(Vector2 mousePositionEnter) { }
    public void MouseExit(Vector2 mousePositionExit) { }
}
