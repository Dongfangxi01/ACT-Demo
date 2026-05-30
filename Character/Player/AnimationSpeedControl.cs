using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationSpeedControl : MonoBehaviour
{
    private Animator _animator;
    public string _speedParameterName = "SpeedCurve";

    private void Start()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        float _currentSpeed = _animator.GetFloat(_speedParameterName);
        _animator.speed= _currentSpeed;
    }
}
