using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetTrigger : StateMachineBehaviour
{
    [Tooltip("需要重置的 Trigger 参数名称列表")]
    public string[] triggerNames = new string[] { "BackMove" };

    [Tooltip("在 OnStateUpdate 中持续重置（每帧），否则仅在 OnStateEnter 中重置一次")]
    public bool resetEveryFrame = false;

    // 缓存参数哈希值，提升性能
    private int[] triggerHashes;

    private void InitializeHashes(Animator animator)
    {
        if (triggerHashes != null && triggerHashes.Length == triggerNames.Length)
            return;

        triggerHashes = new int[triggerNames.Length];
        for (int i = 0; i < triggerNames.Length; i++)
        {
            triggerHashes[i] = Animator.StringToHash(triggerNames[i]);
        }
    }

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        InitializeHashes(animator);
        ResetAllTriggers(animator);
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (resetEveryFrame)
        {
            ResetAllTriggers(animator);
        }
    }

    private void ResetAllTriggers(Animator animator)
    {
        if (triggerHashes == null) return;

        for (int i = 0; i < triggerHashes.Length; i++)
        {
            animator.ResetTrigger(triggerHashes[i]);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
