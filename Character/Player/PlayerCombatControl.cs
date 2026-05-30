using Cinemachine;
using GGG.Tool;
using MieMieFrameTools;
using NB_FGT.Combodata;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Timeline;

namespace NB_FGT.Combat{
    public class PlayerCombatControl : CharacterCombatBase
    {
        private Transform _CamreaGameObject;
        public GameObject _freeCamera;
        private PlayableDirector _playableDirector;
        private TimelineAsset _finishTimelineAsset;
        

        [SerializeField, Header("攻击检测")]
        private Vector3 _detectionDirection;//检测方向
        [SerializeField] private float _detectionRang;
        [SerializeField] private float _detectionDistance;
        [SerializeField] private LayerMask _enemyLayer;

        private Collider[] _units;
        private bool _activeEnemyDetection;

        [SerializeField, Header("前刺")] protected CharacterComboSO _thornCombo;
        [SerializeField, Header("反斩")] protected CharacterComboSO _counterSlashCombo;

        [SerializeField, Header("处决")] protected CharacterComboSO _finishCombo;
        [SerializeField] protected int _finishComboIndex;
        [SerializeField] protected bool _canFinish;
        [SerializeField] protected bool _canParry;

        [SerializeField] protected bool _isLockEnemy;
        [SerializeField] public bool _canAttackInput;

        protected bool _isCounterAttack;
        private float _maxColdTime;

        private void OnEnable()
        {
            GameEventManager.MainInstance.AddEventListening<bool>("激活处决", EnableFinishEventHandle);
            GameEventManager.MainInstance.AddEventListening("退出等待处决", EnemyExitWaitFinish);
            GameEventManager.MainInstance.AddEventListening<Transform>("敌人死亡", CheckAndRemoveEnemy);
            GameEventManager.MainInstance.AddEventListening("弹反反击", SetCounterAttackTime);
        }

        private void OnDisable()
        {
            GameEventManager.MainInstance.RemoveEvent<bool>("激活处决", EnableFinishEventHandle);
            GameEventManager.MainInstance.RemoveEvent("退出等待处决", EnemyExitWaitFinish);
            GameEventManager.MainInstance.RemoveEvent<Transform>("敌人死亡", CheckAndRemoveEnemy);
            GameEventManager.MainInstance.RemoveEvent("弹反反击", SetCounterAttackTime);
        }

        protected override void Awake()
        {
            base.Awake();
            _playableDirector=GetComponent<PlayableDirector>();
            if (Camera.main != null) _CamreaGameObject = Camera.main.transform;
            
            // 自动查找自由相机（标签为 "FreeCamera" 的对象）
            if (_freeCamera == null)
            {
                GameObject foundCamera = GameObject.FindWithTag("FreeCamera");
                if (foundCamera != null)
                {
                    _freeCamera = foundCamera;
                }
            }
            _canParry = true;
            _isCounterAttack = false;
            _canAttackInput = true;
        }

        private void Start()
        {
            _canFinish = false;
            _activeEnemyDetection = true;
        }
        protected override void Update()
        {
            base.Update();

            SwitchGetEnemy();
            PlayerRecoveryInput();
            LockEnemyInput();
            CharacterBaseAttackInput();
            CharacterFinishAttackInput();
            FinishMatchPosition();
            LookAtTarget();
            ClearEnemy();
            CheckEnemyIsDie();
            OnAttackEnd();
        }

        private bool CanBaseAttackInput()
        {
            //角色正在挨揍
            //格挡、处决
            if (_animator.AnimationAtTag("Hit")) return false;
            if (_animator.AnimationAtTag("Parry")) return false;
            if (_animator.AnimationAtTag("Finish")) return false;
            if (_animator.AnimationAtTag("Bounced")) return false;
            if(_canAttackInput == false) return false;

            return true;
        }

        #region 位置同步
        
