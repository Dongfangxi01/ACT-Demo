using GGG.Tool;
using MieMieFrameTools;
using NB_FGT.Combat;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

namespace NB_FGT.Movemrnt
{
    public class PlayerMovementControl : CharacterMmovementControlBase
    {
        private float _rotationAngle;
        private float _angleVelocity = 0f;
        [SerializeField]private float _rotationSmoothTime;
        private Transform _mainCamera;

        private float _nextFootTime;
        [SerializeField] private float _slowFootTime;
        [SerializeField] private float _fastFootTime;

        [SerializeField] private bool _isLockEnemy;

        //角色的目标朝向
        private Vector3 _characterTargetDirection;

        [SerializeField] protected float _jumpHeight = 3f; //跳跃高度

        private PlayerCombatControl _playerCombatControl;

        protected override void OnEnable()
        {
            base.OnEnable();

            GameEventManager.MainInstance.AddEventListening("玩家索敌移动", LockEnemy);
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            GameEventManager.MainInstance.RemoveEvent("玩家索敌移动", LockEnemy);
        }

        protected override void Awake()
        {
            base.Awake();
            _isLockEnemy = false;
            _mainCamera =Camera.main.transform;
            _playerCombatControl = GetComponent<PlayerCombatControl>();
        }

        protected override void Update()
        {
            base.Update();
        }

        private void LateUpdate()
        {
            PlayerMoveInput();
            //UpadteAnimation();
            //CharacterRotationControl();
        }

        //走 跑 躲避 跳 防御 蹲
        private void PlayerMoveInput()
        {
            if (!_characterisOnGround) return;

            _animator.SetBool(AnimationID.HasInputID, GameInputManager.MainInstance.Movement != Vector2.zero);

            if (!_isLockEnemy)
            {
                _animator.SetFloat(AnimationID.LockID, 0f);

                #region 蹲
                //判断是否按了蹲
                if (GameInputManager.MainInstance.Crouch)
                {
                    if (_animator.AnimationAtTag("Jump")) return;

                    if (_animator.AnimationAtTag("Attack"))
                    {
                        if(_animator.GetFloat("StateCurve")<=1f|| _animator.GetFloat("StateCurve") >= 2f)
                        {
                            _animator.SetTrigger("BackCrouch");
                            _animator.SetBool(AnimationID.CrouchID, true);
                        }
                    }
                    else
                    {
                        _animator.SetBool(AnimationID.CrouchID, true);
                    }   
                }
                else
                {
                    _animator.SetBool(AnimationID.CrouchID, false);
                }

                #endregion

                #region 跳
                if (GameInputManager.MainInstance.Jump)
                {
                    if (_animator.AnimationAtTag("Jump")) return;
                    if (_animator.AnimationAtTag("Dodge")) return;

                    Vector3 beforeJump = _control.velocity;
                    // 保留水平速度（x和z），但将y设为0，因为垂直速度单独处理
                    Vector3 horizontalVel = new Vector3(beforeJump.x, 0f, beforeJump.z);
                    SetAirborneHorizontalVelocity(horizontalVel);

                    _characterVerticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * CharacterGravity);
                    _animator.CrossFade("起跳", 0.1f);
                }
                #endregion

                #region 翻滚

                if (GameInputManager.MainInstance.Dodge)
                {
                    if (_animator.AnimationAtTag("Dodge")) return;
                    if (_animator.AnimationAtTag("Jump")) return;

                    if (_animator.AnimationAtTag("Attack"))
                    {
                        if (_animator.GetFloat("StateCurve") >= 2f)
                        {
                            _animator.CrossFade("闪避", 0.1f, 0, 0f);
                        }
                    }
                    else if (_animator.AnimationAtTag("Hit"))
                    {
                        if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.3f)
                        {
                            _animator.CrossFade("闪避", 0.1f, 0, 0f);
                        }
                    }
                    else
                    {
                        _animator.CrossFade("闪避", 0.1f, 0, 0f);
                    }
                }
                

                #endregion

                #region 移动

