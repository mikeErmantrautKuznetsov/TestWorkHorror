using UnityEngine;

public abstract class AbstractionFactory : MonoBehaviour
{
    public abstract GameObject CreateGameObjects(Enum enemyType, Vector3 position);
}
