using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace NB_FGT.Combodata
{
    [CreateAssetMenu(fileName = "Combo", menuName = "Creat/Character/Combo", order = 0)]
    public class CharacterComboSO : ScriptableObject
    {
        [SerializeField]private List<CharacterComboDataSO> _allComboData=new List<CharacterComboDataSO>();

        //拿到当前招式
        public CharacterComboDataSO TryGetCurrentAction(int index)
        {
            return _allComboData[index];
        }

        public string TryGetCurrentActionName(int index)
        {
            return _allComboData[index].ComboName;
        }

        public bool HasNextLATKCombo(int index)
        {
            return _allComboData[index].HasNextLATKCombo;
        }

        public bool HasNextRATKCombo(int index)
        {
            return _allComboData[index].HasNextRATKCombo;
        }

        //拿到当前索引对应的招式
        public CharacterComboSO TryGetLATKAction(int index)
        {
            if (_allComboData.Count == 0) return null;//连招表为空返回空

            return _allComboData[index].TryGetNextLATKCombo;
        }

        public CharacterComboSO TryGetRATKAction(int index)
        {
            if (_allComboData.Count == 0) return null;//连招表为空返回空

            return _allComboData[index].TryGetNextRATKCombo;
        }

        //拿到一共有几段伤害，具体使用有动画参数决定
        public ComboDamageInfo[] TryGetComboDamageInfo(int index)
        {
            if (_allComboData.Count == 0) return null;//连招表为空返回空

            return _allComboData[index].ComboDamageInfo;
        }

        public float TryGetColdTime(int index)
        {
            if (_allComboData.Count == 0) return 0f;//连招表为空返回空

            return _allComboData[index].ColdTime;
        }

        public float TryGetComboVerticalPositionOffset(int index)//拿到垂直偏移距离
        {
            if (_allComboData.Count == 0) return 0f;//连招表为空返回空

            return _allComboData[index].ComboVerticalPositionOffset;
        }

        public float TryGetComboHorizontalPositionOffset(int index)//拿到横向偏移距离
        {
            if (_allComboData.Count == 0) return 0f;//连招表为空返回空

            return _allComboData[index].ComboHorizontalPositionOffset;
        }

        public bool TryGetActionIsCanParry(int index)
        {
            return _allComboData[index].GetActionIsCanParry;
        }

        public int TryGethitOrParryMaxCount(int index) => _allComboData[index].GetHitAndParryNameMaxCount();

        //拿到处决镜头TimeLine
        public TimelineAsset TryGetFinishCamera(int index)
        {
            return _allComboData[index].GetFinishCamera();
        }

        //拿到是否开启动画匹配
        public bool TryGetEnableMatchPosition(int index)
        {
            if (_allComboData.Count == 0) return false;
            return _allComboData[index].EnableMatchPosition;
        }

        //拿到匹配开始时间
        public float TryGetMatchStartTime(int index)
        {
            if (_allComboData.Count == 0) return 0f;
            return _allComboData[index].MatchStartTime;
        }

        //拿到匹配结束时间
        public float TryGetMatchEndTime(int index)
        {
            if (_allComboData.Count == 0) return 0f;
            return _allComboData[index].MatchEndTime;
        }

        //拿到有效距离
        public float TryGetMatchDistance(int index)
        {
            if (_allComboData.Count == 0) return 1f;
            return _allComboData[index].MatchDistance;
        }

        //拿到面向敌人时间
        public float TryGetLookAtEnemyTime(int index)
        {
            if (_allComboData.Count == 0) return 0.25f;
            return _allComboData[index].LookAtEnemyTime;
        }

        public int TryGetComboMaxCount()=>_allComboData.Count;
    }
}
