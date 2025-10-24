using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CreatePerson : MonoBehaviour
{
    [SerializeField] private GameObject person;
    private MapReader map;
    private List<Vector3> Path = new List<Vector3>();
    private float moveSpeed = 0.2f;
    public ulong RoadId;
    //private CharacterController cc;//= GetComponent<CharacterController>();
    // Start is called before the first frame update

    //private void OnEnable()
    //{
    //    MapReader.OnMapReady += PickRoad;
    //}

    //private void OnDisable()
    //{
    //    MapReader.OnMapReady -= PickRoad;
    //}

    public void PickRoad()
    {
        //    for(int i=0;i<10;i++)
        //    {
        //        Vector3 v = new Vector3(i, 0, i);
        //        Path.Add(v);
        //    }
        map = FindObjectOfType<MapReader>();
        if (map.IsReady)
        {

            //OsmWay personPath = map.GetRoad();

            OsmWay personPath = map.ways.Find(way => way.ID == RoadId);
            List<OsmNode> pathNodes = new List<OsmNode>();
            for (int i = 0; i < personPath.NodeIDs.Count; i++)
            {
                OsmNode p = map.nodes[personPath.NodeIDs[i]];
                pathNodes.Add(p);
                Path.Add(p);
                //Debug.Log("path: " + p.X + "    " + p.Y + "   " + p.Z);
            }

        }
        //cc = GetComponent<CharacterController>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject walker = Instantiate(person, Path[0], Quaternion.identity);
            walker.GetComponent<NavManager>().SetPaths(Path);
        }
    }


    //void MoveTowardsTarget(Vector3 target)
    //{

    //    var offset = target - transform.position;
    //    //Get the difference.
    //    if (offset.magnitude > .1f)
    //    {
    //        //If we're further away than .1 unit, move towards the target.
    //        //The minimum allowable tolerance varies with the speed of the object and the framerate. 
    //        // 2 * tolerance must be >= moveSpeed / framerate or the object will jump right over the stop.
    //        offset = offset.normalized * moveSpeed;
    //        //normalize it and account for movement speed.
    //        cc.Move(offset * Time.deltaTime);
    //        //actually move the character.
    //    }
    //}
}
