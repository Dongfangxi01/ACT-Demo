using GGG.Tool;
using MieMieFrameTools;
using NB_FGT.Combodata;
using UnityEngine;

namespace NB_FGT.Combat
{
    public abstract class CharacterCombatBase : MonoBehaviour
    {
        //玩家和AI攻击时间触发是相同的
        //伤害出发也是相同的
        //基础组合技也差不多
        //组合技的信息更新也差不多
        protected Animator _animator;
        [SerializeField] protected Transform _currentEnemy;

        [SerializeField, Header("当前招式表")] public CharacterComboSO _currentCombo;
        [SerializeField, Header("基础招式表")] public CharacterComboSO _baseComba;

        public int _damageIndex;

        [SerializeField] public int _currentComboIndex;

        protected bool _isBoss;

        protected virtual void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        protected virtual void Update()
        {
            NormalMatchPosition();
            LookTargeetOnAttack();
        }

        #region 位置同步

        //普通攻击同步
        protected virtual void NormalMatchPosition()
        {
            if (_animator.AnimationAtTag("Finish")) return; // 排除处决状态
            if (_currentEnemy == null) return;
            if (!_animator) return;
            if (_animator.AnimationAtTag("Dead")) return;

            if (_animator.AnimationAtTag("Attack"))
            {
                //检查是否开启动画匹配
                if (!_currentCombo.TryGetEnableMatchPosition(_currentComboIndex)) return;

                var timer = _animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                
                //检查匹配时间段
                if (timer < _currentCombo.TryGetMatchStartTime(_currentComboIndex) || 
                    timer > _currentCombo.TryGetMatchEndTime(_currentComboIndex)) return;

                //检查有效距离
                if (DevelopmentToos.DistanceForTarget(_currentEnemy, transform) > _currentCombo.TryGetMatchDistance(_currentComboIndex)) return;

                //普通攻击动画匹配
                if (!_animator.isMatchingTarget && !_animator.IsInTransition(0))//不在匹配状态
                {
                    _animator.MatchTarget(_currentEnemy.position +
                        (-transform.forward * _currentCombo.TryGetComboVerticalPositionOffset(_currentComboIndex))
                        + (transform.right * _currentCombo.TryGetComboHorizontalPositionOffset(_currentComboIndex)), Quaternion.identity,
                        AvatarTarget.Body, new MatchTargetWeightMask(Vector3.one, 0f), 
                        _currentCombo.TryGetMatchStartTime(_currentComboIndex), 
                        _currentCombo.TryGetMatchEndTime(_currentComboIndex));
                }
            } 
        }

        protected virtual void FinishMatchPosition()//处决动画同步
        {

        }

        protected virtual void BossSpecialMatchPosition()//Boss特殊攻击同步
        {

        }

        #endregion

        #region 攻击事件

        /// <summary>
        /// 动画事件触发的攻击事件
        /// </summary>
        private void ATK(int index)
        {
            _damageIndex=index; // 先赋值，再触发伤害

            TriggerDamage(index);
            GamePoolManager.MainInstance.TryGetPoolItem("ATKSound", transform.position, Quaternion.identity);
        }

        #endregion

        #region 伤害触发

        protected virtual void TriggerDamage(int index)
        {
            if (_currentEnemy == null) return;
            if (DevelopmentToos.DistanceForTarget(_currentEnemy, transform) > 2f) return;
            if (_currentCombo == null) return;
            
            if(_animator.AnimationAtTag("Attack")|| _animator.AnimationAtTag("SpecialAttack")|| _animator.AnimationAtTag("BossSpecialAttack")|| _animator.AnimationAtTag("JumpAttack"))
            {
                if (!_animator.AnimationAtTag("JumpAttack"))
                {
                    if (Vector3.Dot(transform.forward, DevelopmentToos.DirectionForTarget(transform, _currentEnemy)) < .9f) return;
                }

                if (_currentComboIndex < 0 || _currentComboIndex >= _currentCombo.TryGetComboMaxCount()) return;
                
                ComboDamageInfo[] damageInfos = _currentCombo.TryGetComboDamageInfo(_currentComboIndex);
                if (damageInfos == null || damageInfos.Length == 0) return;
                if (index < 0 || index >= damageInfos.Length) return;

                GameEventManager.MainInstance.CallEvent("被攻击", damageInfos[index].Damage,
                    damageInfos[index].ParryName,
                    damageInfos[index].HitName,
                     _currentCombo.TryGetActionIsCanParry(_currentComboIndex)
                    , transform, _currentEnemy);
            }
        }

        //被攻击后选择自身行为
        protected virtual void HitAfterAction()
        {

        }

        #endregion

        #region 面向目标

        protected virtual void LookTargeetOnAttack()
        {
            if (_currentEnemy == null) return;
            if (_animator.AnimationAtTag("Hit")) return;
            if (DevelopmentToos.DistanceForTarget(_currentEnemy, transform) > 5f) return;

            if (_animator.AnimationAtTag("Attack") && _animator.GetCurrentAnimatorStateInfo(0).normalizedTime < _currentCombo.TryGetLookAtEnemyTime(_currentComboIndex))
            {
                transform.Look(_currentEnemy.position, 50f);
            }
        }


        #endregion

        #region 基础攻击输入

        protected virtual void CharacterBaseAttackInput()
        {

        }

        #endregion

        #region 动作执行

        

        #endregion

        #region  改变组合技

        protected void ChangeComboData(CharacterComboSO comboData)
        {
            if (_currentCombo != comboData)
            {
                _currentCombo = comboData;
                _currentComboIndex = 0;
            }
        }

        #endregion
    }
}
