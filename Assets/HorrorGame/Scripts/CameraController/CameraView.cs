using UnityEngine;

public class CameraView : MonoBehaviour
{
    private ICameraController _cameraController;

    [SerializeField]
    private GameObject _cameraControllerObject;

    private void Start()
    {
        _cameraController = _cameraControllerObject.GetComponent<ICameraController>();
    }

    private void Update()
    {
        _cameraController.CameraRotation();
    }
}
