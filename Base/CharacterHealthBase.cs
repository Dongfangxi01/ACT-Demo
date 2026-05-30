using BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator;
using GGG.Tool;
using MieMieFrameTools;
using NB_FGT.HealthData;
using System;
using UnityEngine;

namespace NB_FGT.Health
{
    public class CharacterHealthBase : MonoBehaviour,IHealth
    {
        //受伤、处决、格挡、生命值
        protected Animator _animator;
        protected IFX _hitFX;
        protected IFX _parryFX;
        [SerializeField, Header("角色生命值信息")] protected CharacterHealthInfo _healthInfo;
        protected CharacterHealthInfo _characterHealthInfo;

        protected Transform _currentAttacker;//当前的攻击者即当前的目标

        [SerializeField, Header("格挡条设置")]private float _parryRecoverAmount = 20;
        [SerializeField] protected bool _allowStrengthreRecover;
        private float _hitTime;

        protected int _bouncedTime;

        public bool OnDie() => _characterHealthInfo.IsDie;

        protected virtual void Awake()
        {
            _animator = GetComponent<Animator>();            
            _hitFX = transform.Find("CharacterHitFX").GetComponent<IFX>();
            _parryFX = transform.Find("CharacterParryFX").GetComponent<IFX>();
            _allowStrengthreRecover = true;
        }

        protected virtual void Start()
        {
            _characterHealthInfo.InitCharacterHealthinfo();
            _bouncedTime = 0;
        }

        protected virtual void OnEnable()
        {
            GameEventManager.MainInstance.AddEventListening<float,string,string,bool,Transform,Transform>("被攻击", HitAfterAction);
            GameEventManager.MainInstance.AddEventListening<float, Transform>("弹反敌人", CharacterBouncedBack);
            GameEventManager.MainInstance.AddEventListening<Transform>("招架敌人", CharacterBlocked);
        }

        protected virtual void OnDisable()
        {
            GameEventManager.MainInstance.RemoveEvent<float, string, string, bool, Transform, Transform>("被攻击", HitAfterAction);
            GameEventManager.MainInstance.RemoveEvent<float, Transform>("弹反敌人", CharacterBouncedBack);
            GameEventManager.MainInstance.RemoveEvent<Transform>("招架敌人", CharacterBlocked);
        }

        protected virtual void Update()
        {
            OnHitLookAttacker();
            RecoverStrength();
            ResetStrengthRecover();
        }

        protected virtual void PlayDeadAnimation()
        {
            if (!_animator.AnimationAtTag("FinishHit"))
            {
                _animator.Play("Dead", 0, 0f);
            }
        }

        protected virtual void TakeDamage(float damage)
        {
            _allowStrengthreRecover = false;
            _hitTime=Time.time;

            _characterHealthInfo.Damage(damage);
        }

        //处理格挡伤害
        protected virtual void TakeDamageToStrength(float damage)
        {
            _allowStrengthreRecover = false;
            _hitTime = Time.time;

            _characterHealthInfo.DamageToStrength(damage);
        }

        #region 攻击者设置
        protected void SetAttacker(Transform attacker)
        {
            if(_currentAttacker==null || _currentAttacker != attacker)
            {
                _currentAttacker = attacker;
            }
        }

        private void OnHitLookAttacker()
        {
            if (_currentAttacker == null) return;
            if(_animator.AnimationAtTag("Hit")||_animator.AnimationAtTag("Parry")&&
                _animator.GetCurrentAnimatorStateInfo(0).normalizedTime < .5f)
            {
                transform.Look(_currentAttacker.position, 50f);
            }
        }

        #endregion

        #region 增加生命值和恢复格挡条

        protected virtual void AddHP(float amount)
        {
            _characterHealthInfo.AddHP(amount);
        }

        protected virtual void RecoverStrength()
        {
            if(!_allowStrengthreRecover) return;

            if (_characterHealthInfo.CurrentStrength < _characterHealthInfo.MaxStrength)
            {
                // 计算当前血量百分比
                float hpPercent = (_characterHealthInfo.CurrentHP / _characterHealthInfo.MaxHP) * 100f;

                // 根据血量百分比确定恢复速度倍率
                float speedMultiplier = GetParryRecoverMultiplier(hpPercent);

                // 计算实际恢复量
                float actualAmount = _parryRecoverAmount * speedMultiplier * Time.deltaTime;

                _characterHealthInfo.AddStrength(actualAmount);
            }
        }

        private float GetParryRecoverMultiplier(float hpPercent)
        {
            if (hpPercent >= 80f)
                return 1f;      // 100% 恢复速度
            else if (hpPercent >= 60f)
                return 0.75f;   // 75% 恢复速度
            else if (hpPercent >= 40f)
                return 0.5f;    // 50% 恢复速度
            else if (hpPercent >= 20f)
                return 0.25f;   // 25% 恢复速度
            else
                return 0.1f;    // 10% 恢复速度（极低）
        }

        //记录角色受到攻击的时间，处理恢复冷却
        private void ResetStrengthRecover()
        {
            if(Time.time- _hitTime >= 3f)
            {
                _allowStrengthreRecover = true;
            }
        }

        #endregion

        protected virtual void HitAfterAction(float famage, string parryName, string hitName,bool isCanParry, Transform attacker, Transform attacked)
        {
            
        }

        private void CharacterBouncedBack(float strengthDamage,Transform enemy)
        {
            if (enemy != transform) return;

            TakeDamageToStrength(strengthDamage);
            _animator.CrossFade("被弹反", 0.05f, 0, 0f);
            GameEventManager.MainInstance.CallEvent("自己被弹反",transform);
            _bouncedTime++;
        }

        private void CharacterBlocked(Transform enemy)
        {//自己被招架
            if (enemy != transform) return;
        }

        protected virtual void HasFinished()
        {

        }

        protected virtual void ExitWaitFinish()
        {

        }
    }
}