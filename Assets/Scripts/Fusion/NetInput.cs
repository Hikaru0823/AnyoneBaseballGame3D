using Fusion;
using UnityEngine;

public enum InputButton
{
    Jump,
    Dash,
    Attack,
    ChangeFPS,
}

public struct NetInput : INetworkInput
{
    public NetworkButtons buttons;
    public Vector2 direction;
    public Vector2 lookdelta;
}
