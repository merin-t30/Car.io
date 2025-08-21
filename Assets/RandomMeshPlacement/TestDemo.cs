using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestDemo : MonoBehaviour
{
  public   GameObject testInstaObj;
    MeshFilter mF;
    Vector3 meshCentre;
    // Start is called before the first frame update
    void Startdup()
    {
        mF = GetComponent<MeshFilter>();

        Vector3 sumVector = Vector3.zero;
        for (int i = 0; i < mF.GetComponent<MeshFilter>().mesh.vertices.Length; i++)
        {
            sumVector += mF.GetComponent<MeshFilter>().mesh.vertices[i];
        }
       // Debug.LogError("MeanVector" + sumVector / mF.GetComponent<MeshFilter>().mesh.vertices.Length);
         meshCentre = sumVector / mF.GetComponent<MeshFilter>().mesh.vertices.Length;
       
    }

    // Update is called once per frame
    void Update()
    {
        //this.GetComponent<MeshFilter>().mesh.GetCenterPoint
        //  Vector3 sourceObject;
        // Collider targetCollider;
        // sourceObject = GameObject.Find("point").transform.position;
        //targetCollider = this.GetComponent<MeshCollider>();
        //// Method 1
        //Vector3 closestPoint = targetCollider.ClosestPoint(sourceObject);

        ////Method 2
        //Vector3 closestPointInBounds = targetCollider.ClosestPointOnBounds(sourceObject);

        ////Method 3
        //Vector3 pos = targetCollider.transform.position;
        //Quaternion rot = targetCollider.transform.rotation;
        //Vector3 closestPointCollider = Physics.ClosestPoint(sourceObject, targetCollider, pos, rot);

        //Debug.LogError(Vector3.Distance(sourceObject, closestPoint));
        //Debug.LogError(Vector3.Distance(sourceObject, closestPointInBounds));
        //Debug.LogError(Vector3.Distance(sourceObject, closestPointCollider));
    }
    public void AddTest()
    {
        for (int i = 0; i < 100; i++)
        {
            Vector3 point = /*isConvex ? mF.mesh.GetRandomPointInsideConvex() :*/ mF.mesh.GetRandomPointInsideNonConvex(meshCentre);
            GameObject g = Instantiate(testInstaObj);
            g.transform.position = point + transform.position;
        }
    }
}
