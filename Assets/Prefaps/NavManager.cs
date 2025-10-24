using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavManager : MonoBehaviour
{
    private List<Vector3> _paths = new List<Vector3>();
    private int _index = 1;

    public void SetPaths(List<Vector3> paths)
    {
        _paths = paths;
    }

    private void Start()
    {
        transform.LookAt(_paths[_index]);
    }

    private void Update()
    {
        if (Vector3.Distance(_paths[_index], transform.position) < 0.1f && _index < _paths.Count)
        {
            transform.LookAt(_paths[_index]);
           
            _index++;
            
        }
        transform.position = Vector3.MoveTowards(transform.position, _paths[_index], Time.deltaTime);

    }
}
