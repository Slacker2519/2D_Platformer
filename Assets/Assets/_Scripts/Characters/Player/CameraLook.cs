using UnityEngine;

public class CameraLook : MonoBehaviour
{
    private Controller _controller;
    private PlayerStateMachine _player;
    
    [SerializeField] private float _lookUpDistance = 3f;
    [SerializeField] private float _lookDownDistance = -3f;
    [SerializeField] private float _holdDelay = .4f;
    [SerializeField] private float _smoothTime = .15f;

    private Vector3 _basePosition;
    private float _holdTimer;
    private float _offsetY;
    private float _velocity;

    private void Awake()
    {
        _controller = GetComponentInParent<Controller>(); 
        _player = GetComponentInParent<PlayerStateMachine>();
        _basePosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        float input = _controller.LookInput;
        bool canLook = _player.IsGrounded && Mathf.Abs(_controller.MoveInput) < .01f;
        float target = 0f;

        if (canLook && Mathf.Abs(input) > 0.5f)
        {
            _holdTimer += Time.deltaTime;
            if (_holdTimer >= _holdDelay)
                target = input > 0f ? _lookUpDistance : _lookDownDistance;
        }
        else
        {
            _holdTimer = 0f;
        }

        _offsetY = Mathf.SmoothDamp(_offsetY, target, ref _velocity, _smoothTime);
        transform.localPosition = _basePosition + Vector3.up * _offsetY;
    }
}
