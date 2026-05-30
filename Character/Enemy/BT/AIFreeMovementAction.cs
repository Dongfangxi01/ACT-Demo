using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using GGG.Tool;
using NB_FGT.Combat;
using NB_FGT.Movemrnt;
using UnityEngine;

public class AIFreeMovementAction : Action
{
    //在没有被指派攻击时，处于闲置，自由移动
    //要么左右移动，要么前后移动
    //要么播放某些动画
    //在离玩家过近时，需要后退
    private EnemyMovementControl _enemyMovementControl;
    private EnemyCombatControl _enemyCombatControl;

    private int _actionIndex;//动作索引，不同的值代表不同的动作
    private int _lastActionIndex;//上一次执行的动作
    private float _actionTimer;//动作持续时间

    public override void OnAwake()
    {
        _enemyMovementControl=GetComponent<EnemyMovementControl>();
        _enemyCombatControl=GetComponent<EnemyCombatControl>();
        _lastActionIndex = _actionIndex;
        _actionTimer = 1f;
    }

    public override TaskStatus OnUpdate()
    {
        //判断一下，我们自身是否被指派攻击
        if (!_enemyCombatControl.GetAttackCommand())
        {
            if (DistanceForTarget() > 8f)
                _enemyMovementControl.SetAnimationMovementValue(0f, 1f);
            else if (DistanceForTarget() < 8.0f - 0.1f && DistanceForTarget() > 3f + 0.1f)
            {
                Freemovement();
                UpdateFreeAction();
            }
            else
            {
                _enemyMovementControl.SetAnimationMovementValue(0f, -1f);
            }
            return TaskStatus.Running;
        }
        else
        {
            //DevelopmentToos.WTF("冲冲冲");
        }
        return TaskStatus.Success;
    }

    private float DistanceForTarget() => DevelopmentToos.DistanceForTarget
        (EnemyManager.MainInstance.GetMainplayer(), _enemyMovementControl.transform);

    /// <summary>
    /// 执行动作
    /// </summary>
    private void Freemovement()
    {
        switch (_actionIndex)
        {
            case 0://向左移动
                _enemyMovementControl.SetAnimationMovementValue(-1f, 0f);
                break;
            case 1://向右移动
                _enemyMovementControl.SetAnimationMovementValue(1f, 0f);
                break;
            case 2:
                _enemyMovementControl.SetAnimationMovementValue(0f, 0f);
                break;
            case 3:
                _enemyMovementControl.SetAnimationMovementValue(-1f, 1f);
                break;
            case 4:
                _enemyMovementControl.SetAnimationMovementValue(1f, -1f);
                break;
        }
    }

    /// <summary>
    /// 更新动作持续时间
    /// </summary>
    private void UpdateFreeAction()
    {
        if (_actionTimer > 0f)
        {
            _actionTimer-=Time.deltaTime;
            if(_actionTimer <= 0f)
            {
                UpdateActionIndex();
            }
        }
    }

    /// <summary>
    /// 更新动作索引
    /// </summary>
    private void UpdateActionIndex()
    {
        _lastActionIndex=_actionIndex;
        _actionIndex = Random.Range(0, 5);
        _actionTimer = Random.Range(2, 5);
        if (_actionIndex == _lastActionIndex)
        {
            _actionIndex = Random.Range(0, 2);
        }
        if(_actionIndex==3|| _actionIndex == 4)
        {
            _actionTimer = 1f;
        }
    }
    //AI启动，先检测攻击指令
    //攻击指令美誉哦被激活，那么判断与目标的距离，过远，就靠近
    //抵达安全距离，指令没有被激活
    //执行其他动作
    //攻击指令激活，退出节点
}
