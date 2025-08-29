using UnityEngine;

public class Swing : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Rigidbody _seat;
    [SerializeField] private Vector3 _force;

    private void OnEnable() =>
        _inputReader.PushPressed += OnPush;

    private void OnDisable() =>
        _inputReader.PushPressed -= OnPush;

    private void OnPush() =>
        _seat.AddForce(_force);
}