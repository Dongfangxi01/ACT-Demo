using GGG.Tool;
using MieMieFrameTools;
using NB_FGT.Health;
using NodeCanvas.Framework;
using NodeCanvas.BehaviourTrees;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NB_FGT.Combat;

namespace NB_FGT.Health
{
    public class BossHealthControl : CharacterHealthBase
    {
        [SerializeField, Range(0f, 1f), Header("初始弹反概率")] private float _initialParryProbability = 0.2f;//初始弹反概率
        private float _currentParryProbability;//当前弹反概率

        private Coroutine _waitFinishCoroutine;//等待处决的协程引用
        private bool _isInFinishHit;

        private Coroutine _waitStiffnessCoroutine;//硬直的协程引用
        private bool _isInStiffness;

        private Blackboard _blackboard;

        private BossCombatControl _bossCombaControl;

        protected override void OnEnable()
        {
            base.OnEnable();
            GameEventManager.MainInstance.AddEventListening<string, Transform, Transform>("触发处决", OnCharacterFinishEventHandler);
            GameEventManager.MainInstance.AddEventListening<float, Transform>("生成伤害", TriggerDamageEventHandler);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            GameEventManager.MainInstance.RemoveEvent<string, Transform, Transform>("触发处决", OnCharacterFinishEventHandler);
            GameEventManager.MainInstance.RemoveEvent<float, Transform>("生成伤害", TriggerDamageEventHandler);
        }

        protected override void Awake()
        {
            base.Awake();

            _characterHealthInfo = ScriptableObject.Instantiate(_healthInfo);
            EnemyManager.MainInstance.AddEnemyUnit(this.gameObject);
            _currentParryProbability = _initialParryProbability;//初始化弹反概率
            _blackboard=GetComponent<Blackboard>();
            _bossCombaControl= GetComponent<BossCombatControl>();
            _isInStiffness=false;
        }

        protected override void Update()
        {
            base.Update();
            GameEventManager.MainInstance.CallEvent("更新Boss健康UI", _characterHealthInfo);
            CheckIsShouldWaitFinish();
            CheckIsShouldWaitStiffness();
            CheckIsDead();
        }

        protected override void TakeDamage(float damage)
        {
            base.TakeDamage(damage);
        }

        protected override void HitAfterAction(float damage, string parryName, string hitName,bool isCanParry, Transform attacker, Transform attacked)
        {
            if (attacked != transform) return;

            if(Random.value <= _currentParryProbability&& !_isInStiffness&& isCanParry)//触发弹反
            {
                SetAttacker(attacker);
                _currentParryProbability = _initialParryProbability;//重置为初始概率
                _parryFX.Play();
                GamePoolManager.MainInstance.TryGetPoolItem("BLOCKSound", transform.position, Quaternion.identity);
                _animator.Play("弹反", 0, 0f);
                GameEventManager.MainInstance.CallEvent("弹反敌人", damage * 1.5f, attacker);
            }
            else if(_characterHealthInfo.CurrentStrength> 0f && Random.value <= 0.5f&&(_animator.GetFloat("StateCurve") <=1f || _animator.GetFloat("StateCurve") >= 2f)&& !_isInStiffness && isCanParry)
            {
                SetAttacker(attacker);
                TakeDamageToStrength(damage*0.3f);
                _currentParryProbability = Mathf.Min(_currentParryProbability + 0.1f, 1f);//弹反概率+10%，最大100%
                _parryFX.Play();
                GamePoolManager.MainInstance.TryGetPoolItem("BLOCKSound", transform.position, Quaternion.identity);
                _animator.CrossFade(parryName, 0.05f, 0, 0f);
                GameEventManager.MainInstance.CallEvent("招架敌人", attacker);
            }
            else//伤害
            {
                SetAttacker(attacker);
                TakeDamage(damage);
                TakeDamageToStrength(damage*1.3f);
                _currentParryProbability = Mathf.Min(_currentParryProbability + 0.1f, 1f);//弹反概率+10%，最大100%
                _hitFX.Play();
                GamePoolManager.MainInstance.TryGetPoolItem("HITSound", transform.position, Quaternion.identity);
                if (_animator.AnimationAtTag("Attack")|| _animator.AnimationAtTag("BossSpecialAttack"))
                {
                    if(_animator.GetFloat("StateCurve")<=1f|| _animator.GetFloat("StateCurve") >= 2f)
                    {
                        _animator.CrossFade(hitName, 0.05f, 0, 0f);
                    }
                }
                else if (_animator.AnimationAtTag("DangerousAttack"))
                {
                    return;
                }
                else
                {
                    _animator.CrossFade(hitName, 0.05f, 0, 0f);
                }
            }
        }
     
