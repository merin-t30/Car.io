using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using UnityEngine.UI;
using System;
using GoogleMobileAds.Api;
#if UNITY_ADS
using UnityEngine.Advertisements; // only compile Ads code on supported platforms
#endif
public class GameManager : MonoBehaviour/*, IUnityAdsListener*/
{
	public static GameManager gm;
	public MainMenu mm;
	public GameObject enemyPrefab;
	public GameObject areaPercentText;
	public GameObject areaPercentIndicator;
	public Image playerAreaIndicator;
	public Transform areaTextParent;
	public Transform areaUiParent; 
	public GameObject namePanelText;
	public Transform namePanelParent;
	public GameObject cars; 
	public static Dictionary<Character, float> ScoreAreaList = new Dictionary<Character, float>();
	public static  Transform[] crowns;
	public Transform[] crownsPublic;
	int playerCount = 12;
	public static  float upperLeaderBoardWidth = 0;
	public GameObject upperBarParent;
    Color[] Set1EnemyColour=new Color[10]; 
	public Sprite[] Set2EnemyImage;
	public int enemyCount = 17;
	int enemyCreateCount = 0;
	int[] shuffledArray = new int[17];
	public Transform enemyParent;
	public Text playerTotalscoreText;
	bool isExtraLife = false;
	public GameObject extraLifePopup;
	public GameObject parachute;
	public Material[] endAnimMat;
	bool initEnemyOver = false;
	List<Vector3> initPosArray = new List<Vector3>();
	public GameObject hundredPercentPopUp;
	string gameId = "3792233";
	//private RewardBasedVideoAd admobRewardAd;
	private string admobRewardAdId = "ca-app-pub-3940256099942544/5224354917"; //"ca-app-pub-1622979430769640/5015474645";
	bool isExtraLifeAdClicked = false;
	public static Vector3 playerMeshCentrePoint;

	//New Addition
	private RewardedAd lifeReward;
	//public Transform cars;
	private void Awake()
	{
		SetColour();
		crowns = crownsPublic;
		ScoreAreaList.Clear();
		if (!gm)
		{
			gm = this;
		}
		//if (!gm)
		//{
		//	gm = this;
		//	DontDestroyOnLoad(this);
		//}
		//else
		//	Destroy(this.gameObject);
		
    }
	
