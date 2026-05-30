using GGG.Tool;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerClimbControl : MonoBehaviour
{
    private Animator _animator;

    [SerializeField, Header("检测")] private float _delectionDistance;
    [SerializeField] private LayerMask _delectionLayer;
    private RaycastHit _hit;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        CharacterClimbinput();
    }

    private bool CanClimb()
    {
        return Physics.Raycast(transform.position + (transform.up * 0.5f), transform.forward, out _hit, _delectionDistance,
            _delectionLayer, QueryTriggerInteraction.Ignore);
        
    }

    private void CharacterClimbinput()
    {
        if (!CanClimb()) return;

        if (GameInputManager.MainInstance.Climb&&_animator.AnimationAtTag("Climb"))
        {
            //先去获取检测到的墙体信息
            var i=_hit.collider.transform.position.y-transform.position.y;
            var j = i + _hit.collider.bounds.extents.y;

            var position=Vector3.zero;
            var rotation = Quaternion.LookRotation(-_hit.normal);
            position.Set(_hit.point.x,j,_hit.point.z);

            switch (_hit.collider.tag)
            {
                case "中等高墙":
                    ToCallEvent(position,rotation);
                    _animator.CrossFade("爬中等高墙",0f,0,0f);
                    break;
                case "高墙":
                    ToCallEvent(position, rotation);
                    _animator.CrossFade("爬高墙", 0f, 0, 0f);
                    break;
            }

        }
    }

    private void ToCallEvent(Vector3 position, Quaternion rotation)
    {
        GameEventManager.MainInstance.CallEvent("SetAnimationmatchInfo", position,rotation);
        GameEventManager.MainInstance.CallEvent("EnableCharacterGravity",false);
    }
}
