using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;//prince
//new
public class Character : MonoBehaviour
{
	public bool player = false;
	public string characterName;
	public Color color;
	public Material material;
	public List<Character> attackedCharacters = new List<Character>();

	[Header("Area")]
	public int startAreaPoints = 45;
	public float startAreaRadius = 3f;
	public float minPointDistance = 0.1f;
	public CharacterArea area;
	public GameObject areaOutline;
	public List<Vector3> areaVertices = new List<Vector3>();
	public List<Vector3> newAreaVertices = new List<Vector3>();

	private MeshRenderer areaMeshRend;
	public  MeshFilter areaFilter;
	private MeshRenderer areaOutlineMeshRend;
	private MeshFilter areaOutlineFilter;

	[Header("Movement")]
	public float speed = 3f;
	public float turnSpeed = 14f;
	public TrailRenderer trail;
	public GameObject trailCollidersHolder;
	public List<SphereCollider> trailColls = new List<SphereCollider>();

	protected Rigidbody rb;
	protected Vector3 curDir;
	protected Quaternion targetRot;
	public static  float circleArea = 74.5f;
	[Header("UI Elements")]
	public Text namePanel;
	public GameObject MovingUiParent;
	public Text playerAreaPercentText;
	public Slider playerAreaPercentSlider;
	public Vector3 nameTextoffset = new Vector3(0, 4, 0);
	public  SphereCollider initRotSphere;
	float totalArea;
	public Text areaPercentText;
	public float areaPercentValue;
	public RectTransform areaIndicator;
	public static List<SphereCollider>playerPath = new List<SphereCollider>();
	float totalWidth;
	 bool isInitializationOver = false;
	int enemyKillCount = 0;
	public Color JelliCarColour;
   public  bool isInit = false;
	Explosion explosion;
	public static bool is100Percent = false;
	//public static List<SphereCollider>=new List<SphereCollider>();
	private void Awake()
	{
		//speed = 3.5f;
		explosion = this.gameObject.GetComponent<Explosion>();
		//switch(Random.Range(0,5))
		//{
		//	case 0: color = Color.red;
		//		break;
		//	case 1:
		//		color = Color.blue;
		//		break;
		//	case 2:
		//		color = Color.green;
		//		break;
		//	case 3:
		//		color = Color.black;
		//		break;
		//	case 4:
		//		color = Color.white;
		//		break;
		//	case 5:
		//		color= Color.cyan;
		//		break;
		//}
		if (player && PlayerPrefs.HasKey("UserName"))
			namePanel.text =  PlayerPrefs.GetString("UserName");
		rb = GetComponent<Rigidbody>();
		//trail = transform.Find("Trail").GetComponent<TrailRenderer>();
		//trail.material.color = new Color(color.r, color.g, color.b, 0.65f);
		//GetComponent<MeshRenderer>().material.color = new Color(color.r * 1.3f, color.g * 1.3f, color.b * 1.3f);
	}
	 
