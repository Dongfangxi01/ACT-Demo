using GGG.Tool;
using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using UnityEngine;

public class BossBehaviorTreeControl : MonoBehaviour
{
    private Animator _animator;
    private BehaviourTreeOwner _owner;
    private bool _isTreeRunning = true; // 记录当前行为树状态

    void Start()
    {
        _animator = GetComponent<Animator>();
        _owner = GetComponent<BehaviourTreeOwner>();
    }

    void Update()
    {
        CheckStateStatus();
    }

    private void CheckStateStatus()
    {
        bool needStopTree =
            _animator.AnimationAtTag("Hit") ||
            _animator.AnimationAtTag("FinishHit") ||
            _animator.AnimationAtTag("Dead") ||
            _animator.AnimationAtTag("Parry") ||
            _animator.AnimationAtTag("Bounced") ||
            _animator.AnimationAtTag("WaitFinish")||
            _animator.AnimationAtTag("ParryBounced");

        // 需要停止 且 树正在运行 → 停止一次
        if (needStopTree && _isTreeRunning)
        {
            _owner.StopBehaviour();
            _isTreeRunning = false;
        }
        // 不需要停止 且 树没有运行 → 启动一次
        else if (!needStopTree && !_isTreeRunning)
        {
            _owner.StartBehaviour();
            _isTreeRunning = true;
        }
    }
}