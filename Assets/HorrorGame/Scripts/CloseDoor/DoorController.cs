using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField]
    private AudioClip _audioClipCloseDoor;
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private DataBaseGame _dataBaseGame;

    private void OnEnable()
    {
        EventBus.Instance.Value.OnCloseDoor += CloseDoorPlaySound;

    }

    private void OnDisable()
    {
        EventBus.Instance.Value.OnCloseDoor -= CloseDoorPlaySound;
    }

    private void CloseDoorPlaySound()
    {
        _audioSource.PlayOneShot(_audioClipCloseDoor);
    }

    public void ChangeModel()
    {
        _dataBaseGame.ActiveGameObject();
    }
}
