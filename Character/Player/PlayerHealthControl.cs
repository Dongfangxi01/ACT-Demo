using GGG.Tool;
using MieMieFrameTools;
using NB_FGT.Combat;
using NB_FGT.Combodata;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static NB_FGT.Combat.PlayerCombatControl;


namespace NB_FGT.Health
{
    public class PlayerHealthControl : CharacterHealthBase
    {
        [SerializeField] protected float _lastParryTime;//最后一次防御时间
        [SerializeField] protected bool _updateLastParryTime;//更新最后一次防御时间

        [SerializeField] protected bool _canParry;

        [SerializeField] protected PlayerCombatControl _playerCombatControl;

        protected override void OnEnable()
        {
            base.OnEnable();
            GameEventManager.MainInstance.AddEventListening<float>("玩家喝药", PlayerRecovery);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            GameEventManager.MainInstance.RemoveEvent<float>("玩家喝药", PlayerRecovery);
        }

        protected override void Awake()
        {
            base.Awake();
            _characterHealthInfo = ScriptableObject.Instantiate(_healthInfo);
            _updateLastParryTime = true;
            _canParry = true;
            _playerCombatControl=GetComponent<PlayerCombatControl>();
        }

        protected override void Update()
        {
            base.Update();
            CharacterLastParryTime();
            GameEventManager.MainInstance.CallEvent("更新健康UI", _characterHealthInfo);
        }

        protected override void TakeDamage(float damage)
        {
            base.TakeDamage(damage);
            if (_characterHealthInfo.IsDie)
            {
                _animator.SetBool(AnimationID.DeadID, true);
            }
        }

        //专门处理格挡伤害的函数
        protected override void TakeDamageToStrength(float damage)
        {
            base.TakeDamageToStrength(damage);
        }

        private void CharacterLastParryTime()//记录最后一次按下格挡的时间
        {
            if (GameInputManager.MainInstance.Parry && _updateLastParryTime)
            {
                _lastParryTime = Time.time;
                _updateLastParryTime = false;
            }
            if (!GameInputManager.MainInstance.Parry)
            {
                _updateLastParryTime = true;
            }
        }

        protected override void HitAfterAction(float damage, string parryName, string hitName,bool isCanParry, Transform attacker, Transform attacked)
        {
            if (attacked != transform) return;//不是自己受击

            //是自己受击
            if (Time.time-_lastParryTime<=0.15f && isCanParry)//触发弹反，通知对方弹反了他
            {
                SetAttacker(attacker);
                _parryFX.Play();
                GamePoolManager.MainInstance.TryGetPoolItem("BLOCKSound", transform.position, Quaternion.identity);
                _animator.CrossFade("弹反", 0.05f, 0,0f);
                GameEventManager.MainInstance.CallEvent("弹反反击");
                GameEventManager.MainInstance.CallEvent("弹反敌人", damage * 2f, attacker);
            }
            else if (GameInputManager.MainInstance.Parry && isCanParry&&_characterHealthInfo.CurrentStrength>0)//选择格挡，通知对方自己格挡了它
            {//自己受到的躯干伤害少，免除Hp伤害
                SetAttacker(attacker);
                TakeDamageToStrength(damage * 0.1f);
                _parryFX.Play();
                GamePoolManager.MainInstance.TryGetPoolItem("BLOCKSound", transform.position, Quaternion.identity);
                _animator.CrossFade(parryName, 0.05f, 0, 0f);
                GameEventManager.MainInstance.CallEvent("招架敌人", attacker);
            }
            else//伤害
            {
                if (_animator.AnimationAtTag("Dodge"))  return;

                SetAttacker(attacker);
                TakeDamage(damage);
                TakeDamageToStrength(damage * 1.3f);
                _hitFX.Play();
                GamePoolManager.MainInstance.TryGetPoolItem("HITSound", transform.position, Quaternion.identity);
                _animator.CrossFade(hitName, 0.05f, 0, 0f);
            }
        }

        private void PlayerRecovery(float _recoveryValue)
        {
            _characterHealthInfo.AddHP(_recoveryValue);
        }
    }
}