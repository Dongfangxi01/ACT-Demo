using BehaviorDesigner.Runtime.Tasks;
using GGG.Tool;
using NB_FGT.Combat;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AiAttackDistanceCondition : Conditional
{
    private EnemyCombatControl _enemyCombatControl;
    [SerializeField]private float _attackDistance;

    public override void OnAwake()
    {
        _enemyCombatControl = GetComponent<EnemyCombatControl>();
    }

    public override TaskStatus OnUpdate()
    {
        return (DevelopmentToos.DistanceForTarget(EnemyManager.MainInstance.GetMainplayer(),
            _enemyCombatControl.transform)> _attackDistance)?TaskStatus.Success : TaskStatus.Failure;
    }
}
