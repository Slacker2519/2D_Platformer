using System;
using UnityEngine;
using UnityEngine.Playables;

public class PlayerVisual : MonoBehaviour
{
    private PlayerStateMachine _player;
    private Controller _controller;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private PlayerStates _currentState = (PlayerStates)(-1);
    
    private void Awake()
    {
        _player = GetComponentInParent<PlayerStateMachine>();
        _controller = GetComponentInParent<Controller>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponentInParent<Animator>();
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
    }

    private void Flip(float direction) => _spriteRenderer.flipX = direction < 0;

    private void OnDisable()
    {
        _player.OnAnimationChanged -= Play;
        _controller.OnFaceDirectionChanged -= Flip;
    }
}
