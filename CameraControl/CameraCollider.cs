using GGG.Tool;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCollider : MonoBehaviour
{
    /*
     * 有一个最小值和一个最大值，偏移量
     * Layer障碍物层级
     */

    [SerializeField, Header("最大最小偏移量")] private Vector2 _maxDistanceOffset;
    [SerializeField, Header("检查测层级"), Space(10)]
    private LayerMask _whatIsWall;

    [SerializeField, Header("射线长度"), Space(10)]
    private float _detectionDistance;

    [SerializeField, Header("碰撞移动平滑时间"), Space(10)]
    private float _colliderSmoothTime;

    //开始的时候。保存一下起始点和起始的偏移量
    private Vector3 _originPosition;
    private float _originOffsetDistance;

    private Transform _mainCamera;

    private void Awake()
    {
        _mainCamera=Camera.main.transform;
    }

    private void Start()
    {
        _originPosition = transform.localPosition.normalized;
        _originOffsetDistance = _maxDistanceOffset.y;
    }

    private void LateUpdate()
    {
        UpdateCamerraColloder();
    }

    private void UpdateCamerraColloder()
    {
        var detectionDirection = transform.TransformPoint(_originPosition * _detectionDistance);
        if(Physics.Linecast(transform.position, detectionDirection, 
            out var hit, _whatIsWall, QueryTriggerInteraction.Ignore))
        {
            //如果打到东西
            _originOffsetDistance = Mathf.Clamp(hit.distance * .8f, _maxDistanceOffset.x, _maxDistanceOffset.y);
        }
        else
        {
            _originOffsetDistance = _maxDistanceOffset.y;
        }
        _mainCamera.localPosition = Vector3.Lerp(_mainCamera.localPosition, _originPosition*(_originOffsetDistance - 0.1f),
            DevelopmentToos.UnTetheredLerp(_colliderSmoothTime));
    }
}
