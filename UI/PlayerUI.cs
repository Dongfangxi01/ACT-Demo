using NB_FGT.HealthData;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public Image _healthImage;
    public Image _strengthImage;

    public Image _bossHealthImage;
    public Image _bossStrengthImage;

    [Header("缓冲设置")]
    [SerializeField] private float _smoothSpeed = 5f;
    
    private float _targetHealthFill;
    private float _targetStrengthFill;
    private float _targetBossHealthFill;
    private float _targetBossStrengthFill;

    private void OnEnable()
    {
        GameEventManager.MainInstance.AddEventListening<CharacterHealthInfo>("更新健康UI", UpdatePlayerImg);
        GameEventManager.MainInstance.AddEventListening<CharacterHealthInfo>("更新Boss健康UI", UpdateBossImg);
    }

    private void OnDisable()
    {
        GameEventManager.MainInstance.RemoveEvent<CharacterHealthInfo>("更新健康UI", UpdatePlayerImg);
        GameEventManager.MainInstance.RemoveEvent<CharacterHealthInfo>("更新Boss健康UI", UpdateBossImg);
    }

    private void Update()
    {
        _healthImage.fillAmount = Mathf.Lerp(_healthImage.fillAmount, _targetHealthFill, Time.deltaTime * _smoothSpeed);
        _strengthImage.fillAmount = Mathf.Lerp(_strengthImage.fillAmount, _targetStrengthFill, Time.deltaTime * _smoothSpeed);
        
        if (_bossHealthImage != null)
        {
            _bossHealthImage.fillAmount = Mathf.Lerp(_bossHealthImage.fillAmount, _targetBossHealthFill, Time.deltaTime * _smoothSpeed);
        }
        if (_bossStrengthImage != null)
        {
            _bossStrengthImage.fillAmount = Mathf.Lerp(_bossStrengthImage.fillAmount, _targetBossStrengthFill, Time.deltaTime * _smoothSpeed);
        }
    }

    public void UpdatePlayerImg(CharacterHealthInfo healthInfo)
    {
        _targetHealthFill = healthInfo.CurrentHP / healthInfo.MaxHP;
        _targetStrengthFill = healthInfo.CurrentStrength / healthInfo.MaxStrength;
    }

    public void UpdateBossImg(CharacterHealthInfo healthInfo)
    {
        _targetBossHealthFill = healthInfo.CurrentHP / healthInfo.MaxHP;
        _targetBossStrengthFill = healthInfo.CurrentStrength / healthInfo.MaxStrength;
    }
}
