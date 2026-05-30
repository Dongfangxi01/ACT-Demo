using BehaviorDesigner.Runtime.Tasks;
using GGG.Tool;
using NB_FGT.Movemrnt;

public class AIJustMoveForward : Action
{
    private EnemyMovementControl _enemyMovementControl;

    public override void OnAwake()
    {
        _enemyMovementControl = GetComponent<EnemyMovementControl>();
    }

    public override TaskStatus OnUpdate()
    {
        if(DevelopmentToos.DistanceForTarget(EnemyManager.MainInstance.GetMainplayer(),
            _enemyMovementControl.transform) > 1.5f)
        {
            _enemyMovementControl.SetApplymovement(true);
            _enemyMovementControl.SetAnimationMovementValue(0f, 1f);
            return TaskStatus.Running;
        }
        return TaskStatus.Success;
    }
}
