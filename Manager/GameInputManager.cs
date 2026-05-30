using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GGG.Tool.Singleton;
using UnityEngine.InputSystem;

public class GameInputManager : Singleton<GameInputManager>
{
    private GameInputAction _gameinputAction;

    public Vector2 Movement=>_gameinputAction.GameInput.Movement.ReadValue<Vector2>();
    public Vector2 CameraLook=>_gameinputAction.GameInput.CameraLook.ReadValue<Vector2>();
    public bool Run => _gameinputAction.GameInput.Run.phase == InputActionPhase.Performed;
    public bool Climb=> _gameinputAction.GameInput.Climb.triggered;
    public bool LAttack_Tap => _gameinputAction.GameInput.LAttack_Tap.triggered;
    public bool LAttack_Hold => _gameinputAction.GameInput.LAttack_Hold.triggered;
    public bool Parry => _gameinputAction.GameInput.Parry.phase == InputActionPhase.Performed;
    public bool Grab => _gameinputAction.GameInput.Grab.triggered;
    public bool TakeOut => _gameinputAction.GameInput.TakeOut.triggered;
    public bool Dodge => _gameinputAction.GameInput.Dodge.triggered;
    public bool Jump => _gameinputAction.GameInput.Jump.triggered;
    public bool Grapp=>_gameinputAction.GameInput.Grapp.triggered;
    public bool Task => _gameinputAction.GameInput.Task.triggered;
    public bool Bag => _gameinputAction.GameInput.Bag.triggered;

    public bool Lock => _gameinputAction.GameInput.Lock.triggered;

    public bool Recovery => _gameinputAction.GameInput.Recovery.triggered;

    public bool Crouch => _gameinputAction.GameInput.Crouch.phase == InputActionPhase.Performed;

    protected override void Awake()
    {
        base.Awake();
        _gameinputAction??=new GameInputAction();
    }

    private void OnEnable()
    {
        _gameinputAction.Enable();
    }

    private void OnDisable()
    {
        _gameinputAction.Disable();
    }
}
