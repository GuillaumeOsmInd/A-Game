using UnityEngine;

public interface IKeybindInteractor : IInteractor
{
    KeyCode Key { get; }
}