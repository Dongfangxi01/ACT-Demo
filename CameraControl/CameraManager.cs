using Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("相机引用")]
    public CinemachineFreeLook _freeLookCam;
    public CinemachineVirtualCamera _lockOnCam;
    public Transform _player;

    // 当前锁定的敌人
    private Transform _currentLockEnemy;
    // 备份FreeLook原始转速
    private float _originalXSpeed;
    private float _originalYSpeed;
    // 相机专用看向目标（不会移动敌人，修复BUG）
    private Transform _cameraLookTarget;

    private void Awake()
    {
        // 备份自由相机速度
        if (_freeLookCam != null)
        {
            _originalXSpeed = _freeLookCam.m_XAxis.m_MaxSpeed;
            _originalYSpeed = _freeLookCam.m_YAxis.m_MaxSpeed;
        }

        // 创建一个空物体，专门给相机看向中点（绝对不修改敌人/玩家位置）
        GameObject lookObj = new GameObject("CameraLockLookTarget");
        _cameraLookTarget = lookObj.transform;
        // 初始隐藏，不影响场景
        lookObj.hideFlags = HideFlags.HideInHierarchy;
    }

    private void OnEnable()
    {
        GameEventManager.MainInstance.AddEventListening<Transform>("切换索敌相机", LockEnemy);
        GameEventManager.MainInstance.AddEventListening("退出索敌相机", UnLockEnemy);
    }

    private void OnDisable()
    {
        GameEventManager.MainInstance.RemoveEvent<Transform>("切换索敌相机", LockEnemy);
        GameEventManager.MainInstance.RemoveEvent("退出索敌相机", UnLockEnemy);
    }

    private void LateUpdate()
    {
        // 仅锁敌激活时，更新中点位置
        if (_lockOnCam.enabled && _currentLockEnemy != null && _player != null)
        {
            // 计算玩家和敌人的中点
            Vector3 midPos = (_player.position + _currentLockEnemy.position) / 2f;
            // 只修改【专用目标点】的位置，不碰敌人和玩家！
            _cameraLookTarget.position = midPos;
        }
    }

    private void LockEnemy(Transform enemy)
    {
        if (enemy == null || _lockOnCam == null || _freeLookCam == null) return;

        _currentLockEnemy = enemy;
        // 启用锁敌相机（优先级11自动切换）
        
        _lockOnCam.enabled = false;
        // 相机看向我们创建的专用中点目标
        _lockOnCam.LookAt = _cameraLookTarget;

        // 禁用自由视角输入
        _freeLookCam.m_XAxis.m_MaxSpeed = 0;
        _freeLookCam.m_YAxis.m_MaxSpeed = 0;
    }

    private void UnLockEnemy()
    {
        if (_lockOnCam == null || _freeLookCam == null) return;

        // 禁用锁敌相机 → 自动切回FreeLook
        _lockOnCam.enabled = false;
        _currentLockEnemy = null;
        _lockOnCam.LookAt = null;

        // 恢复自由视角操作
        _freeLookCam.m_XAxis.m_MaxSpeed = _originalXSpeed;
        _freeLookCam.m_YAxis.m_MaxSpeed = _originalYSpeed;
    }
}