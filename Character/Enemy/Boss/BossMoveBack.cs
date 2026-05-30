using BehaviorDesigner.Runtime.Tasks;
using NB_FGT.Movemrnt;
using NodeCanvas.Framework;
using NodeCanvas.Tasks.Actions;
using UnityEngine;

public class BossMoveBack : ActionTask
{
    private EnemyMovementControl _enemyMovementControl;

    protected override void OnExecute()
    {
        _enemyMovementControl = agent.GetComponent<EnemyMovementControl>();
    }

    protected override void OnUpdate()
    {
        _enemyMovementControl.SetApplymovement(true);
        _enemyMovementControl.SetAnimationMovementValue(0f, -1f);
        EndAction();
    }
}
