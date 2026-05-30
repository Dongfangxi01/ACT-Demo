using BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUIControl : MonoBehaviour
{
    [SerializeField] private GameObject _bagUI;
    [SerializeField] private GameObject _taskUI;
    [SerializeField] private GameObject _playerUI;

    [SerializeField] private bool _isShowBagUI;
    [SerializeField] private bool _isShowTaskUI;
    [SerializeField] private bool _isShowPlayerUI;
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
        _isShowPlayerUI = true;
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
        _bagUI.SetActive(_isShowBagUI);
        _taskUI.SetActive(_isShowTaskUI);

        if (_isShowBagUI)
        {
            GameEventManager.MainInstance.CallEvent("设置鼠标显示", true);
            _isShowTaskUI=false;
            Time.timeScale = 0.0f;
        }
        else if (_isShowTaskUI)
        {
            GameEventManager.MainInstance.CallEvent("设置鼠标显示", true);
            _isShowBagUI = false;
            Time.timeScale = 0.0f;
        }
        else if (_inDialogue)
        {
            GameEventManager.MainInstance.CallEvent("设置鼠标显示", true);
        }
        else
        {
            GameEventManager.MainInstance.CallEvent("设置鼠标显示", false);
            Time.timeScale = 1.0f;
        }
    }
}
