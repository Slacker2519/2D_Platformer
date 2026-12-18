using System;
using UnityEngine;
using UnityEngine.Playables;

public class PlayerVisual : MonoBehaviour
{
    private PlayerStateMachine _player;
    private Controller _controller;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private ParticleSystem _particleSystem;
    private ParticleSystemRenderer _particleSystemRenderer;
    private PlayerStates _currentState = (PlayerStates)(-1);
    
    private void Awake()
    {
        _player = GetComponentInParent<PlayerStateMachine>();
        _controller = GetComponentInParent<Controller>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponentInParent<Animator>();
        _particleSystem = _player.GetComponentInChildren<ParticleSystem>();
        _particleSystemRenderer = _particleSystem.GetComponent<ParticleSystemRenderer>();
    }

    private void OnEnable()
    {
        _player.OnAnimationChanged += Play;
        _controller.OnFaceDirectionChanged += Flip;
    }

    private static readonly int[] StateHashes = BuildHashes();

    private static int[] BuildHashes()
    {
        var names = System.Enum.GetNames(typeof(PlayerStates));
        var hashes = new int[names.Length];
        for (int i = 0; i < names.Length; i++)
            hashes[i] = Animator.StringToHash(names[i]);
        return hashes;
    }

    private void Play(PlayerStates state)
    {
        if (state == _currentState) return;
        _currentState = state;
        _animator.Play(StateHashes[(int)state]);
        
        if (state == PlayerStates.Dash)
            StartAfterImage();
        else if (_particleSystem.isEmitting)
            _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void StartAfterImage()
    {
        print("start dash effect");
        _particleSystemRenderer.flip = new Vector3(_spriteRenderer.flipX ? 1f : 0f, 0f, 0f);
        _particleSystem.Play();
    }

    private void Flip(float direction) => _spriteRenderer.flipX = direction < 0;

    private void OnDisable()
    {
        _player.OnAnimationChanged -= Play;
        _controller.OnFaceDirectionChanged -= Flip;
    }
}
