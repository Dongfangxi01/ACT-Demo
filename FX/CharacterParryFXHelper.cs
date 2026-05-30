using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterParryFXHelper : MonoBehaviour, IFX
{
    [SerializeField]private ParticleSystem _particleSystem;

    private void Awake()
    {
        _particleSystem = GetComponentInChildren<ParticleSystem>();
    }

    public void Play()
    {
        _particleSystem.Play();
    }
}