        //处决动画位置同步
        protected override void FinishMatchPosition()
        {
            if (_animator.AnimationAtTag("Finish") && _currentEnemy != null)
            {
                transform.rotation = Quaternion.LookRotation(-_currentEnemy.forward);
                if (!_animator.isMatchingTarget && !_animator.IsInTransition(0))//不在匹配状态
                {
                    _animator.MatchTarget(_currentEnemy.position +
                        (-transform.forward * _finishCombo.TryGetComboVerticalPositionOffset(_finishComboIndex))
                        + (transform.right * _finishCombo.TryGetComboHorizontalPositionOffset(_finishComboIndex)), Quaternion.identity,
                        AvatarTarget.Body, new MatchTargetWeightMask(Vector3.one, 0f), 0f, 0.2f);
                }
            }
        }

        #endregion

        #region 检测

        private void DetectionTarget()
        {
            if (Physics.SphereCast(transform.position + (transform.up * .7f), _detectionRang,
                _detectionDirection,out var hit, _detectionDistance, 1<<8, QueryTriggerInteraction.Ignore))
            {
                //进入大括号，说明检测到了某个敌人
                _currentEnemy = hit.collider.transform;
            }
        }

        #region 范围检测

        //以玩家为中心，取自定义一个半径圆范围内获取敌人
        //在当前玩家没有目标的时候，取距离最近的敌人为目标
        //自选1.当前有目标，不再更新目标，直到当前目标消失或距离太远。
        //2.当前目标只要大于了一定距离就更新目标
        private void GetNearUnit()
        {
            if (_isLockEnemy) return;
            //if (_animator.GetFloat(AnimationID.MovementID) > .02f) return;
            if (!_activeEnemyDetection) return;
            if (_currentEnemy != null && DevelopmentToos.DistanceForTarget(_currentEnemy, transform) < _detectionRang) return;
            _units = Physics.OverlapSphere(transform.position + (transform.up * .7f), _detectionRang,
                _enemyLayer, QueryTriggerInteraction.Ignore);
        }

        private void GetOneEnemyUnit()
        {
            if(_isLockEnemy) return;
            if (_units.Length==0) return;
            //if (_currentEnemy != null && DevelopmentToos.DistanceForTarget(_currentEnemy, transform) < 1.5f) return;
            if (_animator.AnimationAtTag("Finish")) return;
            if (!_activeEnemyDetection) return;
            //if (_animator.GetFloat(AnimationID.MovementID) > .02f) return;

            Transform temp_Enemy = null;
            var distance = Mathf.Infinity;
            foreach(var e in _units)
            {
                //依次遍历作比较，选择最近的作为当前敌人
                var dis = DevelopmentToos.DistanceForTarget(e.transform, transform);
                if (dis < distance)
                {
                    temp_Enemy = e.transform;
                    distance = dis;
                }
            }
            _currentEnemy = temp_Enemy!=null?temp_Enemy: _currentEnemy;
            _canFinish = false;
        }

        private void ClearEnemy()
        {
            if(_currentEnemy==null) return;
            
            // 如果锁定了敌人，不因为距离而丢失目标
            if (_isLockEnemy) return;
            
            if (_animator.GetFloat(AnimationID.MovementID) > .02f&&
                DevelopmentToos.DistanceForTarget(_currentEnemy,transform)>3f)
            {
                _currentEnemy = null;
                _canFinish = false;
            }
        }

        #endregion

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireSphere(transform.position + (transform.up * .7f)+
                (_detectionDirection*_detectionDistance), _detectionRang);
        }
         
        private void UpdateDetectionDirection()
        {
            _detectionDirection = (_CamreaGameObject.forward * GameInputManager.MainInstance.Movement.y)
                +(_CamreaGameObject.right*GameInputManager.MainInstance.Movement.x);

            _detectionDirection.Set(_detectionDirection.x, 0f, _detectionDirection.z);
            _detectionDirection= _detectionDirection.normalized;
        }

        #endregion

        #region 角色基础攻击输入