    private void Start()
    {
		//Advertisement.AddListener(this);
		//Advertisement.Initialize(gameId, false);
		StartCoroutine(  SetInitialPos());
		SetInitialValues();
		InitialiseAdmobRewardAd();
	}
	bool isAdmobAdRewarded = false;
	public void HandleAdmobRewardVideoRewarded(object sender, Reward args) 
	{
		if (isExtraLifeAdClicked)
		{
			isAdmobAdRewarded = true;
			////if (isRewardCarAdCalled)
			//{
			//	CarRewardAdSuccess();
			//	isRewardCarAdCalled = false;
			//}
		}
	}
	public void HandleAdmobRewardVideoClosed(object sender, EventArgs args)
	{
		if (isExtraLifeAdClicked)
		{
			//RequestAdmobRewardAd();
			HandleAdMobRewardAdClose();
		}
	}
	void HandleAdMobRewardAdClose()
    {
		if (isExtraLifeAdClicked)
		{
			extraLifePopup.SetActive(false);
			mm.gameOver.SetActive(false);
			if (isAdmobAdRewarded)
			{
				cars.transform.GetChild(PlayerPrefs.GetInt("SelectedCar")).GetComponent<Character>().ExtraLifeAdded();
				Time.timeScale = 1;
			}
			else
			{
				mm.GameOver();
			}
			isExtraLifeAdClicked = false;
		}
	}
	void InitialiseAdmobRewardAd()
	{
        //admobRewardAd = RewardBasedVideoAd.Instance;
        //admobRewardAd.OnAdRewarded += HandleAdmobRewardVideoRewarded;
        //admobRewardAd.OnAdClosed += HandleAdmobRewardVideoClosed;
        //RequestAdmobRewardAd();

        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("AdMob initialized");
			RequestLifeAd();
        });
    }
	//public void RequestAdmobRewardAd()
	//{
	//	AdRequest request = new AdRequest.Builder().Build();
	//	admobRewardAd.LoadAd(request, admobRewardAdId);
	//}
	void SetInitialValues()
    {
		upperLeaderBoardWidth = upperBarParent.GetComponent<RectTransform>().rect.width;

	}

	private void RequestLifeAd() {
        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        RewardedAd.Load(admobRewardAdId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                // The ad failed to load.
                return;
            }
            // The ad loaded successfully.

            lifeReward = ad;

            // (optional) subscribe to events
            lifeReward.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Rewarded ad closed.");
                RequestLifeAd(); // load the next one automatically
            };
        });

    }

    public void ShowRewardedAds()
    {
		

    }
    IEnumerator SetInitialPos()
    {
		//TestCreateEnemy();
		//Debug.LogError("Started SetInitialPos");
		for (int i = 0; i < playerCount; i++)
		{ 
			TestCreateEnemy();//prince edited//prince beta
			yield return new WaitForEndOfFrame();
		}
        cars.transform.GetChild(PlayerPrefs.GetInt("SelectedCar")).gameObject.transform.position = FindInitPos();
		cars.transform.GetChild(PlayerPrefs.GetInt("SelectedCar")).gameObject.SetActive(true);
		playerAreaIndicator.sprite = Set2EnemyImage[PlayerPrefs.GetInt("SelectedCar")];
		initEnemyOver = true;
	}
	//public void ShowLeaderBoard()
	//{
	//	PlayGamesController.ShowLeaderboardUI();
	//}
	private void Update()
	{
        //Vector3 closestPoint = GameObject.Find("testcol").GetComponent<SphereCollider>().ClosestPointOnBounds(GameObject.Find("testobj").transform.position);
        //float distance = Vector3.Distance(closestPoint, GameObject.Find("testobj").transform.position);
        //Debug.LogError("d" + distance);
        //test purpose below
        //RaycastHit hit;
        //if (Physics.SphereCast(Vector3.zero, 0.5f, Vector3.one, out hit))
        //{
        //	if(hit.collider.enabled==true)
        //	Debug.LogError("gm name" + hit.transform.gameObject);
        //}
        //Debug.DrawRay(transform.position, Vector3.one, Color.white);
        //Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
        //RaycastHit hit;
        //      if (Physics.BoxCast(Vector3.zero, Vector3.one, Vector3.one, out hit, transform.rotation))
        //      {
        //          if (hit.collider.enabled == true)
        //              Debug.LogError("gm name" + hit.transform.gameObject);
        //      }
        //if (Input.GetKeyDown(KeyCode.R))
        //{
        //    RestartScene();
        //}
    }

    //public void RestartScene()
    //{
    //    Time.timeScale = 1f;
    //    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    //}

    public void GameOver()
	{
		Time.timeScale = 0;
        PauseManager pauseManager = GetComponent<PauseManager>();
        if (pauseManager != null)
        {
            pauseManager.SetPauseButtonActive(false);
        }
        if (Character.is100Percent)
		{ hundredPercentPopUp.SetActive(true);
			return;
		}
		if (!isExtraLife /*&& ((admobRewardAd.IsLoaded()))*/)
        {
			isExtraLife = true;
			extraLifePopup.SetActive(true);
        }else
        {
		mm.GameOver();
			extraLifePopup.SetActive(false);
		}
		PlayerPrefs.SetInt("PlayCount", PlayerPrefs.GetInt("PlayCount") + 1);
		
	}
	public void ExtraLifeAdClicked()
    {
		playerMeshCentrePoint = cars.transform.GetChild(PlayerPrefs.GetInt("SelectedCar")).GetComponent<Character>().areaFilter.mesh.GetCenterPoint();

        if (lifeReward != null && lifeReward.CanShowAd())
        {
            lifeReward.Show((Reward reward) =>
            {
                // The ad was showen and the user earned a reward.
                Debug.Log("Add was shown and rewarded");

                extraLifePopup.SetActive(false);
                mm.gameOver.SetActive(false);

                cars.transform.GetChild(PlayerPrefs.GetInt("SelectedCar")).GetComponent<Character>().ExtraLifeAdded();
                Time.timeScale = 1;


            });
        }
        else
        {
            extraLifePopup.SetActive(false);
            mm.gameOver.SetActive(false);
            mm.GameOver();

        }
        //if (admobRewardAd.IsLoaded())
        //{
        //	isExtraLifeAdClicked = true;
        //	//Debug.Log("ExtraLifeADClicked");
        //	admobRewardAd.Show();
        //}
        //else if (Advertisement.IsReady("double_coin"))
        //{
        //	var options = new ShowOptions { resultCallback = HandleDoubleCoinResult };
        //	Advertisement.Show("double_coin", options);
        //}
    }
	//private void HandleDoubleCoinResult(ShowResult result)
	//{
	//	extraLifePopup.SetActive(false);
	//	mm.gameOver.SetActive(false);
	//	if (result== ShowResult.Finished)
 //       {
	//		cars.transform.GetChild(PlayerPrefs.GetInt("SelectedCar")).GetComponent<Character>().ExtraLifeAdded();
	//		Time.timeScale = 1;
	//	}
	//	else
 //       {
	//		mm.GameOver();
 //       }
	//	//switch (result)
	//	//{
	//	//	case ShowResult.Finished:
				
	//	//		break;
	//	//	case ShowResult.de:
	//	//		break;
	//	//	//case ShowResult.Skipped:
	//	//	//	break;
	//	//	//case ShowResult.Failed:
	//	//	//	break;
	//	//}
	//}
	
	public static  float Area(List<Vector3> AreaVertices)
	{
		Vector3 result = Vector3.zero;
		for (int p = AreaVertices.Count - 1, q = 0; q < AreaVertices.Count; p = q++)
		{
			result += Vector3.Cross(AreaVertices[q], AreaVertices[p]);
		}
		result *= 0.5f;
		return result.magnitude;
	}
	public static void DeformCharacterArea(Character character, List<Vector3> newAreaVertices,bool isEnemy)
	{		
		//Debug.LogError("Area"+)
		//Debug.LogError("DeformCharacterArea");
		//df
		int newAreaVerticesCount = newAreaVertices.Count;
		int testTemp = 0;
		if (newAreaVerticesCount > 0)
		{
			
			List<Vector3> areaVertices = character.areaVertices;
			float CurrentArea = Area(areaVertices);
	        //Debug.Log("Character.Area" + Area(areaVertices));
			int startPoint = character.GetClosestAreaVertice(newAreaVertices[0]);
			int endPoint = character.GetClosestAreaVertice(newAreaVertices[newAreaVerticesCount - 1]);
		
			List<Vector3> redundantVertices = new List<Vector3>();
			for (int i = startPoint; i != endPoint; i++)
			{
				if (i == areaVertices.Count)
				{
					if (endPoint == 0)
					{
						break;
					}

					i = 0;
				}
				redundantVertices.Add(areaVertices[i]);
			}
			 redundantVertices.Add(areaVertices[endPoint]);
			
			List<Vector3> tempAreaClockwise = new List<Vector3>(areaVertices);
			for (int i = 0; i < newAreaVerticesCount; i++)
			{
//prince deleted due to mesh pottipovunnath			//	newAreaVertices[i] = Vector3.ClampMagnitude(newAreaVertices[i],Character.circleArea);//prince
				tempAreaClockwise.Insert(i + startPoint, newAreaVertices[i]);
			}
			//here is the problem prince should edit here is the problem
			// Remove the redundat vertices & calculate clockwise area's size
			//Debug.LogError("redundantVertices.Count" + redundantVertices.Count);
			tempAreaClockwise = tempAreaClockwise.Except(redundantVertices).ToList();
			//Debug.Log("NextArea1:" + Area(tempAreaClockwise));
			float nextAreaClockwise = Area(tempAreaClockwise);
			float clockwiseArea = Mathf.Abs(tempAreaClockwise.Take(tempAreaClockwise.Count - 1).Select((p, i) => (tempAreaClockwise[i + 1].x - p.x) * (tempAreaClockwise[i + 1].z + p.z)).Sum() / 2f);
			//prince is the above one is the correct method of finding area?
			// COUNTERCLOCKWISE AREA
			// Select redundant vertices
			testTemp = redundantVertices.Count;
			redundantVertices.Clear();
			for (int i = startPoint; i != endPoint; i--)
			{
				if (i == -1)
				{
					if (endPoint == areaVertices.Count - 1)
					{
						break;
					}

					i = areaVertices.Count - 1;
				}
				redundantVertices.Add(areaVertices[i]);
			}
			redundantVertices.Add(areaVertices[endPoint]);
			// Add new vertices to clockwise temp area
			
			List<Vector3> tempAreaCounterclockwise = new List<Vector3>(areaVertices);
			for (int i = 0; i < newAreaVerticesCount; i++)
			{
				//prince deleted due to mesh pottipovunnath				newAreaVertices[i] = Vector3.ClampMagnitude(newAreaVertices[i], Character.circleArea);//prince
				tempAreaCounterclockwise.Insert(startPoint, newAreaVertices[i]);
			}
			tempAreaCounterclockwise = tempAreaCounterclockwise.Except(redundantVertices).ToList();
			float nextAreaAntiClockwise = Area(tempAreaCounterclockwise);
			float counterclockwiseArea = Mathf.Abs(tempAreaCounterclockwise.Take(tempAreaCounterclockwise.Count - 1).Select((p, i) => (tempAreaCounterclockwise[i + 1].x - p.x) * (tempAreaCounterclockwise[i + 1].z + p.z)).Sum() / 2f);			
			//Debug.LogError("clockwiseArea" + clockwiseArea);
			//Debug.LogError("counterclockwiseArea" + counterclockwiseArea);

			//if (clockwiseArea > counterclockwiseArea)
			//{
			//	//if(nextAreaClockwise>CurrentArea)
			//	Debug.Log("nextArea" + nextAreaClockwise);
			//	//Debug.LogError("tempAreaClockwise.count" + tempAreaClockwise.Count);
			//}
			//else
			//{
			//	//if(nextAreaAntiClockwise>counterclockwiseArea)
			//	Debug.Log("nextArea" + nextAreaAntiClockwise);
			//	//Debug.LogError("redundantVertices.Count" + redundantVertices.Count);
			//	//Debug.LogError("tempAreaCounterclockwise.count" + tempAreaCounterclockwise.Count);
			//}
			//Debug.LogError("NextArea2:" + Area(tempAreaCounterclockwise));
			if (isEnemy || ((clockwiseArea > counterclockwiseArea) && (nextAreaClockwise > CurrentArea) || ((clockwiseArea < counterclockwiseArea) && (nextAreaAntiClockwise > CurrentArea))))
				character.areaVertices = clockwiseArea > counterclockwiseArea ? tempAreaClockwise : tempAreaCounterclockwise;
			//else
			//	Debug.LogError("found");
			//Debug.LogError("IT IS CALLED");
		}
        //Debug.LogError("character UpdateArea");
        character.UpdateArea();
    }

	// https://codereview.stackexchange.com/questions/108857/point-inside-polygon-check
	public static bool IsPointInPolygon(Vector2 point, Vector2[] polygon)
	{
		int polygonLength = polygon.Length, i = 0;
		bool inside = false;
		float pointX = point.x, pointY = point.y;
		float startX, startY, endX, endY;
		Vector2 endPoint = polygon[polygonLength - 1];
		endX = endPoint.x;
		endY = endPoint.y;
		while (i < polygonLength)
		{
			startX = endX; startY = endY;
			endPoint = polygon[i++];
			endX = endPoint.x; endY = endPoint.y;
			inside ^= (endY > pointY ^ startY > pointY) && ((pointX - endX) < (pointY - endY) * (startX - endX) / (startY - endY));
		}
		return inside;
	}
	int loopCount = 0;
	public void  CreateEnemy()
    {
		Invoke("TestCreateEnemy" , UnityEngine.Random.Range(1, 10));		
	}
	public  void TestCreateEnemy()
    {
		if (initEnemyOver)
		{
			loopCount = 0;
			Vector3 pos = FindFreeArea();
			if (pos.x != Mathf.Infinity)
			{
				EnemyInitialisation(pos);
			}
		}
        else
        {
			Vector3 pos = FindInitPos();
			if (pos.x != Mathf.Infinity)
			{
				EnemyInitialisation(pos);
				//Debug.LogError(pos);
				
				initPosArray.Add(pos);
			}
		}

	}
	Vector3 FindInitPos()
    {
		//df//playercount atleast 5 distance venam
		Vector3 targetPos2D = FindFreeArea();
		foreach(Vector3 prevpos in initPosArray)
        {
			if (Vector3.Distance(new Vector3(targetPos2D.x, 0, targetPos2D.z),new Vector3( prevpos.x,0,prevpos.z)) < 6)
				return FindInitPos();
		}
			return targetPos2D;
		//	foreach (KeyValuePair<Character, float> author in GameManager.ScoreAreaList.OrderByDescending(key => key.Value))
		//	{
		//		if (Vector3.Distance(new Vector3(author.Key.transform.position.x,0, author.Key.transform.position.z),new Vector3( targetPos2D.x,0,targetPos2D.z)) < 6)
		//			return FindInitPos();
		////if (Vector3.Distance(author.Key.area.GetComponent<MeshCollider>().ClosestPointOnBounds(targetPos2D), targetPos2D) < 3)
		//	}
		//	list
		//	return targetPos2D;
	}
	public   Vector3  FindFreeArea()
    {
		//Debug.Log("GameManager.ScoreAreaList.Count" + GameManager.ScoreAreaList.Count);
		loopCount++; 
		SphereCollider[] Paths = GameObject.FindObjectsOfType<SphereCollider>();
		if (loopCount<100)
		{
            Vector3 targetPos2D =( Character.circleArea-5f) * UnityEngine.Random.insideUnitCircle;//edited by prince
			targetPos2D = new Vector3(targetPos2D.x, 0, targetPos2D.y);
			foreach (KeyValuePair<Character, float> author in GameManager.ScoreAreaList.OrderByDescending(key => key.Value))
			{
				//Vector3 closestPoint = author.Key.area.GetComponent<MeshCollider>().ClosestPointOnBounds(targetPos2D);//author.Key.gameObject.GetComponent<MeshCollider>().ClosestPointOnBounds(targetPos2D);
				//float distance = Vector3.Distance(closestPoint, targetPos2D);
				if (Vector3.Distance(author.Key.area.GetComponent<MeshCollider>().ClosestPointOnBounds(targetPos2D), targetPos2D) < 3)
					return FindFreeArea();
			}
			for(int i=0;i<Paths.Length;i++)
            {
				if( Vector3.Distance( Paths[i].ClosestPointOnBounds(targetPos2D),targetPos2D)<3)
					return FindFreeArea();
			}
			//	if(Vector3.Distance())
			return targetPos2D;
		}else
        {
			return Vector3.positiveInfinity;
        }
	}
	void EnemyInitialisation(Vector3 pos)
	{
		//
		GameObject enemy;
		GameObject areaIndicator = Instantiate(areaPercentIndicator, areaUiParent);
		//GameObject enemy = Instantiate(enemyPrefab,pos, Quaternion.identity);
		//Character enemyChar = enemy.GetComponent<Character>();
		//
		if (enemyCreateCount % 17 == 0)
            shuffle();
		//Debug.Log("enemyCreateCount" + enemyCreateCount);
		//Debug.Log("shuffledArray[enemyCreateCount]" + shuffledArray[enemyCreateCount]);
		//	enemy.gameObject.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
		//Debug.LogError("enemyCreateCount" + enemyCreateCount);
		if (shuffledArray[enemyCreateCount] %2==0)
        {
			 enemy = Instantiate(enemyParent.transform.Find("JellyCar").gameObject, pos, Quaternion.identity);
			Character enemyChar = enemy.GetComponent<Character>();
			//create colour one
			//Debug.Log("Coloured One");
            
            enemyChar.color = Set1EnemyColour[shuffledArray[enemyCreateCount]/2];
			areaIndicator.GetComponent<Image>().color = enemyChar.color;
			//enemy.GetComponent<MeshFilter>().mesh = jellyCar;
			//
			//do it now
			Material enemyMaterial = Instantiate(enemy.GetComponent<MeshRenderer>().material);
			enemyMaterial.color = enemy.GetComponent<Character>().color;
			//df//enemy.GetComponent<MeshRenderer>().material = enemyMaterial;jk
			//Debug.LogError(enemy.GetComponent<Character>().area.gameObject.name);
			enemy.GetComponent<Character>().JelliCarColour = enemyMaterial.color;
			//gh
			//
		}
		else
        {
			int childNo=((shuffledArray[enemyCreateCount] - 1) / 2);
			enemy = Instantiate(enemyParent.transform.GetChild(childNo).gameObject, pos, Quaternion.identity);
			enemy.GetComponent<Explosion>().Mat = endAnimMat[childNo];
			//Debug.LogError("childNo"+childNo);
			//enemyChar.color = Color.white;
			//Debug.Log("shuffledArray[enemyCreateCount]::  " + shuffledArray[enemyCreateCount]);
			//Debug.Log("cars.count" + cars.transform.childCount);
			//Debug.Log("ooo" + (shuffledArray[enemyCreateCount] - 1) / 2);
			areaIndicator.GetComponent<Image>().sprite = Set2EnemyImage[(shuffledArray[enemyCreateCount] - 1) / 2];
			//enemy.GetComponent<MeshFilter>().mesh = cars.transform.GetChild((shuffledArray[enemyCreateCount]-1)/2).GetComponent<MeshFilter>().mesh;
			//create custom one

		}
		//GameObject areapercent = Instantiate(areaPercentText, areaTextParent);
		//enemy.GetComponent<Character>().areaPercentText = areapercent.GetComponent<Text>();
		GameObject namepanel = Instantiate(namePanelText, namePanelParent);
		enemy.GetComponent<Character>().namePanel = namepanel.GetComponent<Text>();
		enemy.GetComponent<Character>().areaIndicator = areaIndicator.GetComponent<RectTransform>();

		enemyCreateCount++;
    }
	void SetColour()
	{
		Set1EnemyColour[0] = Color.red;
		Set1EnemyColour[1] = Color.green;
		Set1EnemyColour[2] = Color.black;
		Set1EnemyColour[3] = Color.blue;
		Set1EnemyColour[4] = Color.cyan;
		Set1EnemyColour[5] = Color.gray;
		Set1EnemyColour[6] = Color.grey;
		Set1EnemyColour[7] = Color.white;
		Set1EnemyColour[8] = Color.yellow;
		Set1EnemyColour[9] = Color.magenta;
	}
	void shuffle()
    {
		enemyCreateCount = 0;
		List<int> tempArray = new List<int>();

		for (int i=0;i<enemyCount;i++)
        {
			if ((PlayerPrefs.GetInt("SelectedCar") * 2 + 1) != i)
			{ tempArray.Add(i);
				//Debug.Log("i" + i);
			}
        }
		//Debug.Log("tempArray.Count" + tempArray.Count);
		for(int i=0;i<enemyCount-1;i++)
        {
			//Debug.Log("i" + i);			
			shuffledArray[i] = tempArray[UnityEngine.Random.Range(0, tempArray.Count)];
			//Debug.Log("shuffledArray[i]" + shuffledArray[i]);
			tempArray.Remove(shuffledArray[i]);
			//Debug.Log("ended");
        }
		
    }

    public void OnUnityAdsReady(string placementId)
    {
        // throw new NotImplementedException();
    }

    public void OnUnityAdsDidError(string message)
    {
        // throw new NotImplementedException();
    }

    public void OnUnityAdsDidStart(string placementId)
    {
        // throw new NotImplementedException();
    }

    //public void OnUnityAdsDidFinish(string placementId, ShowResult showResult)
    //{
    //    //  throw new NotImplementedException();
    //}
}