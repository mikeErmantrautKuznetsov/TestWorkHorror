using UnityEngine;

public class TriggerStartFollow : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSourceMachine;
    [SerializeField]
    private GameObject _textRun;
    [SerializeField]
    private GameObject _giveCoffee;
    [SerializeField]
    private GameObject _collisionFirstTask;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            _audioSourceMachine.Play();
            _giveCoffee.SetActive(false);
            _collisionFirstTask.SetActive(false);
            _textRun.SetActive(true);
            EventBus.Instance.Value.OnStartFollow?.Invoke();
        }
    }
}
