using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace NB_FGT.Event
{
    public class AnimationEvent : MonoBehaviour
    {
        private void PlaySound(string name)
        {
            GamePoolManager.MainInstance.TryGetPoolItem(name,transform.position,Quaternion.identity);
        }

        private void PlayerRecoveryAnimationEvent(float _recoveryValue)
        {
            GameEventManager.MainInstance.CallEvent("玩家喝药", _recoveryValue);
        }
    }
}