using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.iOS;

namespace NB_FGT.HealthData
{
    [CreateAssetMenu(fileName = "CharacterHealthInfo", menuName = "Creat/Character/HealthData/CharacterHealthInfo", order = 0)]
    public class CharacterHealthInfo : ScriptableObject
    {
        //最大生命值，最大体力值
        //当前生命值，当前体力值
        //是否死亡
        //当前体力是否充沛
        private float _currentHP;
        private float _currentStrength;
        public float _maxHP;
        public float _maxStrength;
        private bool _isDie=>(_currentHP<=0);
        public float MaxHP => _maxHP;
        public float MaxStrength => _maxStrength;
        public float CurrentHP=> _currentHP;
        public float CurrentStrength=> _currentStrength;
        public bool IsDie=> _isDie;

        //初始化时赋值
        public void InitCharacterHealthinfo()
        {
            _currentHP = _maxHP;
            _currentStrength = _maxStrength;
        }

        //生命值伤害、体力值伤害、生命值恢复、体力值恢复


        public void Damage(float damage)
        {
            //如果体力充沛，那么要扣除体力值
            //敌人现在正在攻击动作中，还没打到玩家，而被玩家打到
            _currentHP = Clmap(_currentHP, damage, 0f, _maxHP);

        }

        public void DamageToStrength(float damage)
        {       
            _currentStrength = Clmap(_currentStrength, damage, 0f, _maxStrength);
        }

        public void AddHP(float hp)
        {
            _currentHP = Clmap(_currentHP, hp, 0f, _maxHP, true);
        }

        public void AddStrength(float strength)
        {
            _currentStrength = Clmap(_currentStrength, strength, 0f, _maxStrength, true);
            if (_currentStrength >= _maxStrength)
            {
               
            }
        }

        //根据 Add 判断是加还是减
        //Add = true → 计算 value + offsetValue
        //Add = false → 计算 value - offsetValue
        //把计算后的结果限制在[min, max] 范围内
        //比 min 小 → 返回 min
        //比 max 大 → 返回 max
        //在中间 → 返回计算后的值

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value">原始数值</param>
        /// <param name="offsetValue">偏移量</param>
        /// <param name="min">最小值</param>
        /// <param name="max">最大值</param>
        /// <param name="Add">加还是减</param>
        /// <returns></returns>
        private float Clmap(float value,float offsetValue, float min,float max,bool Add=false)
        {
            return Mathf.Clamp((Add) ? value + offsetValue : value - offsetValue,min,max);
        }
    }
}