using GGG.Tool;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using NodeCanvas.Framework;
using NodeCanvas.BehaviourTrees;

namespace NB_FGT.Combat
{
    public class BossCombatControl : CharacterCombatBase
    {
        public Blackboard _myBlackboard;
        //AI攻击指令右管理器指定
        //AI接到指令后，根据自身情况，选择是否接受
        //玩家不希望AI接受
        //[SerializeField]private bool _attackCommand;//攻击指令

        //[SerializeField] private bool _isBouncedBack;//攻击指令

        private void Start()
        {
            //_canAttackInput = true;
            _currentEnemy=EnemyManager.MainInstance.GetMainplayer();
            _currentCombo = _baseComba;
            _myBlackboard=GetComponent<Blackboard>();
        }

        //当AI接到攻击指令后，并且自身情况允许的情况下，还没出手就遭到攻击，则放弃攻击

        private void OnEnable()
        {
            //GameEventManager.MainInstance.AddEventListening<Transform>("敌人死亡", OnEnemyDead);
            GameEventManager.MainInstance.AddEventListening<Transform>("自己被弹反", BouncedBackAfter);

        }

        private void OnDisable()
        {
            //GameEventManager.MainInstance.RemoveEvent<Transform>("敌人死亡", OnEnemyDead);
            GameEventManager.MainInstance.RemoveEvent<Transform>("自己被弹反", BouncedBackAfter);

        }

        protected override void Update()
        {
            base.Update();
            BossAttack();
            BossSpecialMatchPosition();
        }

        //public void AIBaseAttackInput()
        //{
        //    if (!_canAttackInput) return;
        //    if (_isBouncedBack) return;

        //    ChangeComboData(_baseComba);
        //    ExecteComboAction();
        //}

        //protected override void UpdateComboInfo()
        //{
        //    _currentComboIndex++;
        //    if (_currentComboIndex == _currentCombo.TryGetComboMaxCount())
        //    {
        //        _currentComboIndex = 0;
        //        ResetAttackCommand();
        //    }
        //    _maxColdTime = 0;
        //    _canAttackInput = true;
        //}

        /// <summary>
        /// 检查AI是否能接受攻击指令
        /// </summary>
        /// <returns></returns>
        //private bool CheckAIState()
        //{
        //    if (_animator.AnimationAtTag("Hit")) return false;
        //    if (_animator.AnimationAtTag("Parry")) return false;
        //    if (_animator.AnimationAtTag("Attack")) return false;
        //    if (_animator.AnimationAtTag("FinishHit")) return false;
        //    if (_attackCommand) return false;

        //    return true;
        //}

        //private void ResetAttackCommand()
        //{
        //    _attackCommand = false;
        //}

        /// <summary>
        /// 获取AI的攻击指令
        /// </summary>
        /// <returns></returns>
        //public bool GetAttackCommand()=>_attackCommand;

        //public void SetAttackCommand(bool command)
        //{
        //    //判断自身情况是否允许接受
        //    if (!CheckAIState())
        //    {
        //        ResetAttackCommand();
        //        return;
        //    }
        //    _attackCommand = command;
        //}

        private void BouncedBackAfter(Transform self)
        {
            if (self != transform) return;
            //_isBouncedBack = true;
            //if (!_animator.AnimationAtTag("Bounced"))
            //{
            //    _isBouncedBack = false;
            //}
        }

        //public void StopAllAction()
        //{
        //    if (_attackCommand)
        //    {
        //        ResetAttackCommand();
        //    }
        //    if (_animator.AnimationAtTag("Attack"))
        //    {
        //        _animator.CrossFade("Idle",0.05f,0,0f);
        //        ResetAttackCommand();
        //    }
        //}

        //private void OnEnemyDead(Transform enemy)
        //{
        //    if (enemy == transform)
        //    {
        //        ResetAttackCommand();
        //        ResetComboInfo();
        //        _canAttackInput = true;
        //    }
        //}

        private void BossAttack()
        {
            int newIndex = _myBlackboard.GetVariableValue<int>("_bossAttackIndex");

            _myBlackboard.SetVariableValue("_attackWaitTime", _currentCombo.TryGetColdTime(_currentComboIndex));
            //边界检查
            if (_currentCombo != null && newIndex >= 0 && newIndex < _currentCombo.TryGetComboMaxCount())
            {
                _currentComboIndex = newIndex;
            }
        }

        protected override void LookTargeetOnAttack()
        {
            base.LookTargeetOnAttack();

            if (_animator.AnimationAtTag("Motion"))
            {
                transform.Look(_currentEnemy.position, 50f);
            }
        }
    }
}