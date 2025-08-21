using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour {

    public float cubeSize = 0.3f;
    public int cubesInRow = 3;

    float cubesPivotDistance;
    Vector3 cubesPivot;

    public float explosionForce = 75f;
    public float explosionRadius = 4f;
    public float explosionUpward = 0.4f;
    public Material Mat;
    public List<GameObject> desObjs = new List<GameObject>();
    // Use this for initialization
    void Start() {

        
        //calculate pivot distance
        cubesPivotDistance = cubeSize * cubesInRow / 2;
        //use this value to create pivot vector)
        cubesPivot = new Vector3(cubesPivotDistance, cubesPivotDistance, cubesPivotDistance);

    }

    // Update is called once per frame
    //void Update() {
    //    if (Input.GetMouseButtonDown(0))
    //    {
    //        Debug.LogError("Destroy mesh");
    //        explode();
    //    }
    //}

    //private void OnTriggerEnter(Collider other) {
    //    if (other.gameObject.name == "Floor") {
    //        explode();
    //    }

    //}

    public void explode() {
        //make object disappear
        gameObject.SetActive(false);

        //loop 3 times to create 5x5x5 pieces in x,y,z coordinates
        for (int x = 0; x < cubesInRow; x++) {
            for (int y = 0; y < cubesInRow; y++) {
                for (int z = 0; z < cubesInRow; z++) {
                    createPiece(x, y, z);
                }
            }
        }

        //get explosion position
      
            Vector3 explosionPos = transform.position;
     

        //get colliders in that position and radius
        Collider[] colliders = Physics.OverlapSphere(explosionPos, explosionRadius);
        //add explosion force to all colliders in that overlap sphere
        foreach (Collider hit in colliders) {
            //get rigidbody from collider object
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null) {
                //add explosion force to this body with given parameters
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, explosionUpward);
            }
        }
        //   Invoke("DestroyDesObjs", 1);
        DestroyDesObjs();
    }

    private void DestroyDesObjs()
    {
        foreach(GameObject c in desObjs)
        {
            Destroy(c,1);
        }
    }

    int x = 0;
    void createPiece(int x, int y, int z) {
        x++;
       // Debug.LogError("X" + x);
        //create piece
        GameObject piece;
        piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
       // piece.GetComponent<>
        //set piece position and scale
        piece.transform.position = transform.position + new Vector3(cubeSize * x, cubeSize * y, cubeSize * z) - cubesPivot;
        piece.transform.localScale = new Vector3(cubeSize, cubeSize, cubeSize);
        piece.SetActive(true);
       // piece.gameObject.rem
        //add rigidbody and set mass
        piece.AddComponent<Rigidbody>();
        piece.GetComponent<Rigidbody>().mass = cubeSize;
        piece.GetComponent<MeshRenderer>().material = Mat;
        Destroy(piece.GetComponent<BoxCollider>());
        desObjs.Add(piece);
    }

}
