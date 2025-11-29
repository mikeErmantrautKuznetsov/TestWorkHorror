using UnityEngine;

public class Character : MonoBehaviour, IControllable
{
    [SerializeField]
    private float _speedPlayer;
    [SerializeField]
    private float _distanceGround;
    [SerializeField]
    private float _gravity;

    [SerializeField]
    private Transform _groundCheck;
    [SerializeField]
    private Transform _playerBody;

    [SerializeField]
    private LayerMask _groundMask;

    [SerializeField]
    private CharacterController _controller;

    [SerializeField]
    private bool _isGrounded;

    private Vector3 _velocity;

    private const string _horizontalMoveX = "Horizontal";
    private const string _verticalMoveY = "Vertical";

    public void MoveForward()
    {
        float moveX = Input.GetAxis(_horizontalMoveX);
        float moveY = Input.GetAxis(_verticalMoveY);

        Vector3 move = _playerBody.forward * moveY + _playerBody.right * moveX;
        _controller.Move(move * _speedPlayer * Time.deltaTime);
    }

    public void GravityController()
    {
        _isGrounded = Physics.CheckSphere(_groundCheck.position, _distanceGround, _groundMask);

        if (_isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }

        _velocity.y += _gravity * Time.deltaTime;

        _controller.Move(_velocity * Time.deltaTime);
    }
}
