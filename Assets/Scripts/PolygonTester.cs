using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PolygonTester : EnemyMovement
 {
     void Starttest()
     {
         // Create Vector2 vertices
         Vector2[] vertices2D = new Vector2[] {
              new Vector2(0,0),
             new Vector2(0,50),
             new Vector2(50,50),
             new Vector2(50,100),
             new Vector2(0,100),
             new Vector2(0,150),
             new Vector2(150,150),
             new Vector2(150,100),
             new Vector2(100,100),
             new Vector2(100,50),
             new Vector2(150,50),
             new Vector2(150,0),


             //new Vector2(0,0),
             //new Vector2(0,50),
             //new Vector2(50,50),
             //new Vector2(50,100),
             //new Vector2(0,100),
             //new Vector2(0,150),
             //new Vector2(150,150),
             //new Vector2(150,100),
             //new Vector2(100,100),
             //new Vector2(100,50),
             //new Vector2(150,50),
             //new Vector2(150,0),
         };
 
         // Use the triangulator to get indices for creating triangles
         Triangulator tr = new Triangulator(vertices2D);
         int[] indices = tr.Triangulate();
 
         // Create the Vector3 vertices
         Vector3[] vertices = new Vector3[vertices2D.Length];
         for (int i = 0; i < vertices.Length; i++)
         {
             vertices[i] = new Vector3(vertices2D[i].x, vertices2D[i].y, 0);
         }
 
         // Create the mesh
         Mesh msh = new Mesh();
         msh.vertices = vertices;
         msh.triangles = indices;
         msh.RecalculateNormals();
        msh.RecalculateBounds();
 
         // Set up game object with mesh;
         gameObject.AddComponent(typeof(MeshRenderer));
         MeshFilter filter = gameObject.AddComponent(typeof(MeshFilter)) as MeshFilter;
         filter.mesh = msh;
     }
    public  void CalculateAndCreateEnemymesh()
    {
        // Create Vector2 vertices
        Vector2[] vertices2D = CalculateVertices();    
        // Use the triangulator to get indices for creating triangles
        Triangulator tr = new Triangulator(vertices2D);
        int[] indices = tr.Triangulate();

        // Create the Vector3 vertices
        Vector3[] vertices = new Vector3[vertices2D.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = new Vector3(vertices2D[i].x, vertices2D[i].y, 0);
        }

        // Create the mesh
        Mesh msh = new Mesh();
        msh.vertices = vertices;
        msh.triangles = indices;
        msh.RecalculateNormals();
        msh.RecalculateBounds();

        // Set up game object with mesh;
        gameObject.AddComponent(typeof(MeshRenderer));
        MeshFilter filter = gameObject.AddComponent(typeof(MeshFilter)) as MeshFilter;
        filter.mesh = msh;
    }
    Vector2[] CalculateVertices()
    {
        Vector3[] vertices = new Vector3[10];
        //step one
        /*Vector3 firstpos*/vertices[0] = areaVertices[Random.Range(0, areaVertices.Count)];
        /*Vector3 lastPos*/vertices[9] = areaVertices[Random.Range(0, areaVertices.Count)];//prince new these two should not zero release test
        //step two
        float theta = Random.Range(0f, 180f);
        float MoveEnemyRadius = 5f;
        for(int i=1;i<(vertices.Length-1);i++)
        {
        vertices[i] = Vector3.ClampMagnitude((new Vector3(Mathf.Cos(theta) * MoveEnemyRadius, 0, Mathf.Abs(Mathf.Sin(theta)) * MoveEnemyRadius) + vertices[i-1]), circleArea);

        }
        //convert vector3 into vector2 unity
        Vector2[] vertices2D = new Vector2[10];
        for(int i=0;i<vertices2D.Length;i++)
        {
            vertices2D[i] = new Vector2(vertices[i].x, vertices[i].z);
            //Debug.LogError("vertices2D:" + vertices2D[i]);
        }
        //  vertices[0]=areaVertices[]
        return vertices2D;
    }
 }