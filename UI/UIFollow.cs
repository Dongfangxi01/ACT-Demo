using NB_FGT.HealthData;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIFollow : MonoBehaviour
{
    public Transform _target;
    public Vector3 _worldOffset;
    private Camera _camera;
    private RectTransform _rectTransform;

    public Image _healthImage;
    public Image _strengthImage;

    [Header("缓冲设置")]
    [SerializeField] private float _smoothSpeed = 5f;

    private float _targetHealthFill;
    private float _targetStrengthFill;

    private void OnEnable()
    {
        GameEventManager.MainInstance.AddEventListening<CharacterHealthInfo, Transform>("更新敌人UI", UpdateEnemyImg);
        GameEventManager.MainInstance.AddEventListening<Transform>("隐藏敌人UI", HidUI);
    }

    private void OnDisable()
    {
        GameEventManager.MainInstance.RemoveEvent<CharacterHealthInfo, Transform>("更新敌人UI", UpdateEnemyImg);
        GameEventManager.MainInstance.RemoveEvent<Transform>("隐藏敌人UI", HidUI);
    }

    // Start is called before the first frame update
    void Start()
    {
        _camera=Camera.main;
        _rectTransform=GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 _worldPoint= _target.position+ _worldOffset;
        Vector2 _screenPoint=_camera.WorldToScreenPoint(_worldPoint);
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)_rectTransform.parent, _screenPoint, null, out Vector2 _localPoint);
        _rectTransform.localPosition = _localPoint;

        _healthImage.fillAmount = Mathf.Lerp(_healthImage.fillAmount, _targetHealthFill, Time.deltaTime * _smoothSpeed);
        _strengthImage.fillAmount = Mathf.Lerp(_strengthImage.fillAmount, _targetStrengthFill, Time.deltaTime * _smoothSpeed);
    }

    public void UpdateEnemyImg(CharacterHealthInfo healthInfo,Transform self)
    {
        if (self != _target) return;

        _targetHealthFill = healthInfo.CurrentHP / healthInfo.MaxHP;
        _targetStrengthFill = healthInfo.CurrentStrength / healthInfo.MaxStrength;
    }

    private void HidUI(Transform uiHolder)
    {
        if (uiHolder != _target) return;
        
        gameObject.SetActive(false);
    }
}
