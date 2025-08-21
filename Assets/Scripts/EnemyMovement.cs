using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EdgeHelpers;
using Random = UnityEngine.Random;

public class EnemyMovement : Character
{
	public int positionsTillReturning = 2;
	private int curPosition;
	private Vector3 targetPos;
    Vector3 transPos;
    BoxCollider tempEnemyCol;
    GameObject tempEnemy;
    Vector3 colPos, colSize, colCentre;
   public  bool isTargetInitialized = false;
    public override void Start()
	{
        base.Start();
        StartCoroutine(InitCoroutine());
    }
    IEnumerator InitCoroutine()
    {
        while (!isInit)
            yield return null;
        targetPos = transform.position;
        NextPos = transform.position;
        if (NamePicker.EnemyNames.Count > 0)
        {
            namePanel.text = NamePicker.EnemyNames[Random.Range(0, NamePicker.EnemyNames.Count)];
            NamePicker.EnemyNames.Remove(namePanel.text);
        }
        else
        {
            namePanel.text = "Guest";
        }
        Initialisation();
        Invoke("NewTest", 1f);
        SelectPoints2();
    }
    int testX = 0;

    private void Initialisation()
    {
        enemyBoxCollider = GetComponent<BoxCollider>();       
    }
 
    float MoveEnemyRadius = 5f;
    int testcount = 1;
    Vector3 prevPos;
    Vector3 NextPos;
    Collider enemyBoxCollider;
    int targetPosCount = -1;
    public override void Update()
    {
        if (isInit)
       { 
            transPos = transform.position;
        // Debug.LogError(targetPosCount);
        // Debug.LogError(targetpositions[targetPosCount]);
        //Debug.LogError("targetPosCount" + targetPosCount);
        //Debug.LogError("targetpositions.Length" + targetpositions.Length);
        //Debug.LogError("this gameobjects name" + this.gameObject.name);
        if (isTargetInitialized)
        {
            if (targetPosCount < targetpositions.Length)
            {
                if (Vector3.Distance(enemyBoxCollider.ClosestPoint(targetpositions[targetPosCount]), targetpositions[targetPosCount]) == 0)//(transPos == targetpositions[targetPosCount])
                {
                    targetPosCount++;

                    if (targetPosCount >= targetpositions.Length)
                    {
                        SelectPoints2();
                    }
                    else
                    {
                        NextPos = targetpositions[targetPosCount];
                    }
                }
                else
                    NextPos = targetpositions[targetPosCount];

                if (targetPosCount > (targetpositions.Length / 2))
                {
                    if (GameManager.IsPointInPolygon(new Vector2(transPos.x, transPos.z), Vertices2D(areaVertices)))
                    {
                        SelectPoints2();
                    }

                }
            }
        }
        curDir = (NextPos - transPos).normalized;
        base.Update();
      } 
       
    }
    


