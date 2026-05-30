using GGG.Tool;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace NB_FGT.Movemrnt
{
    public class EnemyMovementControl : CharacterMmovementControlBase
    {
        public bool _applyMovement;

        protected override void Start()
        {
            base.Start();
            SetApplymovement(true);
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }

        protected override void Update()
        {
            base.Update();
            LockTargetDirection();
            DrawDirection();
        }  

        private void LockTargetDirection()
        {
            if (_animator.AnimationAtTag("Motion"))
            {
                transform.Look(EnemyManager.MainInstance.GetMainplayer().position,500f);
            }
        }

        /// <summary>
        /// 设置动画移动参数
        /// </summary>
        /// <param name="horizontal"></param>
        /// <param name="vertical"></param>
        public void SetAnimationMovementValue(float horizontal, float vertical)
        {
            if (!_applyMovement)//不许移动
            {
                _animator.SetBool(AnimationID.HasInputID, false);
                _animator.SetFloat(AnimationID.LockID, 1f);
                _animator.SetFloat(AnimationID.HorizontalID, 0f, 0.2f, Time.deltaTime);
                _animator.SetFloat(AnimationID.VerticalID, 0f, 0.2f, Time.deltaTime);
            }
            else//可以移动
            {
                _animator.SetBool(AnimationID.HasInputID, true);
                _animator.SetFloat(AnimationID.LockID, 1f);
                _animator.SetFloat(AnimationID.HorizontalID, horizontal, 0.2f, Time.deltaTime);
                _animator.SetFloat(AnimationID.VerticalID, vertical, 0.2f, Time.deltaTime);
            }
        }

        public void SetApplymovement(bool apply)
        {
            _applyMovement = true;
        }

        private void DrawDirection()
        {
            Debug.DrawRay(transform.position + (transform.up * .7f),
                (EnemyManager.MainInstance.GetMainplayer().position - transform.position), Color.yellow);
        }

        public void EnableCharaterController(bool enable)
        {
            _control.enabled = enable;
        }
    }
}