        private void OnCharacterFinishEventHandler(string hitName, Transform attacker, Transform self)
        {
            //如果玩家揍得不是自己，不做反应
            if (self != transform) return;
            _isInFinishHit = true;
            SetAttacker(attacker);
            _animator.Play(hitName);

            _allowStrengthreRecover = false;

            // 如果协程正在运行，停止协程
            if (_waitFinishCoroutine != null)
            {
                StopCoroutine(_waitFinishCoroutine);
                _waitFinishCoroutine = null;
            }
        }

        private void TriggerDamageEventHandler(float damage, Transform self)
        {
            if (self != transform) return;
            TakeDamage(damage);
            GamePoolManager.MainInstance.TryGetPoolItem("HITSound", transform.position, Quaternion.identity);
        }

        private void CheckIsShouldWaitFinish()
        {
            if (_characterHealthInfo.CurrentStrength <= 0f)
            {
                _animator.SetBool(AnimationID.WaitFinishID, true);

                // 如果协程正在运行，停止协程
                if (_waitStiffnessCoroutine != null)
                {
                    StopCoroutine(_waitStiffnessCoroutine);
                    _waitStiffnessCoroutine = null;
                }

                GameEventManager.MainInstance.CallEvent("激活处决", true);
                if (!_isInFinishHit)
                {
                    _animator.CrossFade("等待处决", 0.05f,0, 0f);
                }
                
                _allowStrengthreRecover = false;

                // 如果协程还没启动，启动五秒等待协程
                if (_waitFinishCoroutine == null)
                {
                    _waitFinishCoroutine = StartCoroutine(WaitFinishCoroutine());
                }
            }
        }

        private void CheckIsShouldWaitStiffness()
        {
            if (_bouncedTime == 3)
            {
                _bouncedTime = 0;
                _animator.CrossFade("硬直", 0.05f, 0, 0f);
                _allowStrengthreRecover = false;
                _isInStiffness=true;

                // 如果协程还没启动，启动3秒等待协程
                if (_waitStiffnessCoroutine == null)
                {
                    _waitStiffnessCoroutine = StartCoroutine(WaitStiffnessCoroutine());
                }
            }
        }

        private IEnumerator WaitFinishCoroutine()
        {
            yield return new WaitForSeconds(5f);
            // 五秒后如果协程没被停止，执行退出等待处决
            ExitWaitFinish();
            _waitFinishCoroutine = null;
        }

        protected override void ExitWaitFinish()
        {
            GameEventManager.MainInstance.CallEvent("退出等待处决");
            _allowStrengthreRecover = true;
            _animator.SetBool(AnimationID.WaitFinishID, false);
        }

        private IEnumerator WaitStiffnessCoroutine()
        {
            yield return new WaitForSeconds(3f);
            // 3秒后如果协程没被停止，执行退出等待处决
            ExitWaitStiffness();
            _waitStiffnessCoroutine = null;
        }

        protected void ExitWaitStiffness()
        {
            GameEventManager.MainInstance.CallEvent("退出等待处决");
            _allowStrengthreRecover = true;
            _isInStiffness=false;
            _animator.CrossFade("待机", 0.05f, 0, 0f);
        }

        private void CheckIsDead()
        {
            if (_animator.GetBool(AnimationID.DeadID)) return;

            if (_characterHealthInfo.CurrentHP <= 0)
            {
                if (_animator.AnimationAtTag("FinishHit"))
                {
                    if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.95f)
                    {
                        _isInFinishHit = false;
                        GameEventManager.MainInstance.CallEvent("敌人死亡", transform);
                        _animator.SetBool(AnimationID.DeadID, true);
                        EnemyManager.MainInstance.RemoveEnemyUnit(this.gameObject);
                        GameEventManager.MainInstance.CallEvent("隐藏敌人UI", transform);
                    }
                }
                else
                {
                    GameEventManager.MainInstance.CallEvent("敌人死亡", transform);
                    PlayDeadAnimation();
                    _animator.SetBool(AnimationID.DeadID, true);
                    EnemyManager.MainInstance.RemoveEnemyUnit(this.gameObject);
                    GameEventManager.MainInstance.CallEvent("隐藏敌人UI", transform);
                }
            }
        }

        
    }
}