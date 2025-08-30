using UnityEngine;

public class Catapult : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Rigidbody _spoon;
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private ProjectileLocation _projectileLocation;
    [SerializeField] private Vector3 _force;

    private bool _isReady;

    private void Awake() =>
        Reload();

    private void OnEnable()
    {
        _inputReader.ShootPressed += OnPressShoot;
        _inputReader.ReloadPressed += OnPressReload;
    }

    private void OnDisable()
    {
        _inputReader.ShootPressed -= OnPressShoot;
        _inputReader.ReloadPressed -= OnPressReload;
    }

    private void OnPressShoot()
    {
        _spoon.AddForce(_force);
        _isReady = false;
    }

    private void OnPressReload() =>
        Reload();

    private void Reload()
    {
        if (_isReady)
            return;

        Instantiate(_projectilePrefab, _projectileLocation.transform.position, Quaternion.identity);
        _isReady = true;
    }
}