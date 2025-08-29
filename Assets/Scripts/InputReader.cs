using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const KeyCode Push = KeyCode.Space;
    private const KeyCode Shot = KeyCode.E;
    private const KeyCode Reload = KeyCode.R;

    public event Action PushPressed;
    public event Action ShotPressed;
    public event Action ReloadPressed;

    private void Update()
    {
        Read(Push, PushPressed);
        Read(Shot, ShotPressed);
        Read(Reload, ReloadPressed);
    }

    private void Read(KeyCode key, Action action)
    {
        if (Input.GetKeyDown(key))
            action?.Invoke();
    }
}