        protected override void CharacterBaseAttackInput()
        {
            // 先处理松开格挡的情况（确保一定会执行）
            if (!GameInputManager.MainInstance.Parry)
            {
                _animator.SetBool(AnimationID.ParryID, false);
            }

            if (!CanBaseAttackInput()) return;

            if (GameInputManager.MainInstance.LAttack_Tap)//正常的攻击输入逻辑
            {
                if (_animator.AnimationAtTag("Dodge")&&_animator.GetCurrentAnimatorStateInfo(0).normalizedTime<0.8f) return;
                 
                if (_currentCombo != null && _currentCombo.TryGetCurrentAction(_currentComboIndex).HasNextLATKCombo)
                {
                    //有，拿到后，替换当前招式
                    ChangeComboData(_currentCombo.TryGetCurrentAction(_currentComboIndex).TryGetNextLATKCombo);
                    ExecteComboAction();
                }
                else
                {
                    //直接使用基础轻攻击组合技
                    if (_currentCombo != _baseComba)
                        ChangeComboData(_baseComba);
                    ExecteComboAction();
                }
            }else if (GameInputManager.MainInstance.LAttack_Hold&&_isCounterAttack)
            {
                if (_currentCombo != _thornCombo)
                    ChangeComboData(_thornCombo);
                ExecteComboAction();
                GameTimerManager.MainInstance.TryUseOneTimer(1f, ResetCounterAttack);
            }
            else if (GameInputManager.MainInstance.Parry)
            {
                if (_animator.AnimationAtTag("Finishhit")) return;
                if (!_canParry) return;

                if (_canParry)
                {
                    _canParry=false;

                    GameTimerManager.MainInstance.TryUseOneTimer(0.5f, ResetParry);
                }

                if (_animator.AnimationAtTag("Attack"))
                {
                    if (_animator.GetFloat("StateCurve") <= 1f || _animator.GetFloat("StateCurve") >= 2f)
                    {
                        _animator.SetTrigger("BackBlock");
                    }
                }
                else if (_animator.AnimationAtTag("Hit"))
                {
                    _animator.SetTrigger("BackBlock");
                }
                else if (_animator.AnimationAtTag("Bounced"))
                {
                    if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f)
                    {
                        _animator.SetTrigger("BackBlock");
                    }
                }
                else
                {
                    _animator.SetBool(AnimationID.ParryID, true);
                }
            }
            else if(GameInputManager.MainInstance.LAttack_Hold&& GameInputManager.MainInstance.Parry)
            {
                //使用武技
            }
        }

        #endregion

        #region 处决

        private bool CanFinishAttack()//是否允许执行特殊攻击
        {
            if(_animator.AnimationAtTag("Finish")) return false;
            if(_currentEnemy == null) return false; 
            if(!_canFinish) return false;

            return true;
        }

        private void CharacterFinishAttackInput()
        {
            if (!CanFinishAttack()) return;
            if (GameInputManager.MainInstance.Grab)
            {
                //播放对应的处决动画
                _canFinish = false;
                _finishComboIndex = Random.Range(0, _finishCombo.TryGetComboMaxCount());
                _animator.Play(_finishCombo.TryGetCurrentActionName(_finishComboIndex),0,0f);
                //呼叫事件中心，调用敌人注册的处决事件
                GameEventManager.MainInstance.CallEvent("触发处决", _finishCombo.
                    TryGetComboDamageInfo(_finishComboIndex)[0].HitName, transform,_currentEnemy);
                _currentComboIndex = 0;
                //播放招式对应的Timeline
                if (_playableDirector != null)
                {
                    _finishTimelineAsset = _finishCombo.TryGetFinishCamera(_finishComboIndex);
                    if (_finishTimelineAsset != null)
                    {
                        _playableDirector.Play(_finishTimelineAsset);
                    }
                }
                EnemyManager.MainInstance.StopAllActiveUnit();
                _activeEnemyDetection = true;
            }
        }

        #endregion

        #region 目标死亡监听

        private void CheckEnemyIsDie()
        {
            if (_currentEnemy == null) return;
            if(_currentEnemy.TryGetComponent(out IHealth health))
            {
                if (_animator.AnimationAtTag("Motion")&& health.OnDie()&&!_animator.IsInTransition(0))
                {
                    //如果玩家动作执行完毕同时已经死亡，而且动画不在过渡
                    _currentEnemy=null;
                }
            }
        }

        #endregion

        //事件
        private void EnableFinishEventHandle(bool apply)
        {
            if (_canFinish) return;
            if(_currentEnemy != null)
            {
                _canFinish = apply;
            }
            _activeEnemyDetection = false;
        }

        private void CheckAndRemoveEnemy(Transform enemy)
        {
            if (_currentEnemy == enemy)
            {
                _currentEnemy = null;
                _canFinish=false;
            }
        }

        //切换索敌方式
        private void SwitchGetEnemy()
        {
            //if (_animator.GetBool(AnimationID.HasInputID))
            //{
            //    //有输入，使用方向索敌
            //    UpdateDetectionDirection();
            //    DetectionTarget();
            //}
            //else
            //{
                //使用范围索敌
                GetNearUnit();
                GetOneEnemyUnit();
            //}
        }

        private void PlayerRecoveryInput()
        {
            if (!_animator.AnimationAtTag("Motion")) return;

            if (GameInputManager.MainInstance.Recovery)
            {
                _animator.CrossFade("喝药", 0.05f, 1, 0.0f);
            }
        }

        private void EnemyExitWaitFinish()
        {
            _canFinish=false;
        }

        protected override void TriggerDamage(int index)
        {
            base.TriggerDamage(index);

            if (_animator.AnimationAtTag("Finish"))
            {
                GameEventManager.MainInstance.CallEvent("生成伤害", _finishCombo.TryGetComboDamageInfo(_finishComboIndex)[index].Damage, _currentEnemy);
            }
        }

        private void LockEnemyInput()
        {
            if (_currentEnemy == null) return;

            if (GameInputManager.MainInstance.Lock)
            {
                // 取反状态
                _isLockEnemy = !_isLockEnemy;

                // 使用前检查是否为空
                if (_freeCamera != null)
                {
                    _freeCamera.SetActive(!_isLockEnemy);
                }

                GameEventManager.MainInstance.CallEvent("玩家索敌移动");
            }
        }

        private void LookAtTarget()
        {
            if (_currentEnemy == null) return;

            if (_isLockEnemy)
            {
                transform.Look(_currentEnemy.transform.position, 100f);
            }
        }

        private void ResetParry()
        {
            _canParry = true;
        }

        private void SetCounterAttackTime()
        {
            _isCounterAttack=true;
        }

        private void ResetCounterAttack()
        {
            _isCounterAttack = false;
        }

        private void OnAttackEnd()
        {
            if (_animator.AnimationAtTag("Motion"))
            {
                if (_currentComboIndex != 0)
                {
                    _currentComboIndex = 0;
                }
            }
        }



        protected virtual void ExecteComboAction()
        {
            _canAttackInput = false;

            if (_currentComboIndex == _currentCombo.TryGetComboMaxCount())
            {
                //如果执行到了最后一个动作
                _currentComboIndex = 0;
            }
            _maxColdTime = _currentCombo.TryGetColdTime(_currentComboIndex);
            _animator.CrossFadeInFixedTime(_currentCombo.TryGetCurrentActionName(_currentComboIndex), 0.155555f, 0, 0f);
            GameTimerManager.MainInstance.TryUseOneTimer(_maxColdTime, UpdateComboInfo);
            _canAttackInput = false;
        }

        protected virtual void UpdateComboInfo()
        {
            _currentComboIndex++;
            if (_currentComboIndex == _currentCombo.TryGetComboMaxCount())
            {
                _currentComboIndex = 0;
            }
            _maxColdTime = 0;
            _canAttackInput = true;
        }
    }
}