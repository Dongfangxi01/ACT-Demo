using GGG.Tool;
using MieMieFrameTools;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TP_CameraControl : MonoBehaviour
{
    //相机的移动速度
    [SerializeField, Header("相机参数配置")] private float _controlSpeed;
    [SerializeField] private Vector2 _cameraVerticalMaxAngle;//限制上下看的最大角度
    [SerializeField] private float _smoothSpeed;
    private Transform _lookTarget;
    private Transform _currnetLookTarget;
    [SerializeField] private float _positionOffset;
    [SerializeField] private float _positionSmoothTime;
    private Vector3 _smoothDempVelocity = Vector3.zero;

    private Vector2 _input;
    private Vector3 _cameraRotation;
    private bool _isFinish;

    private bool _cameraLockEnemy;

    private void Awake()
    {
        _lookTarget = GameObject.FindWithTag("CameraTarget").transform;
        _currnetLookTarget=_lookTarget;
        _cameraLockEnemy=false;
    }

    private void OnEnable()
    {
        GameEventManager.MainInstance.AddEventListening<Transform,float>("设置相机目标", SetFinishTarget);
        GameEventManager.MainInstance.AddEventListening<Transform>("玩家索敌", LockEnemy);
    }

    private void OnDisable()
    {
        GameEventManager.MainInstance.RemoveEvent<Transform, float>("设置相机目标", SetFinishTarget);
        GameEventManager.MainInstance.RemoveEvent<Transform>("玩家索敌", LockEnemy);
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        Camerainput();
    }

    private void LateUpdate()
    {
        UpdateCameraRotation();
        CameraPosition();
    }

    public void Camerainput()
    {
        _input.y += GameInputManager.MainInstance.CameraLook.x * _controlSpeed;
        _input.x -= GameInputManager.MainInstance.CameraLook.y * _controlSpeed;
        _input.x = Mathf.Clamp(_input.x, _cameraVerticalMaxAngle.x, _cameraVerticalMaxAngle.y);
    }

    private void UpdateCameraRotation()
    {
        _cameraRotation = Vector3.SmoothDamp(_cameraRotation, new Vector3(_input.x, _input.y, 0f),
            ref _smoothDempVelocity,_smoothSpeed);
        transform.eulerAngles = _cameraRotation;
    }

    private void CameraPosition()
    {
        var newPosition=(((_isFinish)?_currnetLookTarget.position+_currnetLookTarget.up*0.7f: _currnetLookTarget.position) +(-transform.forward*_positionOffset));
        transform.position = Vector3.Lerp(transform.position, newPosition, DevelopmentToos.UnTetheredLerp(_positionSmoothTime));
    }

    private void SetFinishTarget(Transform trget,float time)
    {
        _isFinish=true; ;
        _currnetLookTarget = trget;
        _positionOffset = 0.1f;
        GameTimerManager.MainInstance.TryUseOneTimer(time, ResetTarget);

    }

    private void ResetTarget()
    {
        _isFinish = false;
        _positionOffset = 0.5f;
        _currnetLookTarget = _lookTarget;
    }

    private void LockEnemy(Transform enemy)
    {
        _lookTarget=enemy;
        _cameraLockEnemy = !_cameraLockEnemy;
    }
}
