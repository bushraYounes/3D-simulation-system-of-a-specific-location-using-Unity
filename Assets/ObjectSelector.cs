using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSelector : MonoBehaviour
{

    Camera cam;

    //public Material mainColor;
    //public Material secondaryColor;
    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void Update()
    {

        if (Input.GetMouseButtonUp(0))
        {
            RaycastHit hit;
            if (Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out hit))
            {
                //if (hit.collider.gameObject.name == "Cube")
                //{
                //    //if (hit.collider.gameObject.GetComponent<Renderer>().material == mainColor)
                //        hit.collider.gameObject.GetComponent<Renderer>().material = secondaryColor;
                //    //else
                //        //hit.collider.gameObject.GetComponent<Renderer>().material = mainColor;
                //}
                //var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                //capsule.transform.position = hit.point;
                string[] nameParts = hit.transform.name.Split('_');
                if (nameParts[0] == "Road")
                {
                    CreatePerson personCreator = FindObjectOfType<CreatePerson>();
                    personCreator.RoadId = ulong.Parse(nameParts[nameParts.Length - 1]);
                    personCreator.PickRoad();

                    Debug.Log("RoadIds=== " + nameParts[nameParts.Length - 1]);
                }
            }
        }
        
    }
}
