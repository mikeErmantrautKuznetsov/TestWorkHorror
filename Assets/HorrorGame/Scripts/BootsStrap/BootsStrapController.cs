using UnityEngine;

public class BootsStrapController : MonoBehaviour
{
    [SerializeField]
    private ClientFactory _factoryClient;
    [SerializeField]
    private DataBaseGame _dataBaseGame;
    [SerializeField]
    private AudioSource _audioSource;

    private void Start()
    {
        _audioSource.Stop();
        _dataBaseGame.DestroyEverythingObjects();
        _factoryClient.Spawn();
    }
}
