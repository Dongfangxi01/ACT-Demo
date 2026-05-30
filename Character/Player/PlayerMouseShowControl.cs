using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMouseShowControl : MonoBehaviour
{
    [SerializeField]private bool _showMouse;

    private void OnEnable()
    {
        GameEventManager.MainInstance.AddEventListening<bool>("设置鼠标显示", SetMouse);
    }

    private void OnDisable()
    {
        GameEventManager.MainInstance.RemoveEvent<bool>("设置鼠标显示", SetMouse);
    }
    private void Awake()
    {
        _showMouse = false;
    }

    private void Update()
    {
        SetMouseShow();
    }

    private void SetMouse(bool isShow)
    {
        _showMouse = isShow;
    }

    private void SetMouseShow()
    {
        if (_showMouse)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
