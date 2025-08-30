using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const KeyCode CommandPush = KeyCode.Space;
    private const KeyCode CommandShoot = KeyCode.E;
    private const KeyCode CommandReload = KeyCode.R;

    public event Action PushPressed;
    public event Action ShootPressed;
    public event Action ReloadPressed;

    private void Update()
    {
        Read(CommandPush, PushPressed);
        Read(CommandShoot, ShootPressed);
        Read(CommandReload, ReloadPressed);
    }

    private void Read(KeyCode key, Action action)
    {
        if (Input.GetKeyDown(key))
            action?.Invoke();
    }
}