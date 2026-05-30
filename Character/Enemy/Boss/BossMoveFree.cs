using NB_FGT.Combat;
using NB_FGT.Movemrnt;
using NodeCanvas.Framework;
using NodeCanvas.Tasks.Actions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMoveFree : ActionTask
{
    private EnemyMovementControl _enemyMovementControl;

    private int _actionIndex;//动作索引，不同的值代表不同的动作
    private int _lastActionIndex;//上一次执行的动作
    private float _actionTimer;//动作持续时间

    protected override void OnExecute()
    {
        _enemyMovementControl = agent.GetComponent<EnemyMovementControl>();
        _lastActionIndex = _actionIndex;
        _actionTimer = 1f;
    }

    protected override void OnUpdate()
    {
        Freemovement();
        UpdateFreeAction();
        EndAction();
    }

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
            _actionTimer -= Time.deltaTime;
            if (_actionTimer <= 0f)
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
        _lastActionIndex = _actionIndex;
        _actionIndex = Random.Range(0, 5);
        _actionTimer = Random.Range(2, 5);
        if (_actionIndex == _lastActionIndex)
        {
            _actionIndex = Random.Range(0, 2);
        }
        if (_actionIndex == 3 || _actionIndex == 4)
        {
            _actionTimer = 1f;
        }
    }
}
