using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NB_FGT.Assets;
using MieMieFrameTools;
public enum SoundType
{
    ATK,
    HIT,
    BLOCK,
    FOOT
}


public class PoolItemSound : PoolItemBase
{
    private AudioSource _audioSource;
    [SerializeField] private SoundType _type;
    [SerializeField] private AssetsSoundSO _soundAssets;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public override void Spawn()
    {
        //当自身被激活时播放声音，播放后会开始计时，0.3秒后自身隐藏
        PlaySound();
    }

    private void PlaySound()
    {
        _audioSource.clip=_soundAssets.GetAudioClip(_type);
        _audioSource.Play();
        StartRecycle();
    }

    private void StartRecycle()
    {
        GameTimerManager.MainInstance.TryUseOneTimer(0.5f, DisableSelf);
    }

    private void DisableSelf()
    {
        _audioSource.Stop();
        this.gameObject.SetActive(false);
    }
}
