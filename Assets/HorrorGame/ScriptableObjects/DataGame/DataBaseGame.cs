using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DataBaseGame", menuName = "Scriptable Objects/DataBaseGame")]
public class DataBaseGame : ScriptableObject
{
    [SerializeField]
    private List<GameObject> _listGameObject;

    public void AddObject(GameObject gameObject)
    {
        _listGameObject.Add(gameObject);
    }

    public void DestroyGameObject(GameObject gameObject)
    {
        Destroy(gameObject);
    }

    public void ActiveGameObject()
    {
        for (int i = 0; i < _listGameObject.Count; i++)
        {
            if (_listGameObject[i].gameObject.activeSelf == true
                && _listGameObject[i].gameObject != _listGameObject[i].gameObject.CompareTag("Player"))
            {
                _listGameObject[i].SetActive(false);
            }
            else
            {
                _listGameObject[i].SetActive(true);
            }
        }
    }

    public Transform SortPoolObjects(string nameGameObject)
    {
        for (int i = 0; i < _listGameObject.Count; i++)
        {
            if (_listGameObject[i].gameObject == _listGameObject[i].gameObject.CompareTag(nameGameObject))
            {
                return _listGameObject[i].transform;
            }
        }
        return null;
    }

    public void DestroyEverythingObjects()
    {
        for (int i = 0; i < _listGameObject.Count; i++)
        {
            DestroyGameObject(_listGameObject[i]);
            ClearList();
        }
    }

    public void ClearList()
    {
        _listGameObject.Clear();
    }
}
