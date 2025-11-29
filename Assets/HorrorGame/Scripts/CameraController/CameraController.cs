using UnityEngine;

public class CameraController : MonoBehaviour, ICameraController
{
    [SerializeField]
    private float _sensitivity;
    [SerializeField]
    private float _clampDown;
    [SerializeField]
    private float _clampUp;
    private float _rotationX;

    [SerializeField]
    private Transform _playerBody;

    private string _horizontalMouseX = "Mouse X";
    private string _verticalMouseY = "Mouse Y";

    public void CameraRotation()
    {
        float mouseX = Input.GetAxis(_horizontalMouseX) * _sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis(_verticalMouseY) * _sensitivity * Time.deltaTime;

        _rotationX -= mouseY;

        _rotationX = Mathf.Clamp(_rotationX, -_clampDown, _clampUp);

        transform.localRotation = Quaternion.Euler(_rotationX, 0, 0f);
        _playerBody.Rotate(Vector3.up * mouseX);
    }
}
