using UnityEngine;
using UnityEngine.AI;

public class ClientBehaviorController : MonoBehaviour, IClientBehavior
{
    [SerializeField]
    private DataBaseGame _dataBaseGame;
    [SerializeField]
    private NavMeshAgent _meshAgent;
    [SerializeField]
    private Animator _animator;

    private float _distance;
    private float _distanceAttack = 1f;
    private string _targetTag = "Player";
    public bool StartFollow = false;

    private void OnEnable()
    {
        EventBus.Instance.Value.OnStartFollow += StartFollowClient;
    }

    private void OnDisable()
    {
        EventBus.Instance.Value.OnStartFollow -= StartFollowClient;
    }

    private void StartFollowClient()
    {
        StartFollow = true;
    }

    public void LookAtTarget()
    {
        transform.LookAt(_dataBaseGame.SortPoolObjects(_targetTag));
    }

    public void MoveToTarget()
    {
        if (StartFollow == true)
        {
            _distance = Vector3.Distance(_meshAgent.transform.position, _dataBaseGame.SortPoolObjects(_targetTag).transform.position);
            if (_distance < _distanceAttack)
            {
                _meshAgent.isStopped = true;
                Time.timeScale = 0;
            }
            else
            {
                _meshAgent.isStopped = false;
                _meshAgent.destination = _dataBaseGame.SortPoolObjects(_targetTag).transform.position;
                _animator.SetBool("Run", true);
            }
        }
    }
}
