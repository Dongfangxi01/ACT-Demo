using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace NB_FGT.Combodata
{
    [CreateAssetMenu(fileName = "ComboData", menuName = "Creat/Character/ComboData", order = 0)]
    public class CharacterComboDataSO : ScriptableObject
    {
        //招式名称（某个动画片段的名字），播放某个动画，只要取得某个动作的动作名字
        [SerializeField] private string _comboName;
        [SerializeField] private ComboDamageInfo[] _comboDamageInfo;
        [SerializeField] private float _coldTime;//衔接下一段攻击的间隔时间
        [SerializeField] private float _comboVerticalPositionOffset;//垂直偏移距离
        [SerializeField] private float _comboHorizontalPositionOffset;//横向偏移距离
        [SerializeField] private CharacterComboSO _nextLATKCombo;
        [SerializeField] private CharacterComboSO _nextRATKCombo;
        [SerializeField] private bool _isCanParry=true;

        [SerializeField, Header("动画匹配")] private bool _enableMatchPosition = true;//是否开启动画匹配
        [SerializeField] private float _matchStartTime = 0f;//匹配开始时间
        [SerializeField] private float _matchEndTime = 0.8f;//匹配结束时间
        [SerializeField] private float _matchDistance = 1f;//有效距离

        [SerializeField, Header("面向敌人")] private float _lookAtEnemyTime = 0.25f;//面向敌人的结束时间

        [SerializeField,Header("动作的镜头序列")] private TimelineAsset _finishCamera;

        public string ComboName => _comboName;

        public ComboDamageInfo[] ComboDamageInfo => _comboDamageInfo;

        public float ColdTime => _coldTime;

        public float ComboVerticalPositionOffset => _comboVerticalPositionOffset;

        public float ComboHorizontalPositionOffset => _comboHorizontalPositionOffset;

        //获得当前动作的最大受伤数
        public int GetHitAndParryNameMaxCount() => _comboName.Length;

        public bool HasNextLATKCombo  =>_nextLATKCombo != null;

        public CharacterComboSO TryGetNextLATKCombo => _nextLATKCombo;

        public bool HasNextRATKCombo =>_nextRATKCombo != null;

        public CharacterComboSO TryGetNextRATKCombo => _nextRATKCombo;

        public bool GetActionIsCanParry => _isCanParry;

        public TimelineAsset GetFinishCamera() => _finishCamera;

        public bool EnableMatchPosition => _enableMatchPosition;
        public float MatchStartTime => _matchStartTime;
        public float MatchEndTime => _matchEndTime;
        public float MatchDistance => _matchDistance;

        public float LookAtEnemyTime => _lookAtEnemyTime;
    }

    [System.Serializable]
    public class ComboDamageInfo
    {
        public float Damage;
        public string HitName;
        public string ParryName;
    }
}