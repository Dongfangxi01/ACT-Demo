using BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBagAndTaskUIControl : MonoBehaviour
{
    [SerializeField] private GameObject _bagUI;
    [SerializeField] private GameObject _taskUI;
    [SerializeField] private GameObject _playerUI;

    [SerializeField] private bool _isShowBagUI;
    [SerializeField] private bool _isShowTaskUI;
    [SerializeField] private bool _inDialogue;

    private void OnEnable()
    {
        GameEventManager.MainInstance.AddEventListening<bool>("是否处于对话状态", SetDialogueState);
    }

    private void OnDisable()
    {
        GameEventManager.MainInstance.RemoveEvent<bool>("是否处于对话状态", SetDialogueState);
    }

    private void SetDialogueState(bool dialogueState)
    {
        _inDialogue=dialogueState;
    }

    private void Awake()
    {
        _bagUI.SetActive(false);
        _taskUI.SetActive(false);
        _playerUI.SetActive(true);

        _isShowBagUI = false;
        _isShowTaskUI = false;
    }

    private void Update()
    {
        PlayerUIInput();
        SetUIShow();
    }

    private void PlayerUIInput()
    {
        if (!_inDialogue)
        {
            if (GameInputManager.MainInstance.Task)
            {
                _isShowTaskUI = !_isShowTaskUI;
            }

            if (GameInputManager.MainInstance.Bag)
            {
                _isShowBagUI = !_isShowBagUI;
            }
        }
    }

    private void SetUIShow()
    {
        // 对话状态下，三个UI都不显示
        if (_inDialogue)
        {
            _bagUI.SetActive(false);
            _taskUI.SetActive(false);
            _playerUI.SetActive(false);
            _isShowBagUI = false;
            _isShowTaskUI = false;
            GameEventManager.MainInstance.CallEvent("设置鼠标显示", true);
            Time.timeScale = 1.0f;
            return;
        }

        // 背包或任务UI显示时
        if (_isShowBagUI || _isShowTaskUI)
        {
            _bagUI.SetActive(_isShowBagUI);
            _taskUI.SetActive(_isShowTaskUI);
            _playerUI.SetActive(false);
            GameEventManager.MainInstance.CallEvent("设置鼠标显示", true);
            Time.timeScale = 0.0f;
            
            // 互斥：两个UI不能同时显示
            if (_isShowBagUI)
            {
                _isShowTaskUI = false;
            }
            else if (_isShowTaskUI)
            {
                _isShowBagUI = false;
            }
        }
        // 都不显示时，显示玩家UI
        else
        {
            _bagUI.SetActive(false);
            _taskUI.SetActive(false);
            _playerUI.SetActive(true);
            GameEventManager.MainInstance.CallEvent("设置鼠标显示", false);
            Time.timeScale = 1.0f;
        }
    }
}