                if (_animator.GetBool(AnimationID.HasInputID))
                {
                    _animator.SetFloat(AnimationID.VerticalID, 1f);

                    if (_animator.AnimationAtTag("Attack"))
                    {
                        if (_animator.GetFloat("StateCurve") >= 2f)
                        {
                            _animator.SetTrigger("BackMove");
                        }
                    }

                    if (_animator.AnimationAtTag("Hit"))
                    {
                        if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.5f)
                        {
                            _animator.SetTrigger("BackMove");
                        }
                    }

                    
                    if (GameInputManager.MainInstance.Run)
                    {
                        _animator.SetFloat(AnimationID.MovementID, 1f, 0.1f, Time.deltaTime);
                    }
                    else
                    {
                        _animator.SetFloat(AnimationID.MovementID, .5f, 0.1f, Time.deltaTime);
                    }

                    //转向角度计算
                    if (_animator.GetBool(AnimationID.HasInputID))
                    {
                        _rotationAngle = Mathf.Atan2(GameInputManager.MainInstance.Movement.x,
                        GameInputManager.MainInstance.Movement.y) * Mathf.Rad2Deg + _mainCamera.eulerAngles.y;
                    }

                    //执行转向
                    if (_animator.GetBool(AnimationID.HasInputID) && (_animator.AnimationAtTag("Motion") ||
                        _animator.AnimationAtTag("Crouch") ||
                        _animator.AnimationAtTag("Parry")))
                    {
                        transform.eulerAngles = Vector3.up * Mathf.SmoothDampAngle(transform.eulerAngles.y, _rotationAngle
                        , ref _angleVelocity, _rotationSmoothTime);
                    }
                }
                else//没输入，归零
                {
                    _animator.SetFloat(AnimationID.MovementID, 0f, 0.25f, Time.deltaTime);
                }
                #endregion
            }
            else if(_isLockEnemy)
            {
                _animator.SetFloat(AnimationID.LockID, 1f);

                #region 蹲
                //判断是否按了蹲
                if (GameInputManager.MainInstance.Crouch)
                {
                    if (_animator.AnimationAtTag("Jump")) return;

                    if (_animator.AnimationAtTag("Attack"))
                    {
                        if (_animator.GetFloat("StateCurve") <= 1f || _animator.GetFloat("StateCurve") >= 2f)
                        {
                            _animator.SetTrigger("BackCrouch");
                            _animator.SetBool(AnimationID.CrouchID, true);
                        }
                    }
                    else
                    {
                        _animator.SetBool(AnimationID.CrouchID, true);
                    }
                }
                else
                {
                    _animator.SetBool(AnimationID.CrouchID, false);
                }

                #endregion

                #region 跳
                if (GameInputManager.MainInstance.Jump)
                {
                    if (_animator.AnimationAtTag("Jump")) return;
                    if (_animator.AnimationAtTag("Dodge")) return;

                    Vector3 beforeJump = _control.velocity;
                    // 保留水平速度（x和z），但将y设为0，因为垂直速度单独处理
                    Vector3 horizontalVel = new Vector3(beforeJump.x, 0f, beforeJump.z);
                    SetAirborneHorizontalVelocity(horizontalVel);

                    _characterVerticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * CharacterGravity);
                    _animator.CrossFade("起跳", 0.1f);
                }
                #endregion

                #region 翻滚

                if (GameInputManager.MainInstance.Dodge)
                {
                    if (_animator.AnimationAtTag("Dodge")) return;
                    if (_animator.AnimationAtTag("Jump")) return;

                    if (_animator.AnimationAtTag("Attack"))
                    {
                        if (_animator.GetFloat("StateCurve") >= 2f)
                        {
                            _animator.CrossFade("闪避", 0.1f, 0, 0f);
                        }
                    }
                    else if (_animator.AnimationAtTag("Hit"))
                    {
                        if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.3f)
                        {
                            _animator.CrossFade("闪避", 0.1f, 0, 0f);
                        }
                    }
                    else
                    {
                        _animator.CrossFade("闪避", 0.1f, 0, 0f);
                    }
                }


                #endregion

                if (_animator.GetBool(AnimationID.HasInputID))
                {
                    if (_animator.AnimationAtTag("Attack"))
                    {
                        if (_animator.GetFloat("StateCurve") >= 2f)
                        {
                            _animator.SetTrigger("BackMove");
                        }
                    }

                    if (_animator.AnimationAtTag("Hit"))
                    {
                        if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.5f)
                        {
                            _animator.SetTrigger("BackMove");
                        }
                    }

                    // 先判断是否按了 Run
                    if (GameInputManager.MainInstance.Run)
                    {
                        _animator.SetFloat(AnimationID.MovementID, 1f, 0.25f, Time.deltaTime);
                    }
                    else
                    {
                        _animator.SetFloat(AnimationID.MovementID, .5f, 0.25f, Time.deltaTime);
                    }

                    _animator.SetFloat(AnimationID.HorizontalID, GameInputManager.MainInstance.Movement.x, 0.25f, Time.deltaTime);
                    _animator.SetFloat(AnimationID.VerticalID, GameInputManager.MainInstance.Movement.y, 0.25f, Time.deltaTime);
                }
                else//没输入，归零
                {
                    _animator.SetFloat(AnimationID.HorizontalID, 0f, 0.25f, Time.deltaTime);
                    _animator.SetFloat(AnimationID.VerticalID, 0f, 0.25f, Time.deltaTime);
                    _animator.SetFloat(AnimationID.MovementID, 0f, 0.25f, Time.deltaTime);
                }
            }
        }

        //private void CharacterRotationControl()
        //{
        //    if (!_characterisOnGround) return;
        //    if (_isLockEnemy) return;

        //    if (_animator.GetBool(AnimationID.HasInputID))
        //    {
        //        _rotationAngle = Mathf.Atan2(GameInputManager.MainInstance.Movement.x,
        //        GameInputManager.MainInstance.Movement.y) * Mathf.Rad2Deg + _mainCamera.eulerAngles.y;
        //    }

        //    if (_animator.GetBool(AnimationID.HasInputID) && _animator.AnimationAtTag("Motion"))
        //    {
        //        transform.eulerAngles = Vector3.up * Mathf.SmoothDampAngle(transform.eulerAngles.y, _rotationAngle
        //        , ref _angleVelocity, _rotationSmoothTime);

        //        _characterTargetDirection = Quaternion.Euler(0f, _rotationAngle, 0f) * Vector3.forward;//拿到我们要转向的方向
        //    }
        //}

        //private void UpadteAnimation()
        //{
        //    if(!_characterisOnGround) return;

        //    _animator.SetBool(AnimationID.HasInputID, GameInputManager.MainInstance.Movement != Vector2.zero);

        //    if (_animator.GetBool(AnimationID.HasInputID))
        //    {
        //        if (_isLockEnemy)
        //        {
        //            _animator.SetFloat(AnimationID.LockID, 1f);
        //            _animator.SetFloat(AnimationID.HorizontalID,GameInputManager.MainInstance.Movement.x,0.25f, Time.deltaTime);
        //            _animator.SetFloat(AnimationID.VerticalID, GameInputManager.MainInstance.Movement.y, 0.25f, Time.deltaTime);
        //        }
        //        else
        //        {
        //            _animator.SetFloat(AnimationID.LockID, 0f);
        //        }

        //        if (GameInputManager.MainInstance.Run)
        //        {
        //            _animator.SetBool(AnimationID.RunID, true);
        //        }

        //        _animator.SetFloat(AnimationID.MovementID, (_animator.GetBool(AnimationID.RunID) ?
        //            2f:GameInputManager.MainInstance.Movement.sqrMagnitude), 0.25f, Time.deltaTime);
        //        SetCharacterFootSound();
        //    }
        //    else
        //    {
        //        _animator.SetFloat(AnimationID.MovementID, 0f, 0.25f, Time.deltaTime);
        //        if (_animator.GetFloat(AnimationID.MovementID) < 0.2f)
        //        {
        //            _animator.SetBool(AnimationID.RunID, false);
        //        }
        //    }
        //}

        private void SetCharacterFootSound()
        {
            if (_characterisOnGround && _animator.GetFloat(AnimationID.MovementID) 
                > .01f && _animator.AnimationAtTag("Motion"))
            {
                _nextFootTime-= Time.deltaTime;
                if( _nextFootTime < 0f)
                {
                    PlayFootSound();
                }
            }
            else
            {
                _nextFootTime = 0f;
            }
        }

        private void PlayFootSound()
        {
            //播放脚步声
            GamePoolManager.MainInstance.TryGetPoolItem("FOOTSound", transform.position, Quaternion.identity);
            _nextFootTime = (_animator.GetFloat(AnimationID.MovementID) > 1.1f ? _fastFootTime : _slowFootTime);
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            Rigidbody rig;
            if(hit.transform.TryGetComponent(out rig))
            {
                rig.AddForce(transform.forward*20f,ForceMode.Force);
            }
        }

        private void LockEnemy()
        {
            _isLockEnemy=!_isLockEnemy;
        }

        
    }
}