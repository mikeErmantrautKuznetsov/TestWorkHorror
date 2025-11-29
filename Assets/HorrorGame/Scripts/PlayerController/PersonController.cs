using UnityEngine;

public class PersonController : MonoBehaviour
{
    [SerializeField]
    private IControllable _controllable;
    [SerializeField]
    private Character _character;

    private void Start()
    {
        _controllable = _character.GetComponent<Character>();
    }

    private void FixedUpdate()
    {
        _controllable.MoveForward();
        _controllable.GravityController();
    }
}