    bool isHit;
    RaycastHit hit;

 
    Vector3[] targetpositions;
    int angleTotal = 180;
    bool testfirst = true;
    GameObject[] instarray;// = new GameObject[180];
    // public int testradius;
    void SelectPoints2()
    {
        angleTotal = Random.Range(50, 181);
        //if (!testfirst)
        //{
        //    for (int i = 0; i < instarray.Length; i++)
        //        Destroy(instarray[i]);
        //}
        // instarray = new GameObject[angleTotal];//total
        targetPosCount = 0;
       
        Vector3 meshCentre = areaFilter.mesh.GetCenterPoint();
       
        int randomRadius = Random.Range(5,17);
        Vector3 randomCentre = meshCentre;
        //Debug.LogError("RandomCentre" + randomCentre);
        
        for (int i = 0; i < 100; i++)
        {
            Vector3 point = areaFilter.mesh.GetRandomPointInsideNonConvex(meshCentre);
            if (GameManager.IsPointInPolygon(new Vector2(point.x, point.z), Vertices2D(areaVertices)))
            {
                bool flag = false;
                for (int j = 0; j < areaVertices.Count; j++)
                {
                    Vector3 diffrence = areaVertices[j] - new Vector3(point.x, 0, point.z);//Vector3.Distance(areaVertices[j],point);
                    if (diffrence.sqrMagnitude < 4)
                    {
                        flag = true;
                        break;
                    }
                }
                if (flag)
                    continue;
              
                int randomVectorCount = 0;
                for (int k=0;k<12;k++)
                {
                    randomVectorCount = randomRadius + k;
                              if (randomVectorCount >= 17)
                                 randomVectorCount = randomVectorCount - 12;
                    if (Vector3.Distance(Vector3.zero, point) + randomVectorCount <= circleArea)
                    {
                        randomRadius = randomVectorCount;
                        randomCentre = new Vector3(point.x, 0, point.z);
                      //  Debug.LogError("Finds itttttttttttttttttttt");
                        //GameObject.Find("testnewcentre").transform.position = randomCentre;
                        goto Foo;
                    }
                }
                
            }
           
        }
        Invoke("SelectPoints2", 0.1f);
        //Debug.LogError("False case aarrived");
        return;
    Foo:
       
        Vector3 orgin = Vector3.zero;
        Vector3[] posarray = new Vector3[angleTotal];
        int radius = randomRadius;
        int randomSpilter = Random.Range(0, 360);
          int randomCount = 0;
        for (int angle = 0; angle < angleTotal; angle++)
        {
            randomCount = randomSpilter + angle;
                  if (randomCount >= 360)
                       randomCount = randomCount - 360;
            //GameObject g;
            //{
            //    g = Instantiate(GameObject.Find("testOrginal"));
            //}
          
           // g.transform.position = randomCentre + new Vector3(radius * Mathf.Sin(randomCount * Mathf.PI / 180f), 0, radius * Mathf.Cos(randomCount * Mathf.PI / 180f));
            //g.name = "gname" + randomCount;
           posarray[angle] = randomCentre + new Vector3(radius * Mathf.Sin(randomCount * Mathf.PI / 180f), 0, radius * Mathf.Cos(randomCount * Mathf.PI / 180f));
           //instarray[angle] = g;
        }
        testfirst = false;
       
        int divider = Random.Range(2,11);
        int[] angleArray = new int[divider + 1];
        angleArray[0] = Random.Range(0, angleTotal);
        int lowerLimit = 20;
        if ((angleTotal / divider) < 20)
            lowerLimit = 0;
        for (int i = 1; i < angleArray.Length - 1; i++)
        {
            angleArray[i] = (angleArray[i - 1] + Random.Range(lowerLimit/*0/*20prince edited beta*/, (angleTotal / divider))) % angleTotal;
        }
        angleArray[angleArray.Length - 1] = (angleArray[angleArray.Length - 2] + ((angleTotal/2) / divider)) % angleTotal; 
        System.Array.Sort(angleArray);
        targetpositions = new Vector3[angleArray.Length + 2];//new
        isTargetInitialized = true;
        targetpositions[0] = randomCentre;//meshcentre prince change
       // List<Vector3> distPoints = new List<Vector3>();
        for (int i = 0; i < angleArray.Length; i++)
        {
           // Debug.LogError("__" + i + "::" + angleArray[i]);
            targetpositions[i + 1] = posarray[angleArray[i]];
           // distPoints.Add( targetpositions[i + 1]);
        }
          targetpositions[targetpositions.Length - 1] = randomCentre;//meshcentre prince change
     ///*prince beta*/ GameObject.Find("testline").GetComponent<LineRenderer>().positionCount = targetpositions.Length;
     //  /*prince beta*/  GameObject.Find("testline").GetComponent<LineRenderer>().SetPositions(targetpositions);//SetPosition(i, posarray[angleArray[i]]);
     //   for (int i = 0; i < targetpositions.Length; i++)
      //      Debug.LogError("target___" + targetpositions[i]);
        //
    }

   
}