using GGG.Tool.Singleton;
using NB_FGT.Combat;
using NB_FGT.Movemrnt;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : Singleton<EnemyManager>
{
    private Transform _mainPlayer;
    [SerializeField] private List<GameObject> _allEnemies=new List<GameObject>();
    [SerializeField] private List<GameObject> _activeEnemies=new List<GameObject>();

    private WaitForSeconds _waitTime;
    private bool _closeAttackCommandCoroutine;//用来在外部控制关闭协程

    protected override void Awake()
    {
        base.Awake();
        _mainPlayer=GameObject.FindWithTag("Player").transform;
        _waitTime = new WaitForSeconds(6f);
    }

    private void Start()
    {
        initAcyiveEnemy();
        if (_activeEnemies.Count > 0)
        {
            _closeAttackCommandCoroutine = false;
        }
        StartCoroutine(EnableEnemyUnitAttackCommand());
    }

    public void AddEnemyUnit(GameObject enemy)
    {
        if (!_allEnemies.Contains(enemy))
        {
            _allEnemies.Add(enemy);
        }
    }

    public void RemoveEnemyUnit(GameObject enemy)
    {
        if (_activeEnemies.Contains(enemy))
        {
            // 禁用敌人身上的所有组件（除了 Transform）
            Component[] components = enemy.GetComponents<Component>();
            foreach (Component component in components)
            {
                // 跳过 Transform 组件
                if (!(component is Transform))
                {
                    // 使用反射来禁用组件（如果组件有 enabled 属性）
                    var enabledProperty = component.GetType().GetProperty("enabled");
                    if (enabledProperty != null && enabledProperty.CanWrite)
                    {
                        enabledProperty.SetValue(component, false);
                    }
                }
            }
            _activeEnemies.Remove(enemy);
        }
    }

    public Transform GetMainplayer() => _mainPlayer;

    IEnumerator EnableEnemyUnitAttackCommand()
    {
        if(_activeEnemies == null&&_activeEnemies.Count==0) yield break;//直接关闭

        while (_activeEnemies.Count > 0)
        {
            if (_closeAttackCommandCoroutine) yield break;

            var index = Random.Range(0, _activeEnemies.Count);
            if (index<_activeEnemies.Count)
            {
                GameObject temp = _activeEnemies[index];
                if (temp.TryGetComponent(out EnemyCombatControl enemyCombatControl))
                {
                    enemyCombatControl.SetAttackCommand(true);
                }
            }
            yield return _waitTime;
        }
        yield break;
    }

    public void StopAllActiveUnit()
    {
        //让当前所有激活的单位停止攻击
        foreach(var e in _allEnemies)
        {
            EnemyCombatControl enemyCombatControl;
            if(e.TryGetComponent(out enemyCombatControl))
            {
                enemyCombatControl.StopAllAction();
            }
        }
    }

    private void initAcyiveEnemy()
    {
        foreach (var e in _allEnemies)
        {
            if (e.activeSelf)
            {
                EnemyMovementControl enemyMovementControl;
                if(e.TryGetComponent(out enemyMovementControl))
                {
                    enemyMovementControl.EnableCharaterController(true);
                }
                _activeEnemies.Add(e);
            }
        }
    }

    public void CloseAttackCommandCoroutine()
    {
        _closeAttackCommandCoroutine=true;
        StopCoroutine(EnableEnemyUnitAttackCommand());
    }
}
