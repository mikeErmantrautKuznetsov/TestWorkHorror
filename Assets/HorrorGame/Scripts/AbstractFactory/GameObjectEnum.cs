using UnityEngine;

public class GameObjectEnum : MonoBehaviour
{
    [SerializeField]
    private Enum _typeObject;

    public Enum TypeGameObject()
    {
        return _typeObject;
    }
}
