using NB_FGT.Combat;
using NB_FGT.Movemrnt;
using NodeCanvas.DialogueTrees;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDialogueControl : MonoBehaviour
{
    [SerializeField] private float _dialogueRange = 1.5f;
    [SerializeField] public LayerMask _dialogueLayer;
    [SerializeField] private DialogueTreeController _dialogueTreeController;

    [SerializeField] private TP_CameraControl _cameraControl;
    private PlayerMovementControl _movementControl;
    private PlayerClimbControl _climbControl;
    private PlayerCombatControl _combatControl;

    private void OnEnable()
    {
        GameEventManager.MainInstance.AddEventListening("进入对话", EnterDialogue);
        GameEventManager.MainInstance.AddEventListening("退出对话", ExitDialogue);
    }

    private void OnDisable()
    {
        GameEventManager.MainInstance.RemoveEvent("进入对话", EnterDialogue);
        GameEventManager.MainInstance.RemoveEvent("退出对话", ExitDialogue);
    }

    private void Awake()
    {
        _movementControl=GetComponent<PlayerMovementControl>();
        _climbControl = GetComponent<PlayerClimbControl>();
        _combatControl = GetComponent<PlayerCombatControl>();
    }

    void Update()
    {
        //ShowMouse();
        CheckDialogueInput();
    }

    private void CheckDialogueInput()
    {
        if (GameInputManager.MainInstance.TakeOut)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, _dialogueRange, _dialogueLayer, QueryTriggerInteraction.Ignore);

            if (hits.Length == 0) return;

            Collider closestHit = null;
            float closestDistance = float.MaxValue;

            foreach (Collider hit in hits)
            {
                float distance = Vector3.Distance(transform.position, hit.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestHit = hit;
                }
            }

            if (closestHit != null)
            {
                _dialogueTreeController = closestHit.GetComponent<DialogueTreeController>();
                if (_dialogueTreeController != null)
                {
                    GameEventManager.MainInstance.CallEvent("进入对话");
                    _dialogueTreeController.StartDialogue();
                }
            }
        }
    }

    private void EnterDialogue()
    {
        _cameraControl.enabled = false;
        _movementControl.enabled = false;
        _climbControl.enabled = false;
        _combatControl.enabled = false;
        GameEventManager.MainInstance.CallEvent("是否处于对话状态", true);
    }

    private void ExitDialogue()
    {
        _cameraControl.enabled = true;
        _movementControl.enabled = true;
        _climbControl.enabled = true;
        _combatControl.enabled = true;
        GameEventManager.MainInstance.CallEvent("是否处于对话状态", false);
    }
}
