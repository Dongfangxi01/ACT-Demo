using GGG.Tool;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace NB_FGT.Movemrnt
{
    [RequireComponent(typeof(CharacterController))]//自动给角色控制器
    public abstract class CharacterMmovementControlBase : MonoBehaviour
    {
        protected CharacterController _control;
        protected Animator _animator;

        protected Vector3 _moveDirection;

        //地面检测
        [SerializeField]protected bool _characterisOnGround;//检测标识符
        [SerializeField,Header("地面检测")]protected float _groundDetectionPositionOffset;//偏移
        [SerializeField] protected float _detectionRang;//检测范围
        [SerializeField] protected LayerMask _whatIsGround;//检测层级
        private Vector3 delectionPosition;

        //重力
        protected readonly float CharacterGravity=-9.8f;//readonly只读
        [SerializeField] protected float _characterVerticalVelocity;//可以用来更新角色Y轴的速度，可以应用于重力和跳跃高度
        protected float _fallOutDeltaTime;
        protected float _fallOutTime=0.15f;//防止角色下楼梯鬼畜一下，比如播放下跌落动画
        protected readonly float _characterVerticalMaxVelocity = 54f;//角色在低于这个值时，才需要应用重力
        protected Vector3 _characterVerticalDirection;//角色Y轴的移动方向，因为是通过CC的Move函数实现重力，所以把_cahracterVerticalDirection，应用到向量的Y值里面去更新
        [SerializeField] protected bool _isEnableGravity;

        protected Vector3 _airborneHorizontalVelocity; // 空中水平速度

        protected virtual void Awake()
        {
            _control = GetComponent<CharacterController>();
            _animator = GetComponent<Animator>();
        }

        protected virtual void OnEnable()
        {
            GameEventManager.MainInstance.AddEventListening<bool>("EnableCharacterGravity", EnableCharacterGravity);
        }

        protected virtual void OnDisable()
        {
            GameEventManager.MainInstance.RemoveEvent<bool>("EnableCharacterGravity", EnableCharacterGravity);
        }

        protected virtual void Start()
        {
            _fallOutDeltaTime = _fallOutTime;
            _isEnableGravity=true;
        }

        protected virtual void Update()
        {
            SetCharacterGracity();
            UpdateCharacterGravity();
            UpdateAirborneHorizontalMovement(); // 新增：处理空中水平移动
        }


        protected virtual void OnAnimatorMove()
        {
            _animator.ApplyBuiltinRootMotion();
            UpdateCharacterMovedirecyion(_animator.deltaPosition);
        }

        //地面检测
        private bool GroundDelection()
        {
            delectionPosition=new Vector3(transform.position.x,y:
                transform.position.y- _groundDetectionPositionOffset,transform.position.z);//检测中心点

            return Physics.CheckSphere(delectionPosition, _detectionRang, _whatIsGround, QueryTriggerInteraction.Ignore);//忽略触发器
        }

        //重力
        private void SetCharacterGracity()
        {
            _characterisOnGround = GroundDelection();

            if (_characterisOnGround)
            {
                /*
                 *1.如果角色现在在地面上，那么我们重置这个FallOutTime
                 *2.重置角色垂直速度
                 */
                _fallOutDeltaTime= _fallOutTime;
                if (_characterVerticalVelocity < 0f)
                {
                    _characterVerticalVelocity = -2f;//如果这里不固定死，会一直累积，那么第二次跳跃或者高处跌落，那么下降速度会很快，不会从慢到快
                    //固定-2，那么第二次从高处跌落，那么垂直速度从-2开始计算
                    //非固定，在地面还一直在累计，-100或者其他，此时从高出跌落，那么垂直速度从-500开始
                }
            }
            else
            {
                //不在地面
                if (_fallOutDeltaTime > 0)
                {
                    _fallOutDeltaTime-=Time.deltaTime;//等待0.15秒，帮助角色从较低的高度差下落
                }
                else
                {
                    //说明角色还没有落地，可能不是下楼梯，那么就需要播放下落动画，值可更改
                    _animator.CrossFade("空中", 0.1f);

                    _animator.SetTrigger("JumpEnd");
                }

                if (_characterVerticalVelocity < _characterVerticalMaxVelocity&& _isEnableGravity)
                {
                    _characterVerticalVelocity+=CharacterGravity*Time.deltaTime;
                }
            }
        }

        private void UpdateCharacterGravity()
        {
            if(!_control.enabled) return;
            if (!_isEnableGravity) return;

            _characterVerticalDirection.Set(0f, _characterVerticalVelocity, 0f);//x,z使角色的移动负责的
            _control.Move(_characterVerticalDirection*Time.deltaTime);
        }

        //坡道检测
        private Vector3 SlopResetDirection(Vector3 moveDirection)
        {
            //检测角色是否在坡上移动，防止角色在下拨速度过快时变成弹力球
            if(Physics.Raycast(transform.position+(transform.up*5f),Vector3.down,out var hit,
                _control.height*.85f,(int)_whatIsGround,QueryTriggerInteraction.Ignore))
            {
                if (Vector3.Dot(Vector3.up, hit.normal) != 0)//点积==0，说明两个向量时垂直的，浮点值不会完全相等
                {
                    return moveDirection = Vector3.ProjectOnPlane(moveDirection, hit.normal);
                }
            }
            return moveDirection;
        }

        private void UpdateCharacterMovedirecyion(Vector3 direction)
        {
            if (!_control.enabled) return;

            _moveDirection = SlopResetDirection(direction);
            _control.Move(direction*Time.deltaTime);
        }

        private void OnDrawGizmos()
        {
            var delectionPosition = new Vector3(transform.position.x, y:
                transform.position.y - _groundDetectionPositionOffset, transform.position.z);//检测中心点

            Gizmos.DrawWireSphere(delectionPosition,_detectionRang);
        }

        private void EnableCharacterGravity(bool enable)
        {
            _isEnableGravity= enable;
            _characterVerticalVelocity = (enable) ? -2f : 0f;
        }

        private void UpdateAirborneHorizontalMovement()
        {
            if (!_characterisOnGround && _airborneHorizontalVelocity != Vector3.zero)
            {
                // 在空中且有人为设定的水平速度时，直接移动
                _control.Move(_airborneHorizontalVelocity * Time.deltaTime);
                // 可选：逐渐衰减水平速度（空气阻力）
                _airborneHorizontalVelocity *= 0.98f;
            }
        }

        // 提供一个方法供子类设置空中水平速度
        protected void SetAirborneHorizontalVelocity(Vector3 velocity)
        {
            _airborneHorizontalVelocity = velocity;
        }
    }
}