	public virtual void Start()
	{
		namePanel.enabled = false;
		GameObject parachute = Instantiate(GameManager.gm.parachute);
		parachute.transform.parent = this.transform;
		if(explosion.Mat==GameManager.gm.endAnimMat[0])
			parachute.transform.localPosition = new Vector3(0, 0, 0);
		else
		    parachute.transform.localPosition = new Vector3(0, 0.185f, 0);
		this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y+15f, this.transform.position.z);
		LeanTween.move(this.gameObject, new Vector3(this.transform.position.x, this.transform.position.y - 15f, this.transform.position.z), 1f).setOnComplete(
            () => 
			{
				trail = transform.Find("Trail").GetComponent<TrailRenderer>();
				if (JelliCarColour == default)
				{
					trail.material.color = new Color(explosion.Mat.color.r, explosion.Mat.color.g, explosion.Mat.color.b, 0.5f);//new Color(color.r, color.g, color.b, 0.65f);//ivide edit prince
					namePanel.color = explosion.Mat.color;
				}
				if (player)
					playerPath = trailColls;
				totalArea = Mathf.PI * Mathf.Pow(circleArea, 2);
				InitializeCharacter();
				isInit = true;
				Destroy(parachute);
				namePanel.enabled = true;
			}
		);
		
	}
	
	public virtual void Update()
	{
		if (isInit)
		{
			//TestTexture();
			var trans = transform;
			trans.position = Vector3.ClampMagnitude(trans.position, circleArea);//newOne
			var transPos = trans.position;

			//trans.position = Vector3.ClampMagnitude(transPos, circleArea);//prince
			//prince code below
			//transPos=Vector3.ClampMagnitude
			//prince
			bool isOutside = !GameManager.IsPointInPolygon(new Vector2(transPos.x, transPos.z), Vertices2D(areaVertices));
			//prince hint ouside value predicts that the player is outside its region or not?
			int count = newAreaVertices.Count;
			if (isOutside)
			{
				if ((count == 0 || !newAreaVertices.Contains(transPos) && (newAreaVertices[count - 1] - transPos).magnitude >= minPointDistance))
				{
					count++;
					newAreaVertices.Add(transPos);

					int trailCollsCount = trailColls.Count;
					float trailWidth = trail.startWidth;
					SphereCollider lastColl = trailCollsCount > 0 ? trailColls[trailCollsCount - 1] : null;
					if (!lastColl || (transPos - lastColl.center).magnitude > trailWidth)
					{
						SphereCollider trailCollider = trailCollidersHolder.AddComponent<SphereCollider>();
						trailCollider.center = transPos;
						trailCollider.radius = trailWidth / 2f;
						trailCollider.isTrigger = true;
						trailCollider.enabled = false;
						trailColls.Add(trailCollider);

						//prince edited
						if (trailCollsCount > 0)
						{
							trailColls[trailCollsCount - 1].enabled = true;
							initRotSphere = trailColls[trailCollsCount - 1];
						}
						//The below was orginal
						//if (trailCollsCount > 1)
						//{
						//    trailColls[trailCollsCount - 2].enabled = true;
						//}
					}
				}

				if (!trail.emitting)
				{
					trail.Clear();
					trail.emitting = true;
				}
			}
			else if (count > 0)
			{
				//clamp here

				//prince edit
				//for (int i = 0; i < newAreaVertices.Count; i++)
				//{
				//    //newAreaVertices[i] = Vector3.ClampMagnitude(newAreaVertices[i], circleArea);
				//    if (newAreaVertices[i] != Vector3.ClampMagnitude(newAreaVertices[i], circleArea))
				//    {
				//        newAreaVertices.Remove(newAreaVertices[i]);
				//    }
				//}
				// prince edit over
				//Debug.LogError("inside (count > 0)");
				//Debug.LogError("newAreaVertices.Count"+newAreaVertices.Count);
				//Debug.LogError("character.areaVertices"+ character.areaVertices.)
				//Debug.LogError("Case 1" + this.gameObject.name);
				GameManager.DeformCharacterArea(this, newAreaVertices, false);
				foreach (var character in attackedCharacters)
				{
					List<Vector3> newCharacterAreaVertices = new List<Vector3>();
					foreach (var vertex in newAreaVertices)
					{
						if (GameManager.IsPointInPolygon(new Vector2(vertex.x, vertex.z), Vertices2D(character.areaVertices)))
						{
							newCharacterAreaVertices.Add(vertex);
						}
					}
					//not this one
					//Debug.LogError("Case 2" + this.gameObject.name);
					//Debug.LogError("Case found" + character);
					GameManager.DeformCharacterArea(character, newCharacterAreaVertices, true);
				}
				attackedCharacters.Clear();
				newAreaVertices.Clear();

				if (trail.emitting)
				{
					trail.Clear();
					trail.emitting = false;
				}
				foreach (var trailColl in trailColls)
				{
					Destroy(trailColl);
				}
				trailColls.Clear();
			}
        }
        
	}

	public virtual void FixedUpdate()
	{
		if (isInit)
		{
			rb.AddForce(transform.forward * speed, ForceMode.VelocityChange);
			if (curDir != Vector3.zero)
			{
				targetRot = Quaternion.LookRotation(curDir);
				if (rb.rotation != targetRot)
				{
					rb.rotation = Quaternion.RotateTowards(rb.rotation, targetRot, turnSpeed);
				}

			}

			/*
				{
					Vector3 colPos, colSize, colCentre;
					bool isHit;
					RaycastHit hit;
					colSize = (new Vector3(GetComponent<BoxCollider>().size.x * transform.lossyScale.x, GetComponent<BoxCollider>().size.y * transform.lossyScale.y, GetComponent<BoxCollider>().size.z * transform.lossyScale.z)) / 2;
					colCentre = this.GetComponent<BoxCollider>().center;
					Debug.Log("localScale" + transform.localScale);
					colPos = transform.position + colCentre;
					Debug.Log("pos:" + colPos + "size" + colSize);
					isHit = Physics.BoxCast(colPos, colSize, transform.forward, out hit,
						transform.rotation, Mathf.Infinity);
					if (isHit)
					{
					Debug.LogError("hitted" + hit.transform.gameObject.name);
						//if (trailColls.Contains(hit.collider))
						//{
						//	Debug.LogError("hitted");
						//	hit.transform.GetComponent<SphereCollider>().radius = 0.4f;
						//}
					}

				}
			 */
			namePanel.transform.position = this.transform.position+ nameTextoffset;
			//if(player)
   //         {
			//	//playerAreaPercentSlider.transform.position = this.transform.position + new Vector3(0, 3, 0);
			//	//playerAreaPercentText.transform.position = this.transform.position + new Vector3(0, 3, 0);
			//}
			//fg
		}
    }

	private void InitializeCharacter()
	{
		GameManager.ScoreAreaList.Add(this,0f);//prince
		area = new GameObject().AddComponent<CharacterArea>();
		//area.gameObject.AddComponent<UvAssignScript>();
		area.name = characterName + "Area";
		area.character = this;
		Transform areaTrans = area.transform;
		areaFilter = area.gameObject.AddComponent<MeshFilter>();
		areaMeshRend = area.gameObject.AddComponent<MeshRenderer>();		
			areaMeshRend.material = material;
		

		areaOutline = new GameObject();
		areaOutline.name = characterName + "AreaOutline";
		Transform areaOutlineTrans = areaOutline.transform;
		areaOutlineTrans.position += new Vector3(0, -0.495f, -0.1f);
		areaOutlineTrans.SetParent(areaTrans);
		areaOutlineFilter = areaOutline.AddComponent<MeshFilter>();
		areaOutlineMeshRend = areaOutline.AddComponent<MeshRenderer>();
		areaOutlineMeshRend.material = material;
		//princeNowEdit// areaOutlineMeshRend.material.color = new Color(color.r * .7f, color.g * .7f, color.b * .7f);//princeNowEdit
		if (JelliCarColour != default)
		{
			Material jelliMaterial = Instantiate(material);
			areaMeshRend.material = jelliMaterial;
			areaMeshRend.material.color = JelliCarColour;
			//
			areaOutlineMeshRend.material = jelliMaterial;
			areaOutlineMeshRend.material.color = JelliCarColour;
			explosion.Mat = areaOutlineMeshRend.material;
			trail.material.color =new Color(JelliCarColour.r, JelliCarColour.g, JelliCarColour.b,0.5f);
			namePanel.color = JelliCarColour;
		}
		//princeNowEdit// areaMeshRend.material.color = color;//princeNowEdit
		float step = 360f / startAreaPoints;
		for (int i = 0; i < startAreaPoints; i++)
		{
			areaVertices.Add(transform.position + Quaternion.Euler(new Vector3(0, step * i, 0)) * Vector3.forward * startAreaRadius);
		}
		//Debug.Log("initialization UpdateArea");
		UpdateArea();
		trailCollidersHolder = new GameObject();
		trailCollidersHolder.transform.SetParent(areaTrans);
		trailCollidersHolder.name = characterName + "TrailCollidersHolder";
		trailCollidersHolder.layer = 8;
		//area.gameObject.AddComponent<Animator>();
		//area.gameObject.GetComponent<Animator>().runtimeAnimatorController = Resources.Load("AreaAnim") as RuntimeAnimatorController;
		//LeanTween.scale(area.gameObject, Vector3.zero, 0f);
		//LeanTween.scale(area.gameObject, Vector3.one, 10f);
		//area.transform.localPosition = new Vector3(-19.8452f,0, 13.8522f)+this.transform.position;
		//area.transform.localScale = new Vector3(0.1667674f, 1, 0.1123253f);
		//Resources.Load
		//uvScriptObj.GetComponent<UvAssignScript>
	}

	//GameObject[] areaGameobjects;
	public void UpdateArea()
	{
		//Debug.LogError("UpdateArea" + this.gameObject.name);
		if (areaFilter)
		{
			//below more RecalculateBounds() and RecalculateNormals() commented by prince
			//Debug.LogError("UpdateAreaVertices" + areaVertices.Count);
			Mesh areaMesh = GenerateMesh(areaVertices, characterName);
			//areaMesh.RecalculateBounds();//prince
			 areaMesh.RecalculateNormals();
			//CalculateArea(areaMesh); //prince
			areaFilter.mesh = areaMesh;
			//areaFilter.mesh.RecalculateBounds();//prince
			//areaFilter.mesh.RecalculateNormals();
			areaOutlineFilter.mesh = areaMesh;
			//areaOutlineFilter.mesh.RecalculateBounds();//prince
			//areaOutlineFilter.mesh.RecalculateNormals();
			area.coll.sharedMesh = areaMesh;
			area.coll.sharedMesh.RecalculateBounds();//prince
			//area.coll.sharedMesh.RecalculateNormals();
			//areaMesh.uv4
			//Debug.Log("Initialisation Over");
			
			Invoke("CalculateArea", .2f);//prince commented
			
			//GameObject.Find("test1").transform.position = areaMesh.GetCenterPoint();
			//GameObject.Find("test2").transform.localPosition = areaMesh.GetCenterPoint();
			//area.transform.localScale = Vector3.zero;
			//area.transform.localPosition = Vector3.zero;
			//LeanTween.scale(area.gameObject, Vector3.one, 5f);
			//LeanTween.moveLocal(area.gameObject, Vector3.zero, 5f);
			//
			//for (int i = 0; i < areaVertices.Count; i++)
			//         {
			//	if (GameObject.Find(this.name + "w") != null)
			//	{
			//		if (areaGameobjects[i] != null)
			//			Destroy(areaGameobjects[i]);
			//	}
			//         }
			//          while(GameObject.Find(this.name + "w") != null)//prince commented for beta
			//         {
			//	GameObject g = GameObject.Find(this.name + "w");
			//	DestroyImmediate(g);
			//}
			////areaGameobjects = new GameObject[areaVertices.Count];//prince commented for beta
			//for (int i=0;i<areaVertices.Count;i++)
			//         {
			//	GameObject g = Instantiate(GameObject.Find("testOrginal"));
			//	g.transform.position = areaVertices[i];
			//	areaGameobjects[i] = g;
			//	g.name = this.name + "w";
			//         }
			////

		}
	}

	private Mesh GenerateMesh(List<Vector3> vertices, string meshName)
	{
		//Debug.LogError(vertices.Count);
		//for (int i = 0; i < vertices.Count; i++)
		//{
		//	if(vertices[i].z>74.5f)
		//		Debug.Log(vertices[i]);
		//}
		
		
		//prince own code edited
		Triangulator tr = new Triangulator(Vertices2D(vertices));
		int[] indices = tr.Triangulate();
		//Debug.Log("area added");
		//Debug.Log("listCount" + vertices.Count);
		Mesh msh = new Mesh();
		msh.vertices = vertices.ToArray();
		msh.triangles = indices;		
		Vector2[] uvs = new Vector2[vertices.Count];
		for (int i = 0; i < uvs.Length; i++)
		{
			uvs[i] = new Vector2(vertices[i].x, vertices[i].z);
		}
		msh.uv = uvs;
		  msh.RecalculateNormals();
		msh.RecalculateBounds();//princeHEre
		//msh.RecalculateNormals();//prince
		msh.name = meshName + "Mesh";
		//Debug.Log("meshname :" + msh.name);
		//Debug.Log("mesh.bounds" + msh.bounds);
		//Debug.Log("msh.vertices"+msh.vertices);
		isInitializationOver = true;
		//Debug.Log("Mesh returned sucessfully");
		return msh;
		
	}
	public Vector2[] Vertices2D(List<Vector3> vertices)
	{
		List<Vector2> areaVertices2D = new List<Vector2>();
		foreach (Vector3 vertex in vertices)
		{
			areaVertices2D.Add(new Vector2(vertex.x, vertex.z));
		}

		return areaVertices2D.ToArray();
	}

	public int GetClosestAreaVertice(Vector3 fromPos)
	{
		int closest = -1;
		float closestDist = Mathf.Infinity;
		for (int i = 0; i < areaVertices.Count; i++)
		{
			float dist = (areaVertices[i] - fromPos).magnitude;
			if (dist < closestDist)
			{
				closest = i;
				closestDist = dist;
			}
		}

		return closest;
	}

	private void OnTriggerEnter(Collider other)
	{
		//Debug.Log("Trigger Called");
        if (trailColls.Count > 1)
        {          
			if(other== initRotSphere)
            {
				return;
            }
			
        }
			CharacterArea characterArea = other.GetComponent<CharacterArea>();
			if (characterArea && characterArea != area && !attackedCharacters.Contains(characterArea.character))
			{
				attackedCharacters.Add(characterArea.character);
			}

			if (other.gameObject.layer == 8)
			{
				characterArea = other.transform.parent.GetComponent<CharacterArea>();
			if(player)
            {
				enemyKillCount++;
            }
				characterArea.character.Die();
			}
		
	}

	public void Die()
	{
		//Time.timeScale = 0;//prince
		//return;//prince
		explosion.explode();
		if (player)
		{
			area.gameObject.SetActive(false);
			Invoke("PlayerDie", 1.1f);
		}
		else
		{
			GameManager.ScoreAreaList.Remove(this);

			for (int i = 0; i < 3; i++)
			{
				GameManager.crowns[i].parent = null;
			}

			Destroy(area.gameObject);
			Destroy(areaOutline);
			Destroy(namePanel.gameObject);
			//Destroy(areaPercentText.gameObject);
			Destroy(areaIndicator.gameObject);
			CrownCheck();
			Destroy(gameObject);
			GameManager.gm.CreateEnemy(); //prince create enemy stopped temporarly//prince beta
		}

	}
	void PlayerDie()
    {
        if (enemyKillCount > PlayerPrefs.GetInt("HighestKills"))
            PlayerPrefs.SetInt("HighestKills", enemyKillCount);
        GameManager.gm.GameOver();
		float score = Mathf.Round(areaPercentValue * 100) / 100;
		GameManager.gm.playerTotalscoreText.text = "" + score + "%";//""+System.Math.Round(double.Parse(areaPercentValue.ToString())) + "%";//int.Parse(areaPercentValue.ToString())+"%";
		//Debug.LogError("Score on tv  " + score);
		//Debug.LogError("Score when *  " + (score*100));
		//PlayGamesController.PostToLeaderboard(Mathf.RoundToInt(score*100));
		if (PlayerPrefs.GetFloat("CoveredArea") < areaPercentValue)
            PlayerPrefs.SetFloat("CoveredArea", areaPercentValue);
    }
	
	//IEnumerator CreateEnemy()
	//   {
	//	yield return new WaitForSeconds(Random.Range(1, 10));
	//	Debug.LogError("Enemy Created");
	//	GameManager.gm.TestCreateEnemy();
	//   }

	void CalculateArea()
	{
		//Debug.LogError("area calculated");
		/*
		 old method of finding area
		Mesh mesh = areaFilter.mesh;
		var triangles = mesh.triangles;
		var vertices = mesh.vertices;
		double sum = 0.0;
		for (int i = 0; i < triangles.Length; i += 3)
		{
			Vector3 corner = vertices[triangles[i]];
			Vector3 a = vertices[triangles[i + 1]] - corner;
			Vector3 b = vertices[triangles[i + 2]] - corner;

			sum += Vector3.Cross(a, b).magnitude;
		}
		float currentArea= (float)(sum / 2.0);
		rt*/
		float currentArea = GameManager.Area(areaVertices);
		//Debug.Log("CalculateArea" + currentArea);
		//areaPercentText.text = "" + (float)currentArea / totalArea*100;
		areaPercentValue= (float)currentArea / totalArea * 100;
		GameManager.ScoreAreaList[this] = (float)currentArea / totalArea * 100;
		if(player)
        {
				playerAreaPercentText.text = "" + Mathf.Round(areaPercentValue * 100) / 100 + "%";
				playerAreaPercentSlider.value= (float)currentArea / totalArea;
			if((Mathf.Round(areaPercentValue * 100) / 100)>99.5f)
            {
				is100Percent = true;
				PlayerDie();
				//Invoke("PlayerDie", 1.1f);
			}
		}
		//areaPercentText.gameObject.SetActive(false);//prince beta
		//if(float.Parse( areaPercentText.text.ToString()) < 0.1616285f)// prince test condition
		//      {
		//	//GameObject.Find("testred").GetComponent<Image>().enabled = true;
		//      }
		CrownCheck();
	}
	void CrownCheck()
    {
		int i = 0, limit = 3;
		totalWidth = 0;
		if(GameManager.ScoreAreaList.Count<3) //prince needed to change
        {
			limit = GameManager.ScoreAreaList.Count;
			GameManager.crowns[2].localPosition = new Vector3(0,-1000,0)/*Vector3.positiveInfinity*/;
			if(GameManager.ScoreAreaList.Count==1)
				GameManager.crowns[1].localPosition = new Vector3(0, -1000, 0)/*Vector3.positiveInfinity*/;
		}
		foreach (KeyValuePair<Character, float> author in GameManager.ScoreAreaList.OrderByDescending(key => key.Value))
		{
			if (i < limit)
			{
				GameManager.crowns[i].SetParent(author.Key.gameObject.transform);
				GameManager.crowns[i].localPosition = new Vector3(0, GameManager.crowns[i].localScale.y * 10, 0);
				i++;
			}
			totalWidth += author.Value; 
		}
		SetUpperLeaderBoard();
	}
	void SetUpperLeaderBoard()
    {
		//testcreate have the access or not?
		//Debug.LogError("GameManager.upperLeaderBoardWidth"+GameManager.upperLeaderBoardWidth);
		//Debug.LogError("totalWidth" + totalWidth);
		//Debug.Log("called");
		int i = 0;
		RectTransform currentAreaIndicator;
		foreach (KeyValuePair<Character, float> author in GameManager.ScoreAreaList.OrderByDescending(key => key.Value))
		{
			currentAreaIndicator = author.Key.areaIndicator;
			//Debug.Log("author.Value" + author.Value);
			//Debug.Log("width of i"+i+"is::" + (float)author.Value * GameManager.upperLeaderBoardWidth / totalWidth);
			//Debug.LogError("")
			currentAreaIndicator.sizeDelta = new Vector2(/*160f*/(float)author.Value * GameManager.upperLeaderBoardWidth / totalWidth, currentAreaIndicator.sizeDelta.y);
			//Debug.Log(currentAreaIndicator.sizeDelta);
			currentAreaIndicator.name = "AreaOne:"+i;
			currentAreaIndicator.SetSiblingIndex(i);
			i++;
			
		}
	}
	public void ExtraLifeAdded()
    {
		attackedCharacters.Clear();
		newAreaVertices.Clear();
		if (trail.emitting)
		{
			trail.Clear();
			trail.emitting = false;
		}
		foreach (var trailColl in trailColls)
		{
			Destroy(trailColl);
		}
		trailColls.Clear();
		this.transform.position = GameManager.playerMeshCentrePoint;//areaFilter.mesh.GetCenterPoint();
		area.gameObject.SetActive(true);
		this.gameObject.SetActive(true);
	}

}