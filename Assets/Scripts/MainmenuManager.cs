using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using DanielLochner.Assets.SimpleScrollSnap;
//#if UNITY_ADS
using UnityEngine.Advertisements; // only compile Ads code on supported platforms
using GoogleMobileAds.Api;
//#endif
public class MainmenuManager : MonoBehaviour
{
    // Start is called before the first frame update
    public InputField nameInput;
    public Image[] starArray;
    public Sprite[] starImg;
    int starNo;
    public GameObject rateUsPopUp;
    public GameObject mainCam;
    public GameObject MusicToggle;
    public SimpleScrollSnap scrollScript;
    public GameObject rateUsPopup;
    public GameObject worldCanvas;
    public GameObject removeAdBtn;
    string banner_id = "mainmenu_banner";
    public Transform carParent;
    public GameObject unlockPopup;
    public Text unlockNoticeText;
    public Text unlockVideoCount;
    public GameObject[] unLocks;
    public GameObject proPackPopup;
    public Transform howToPlayParent;
    int howToPlayInt = -1;
    public Button[] videoBtn;
    public  GameObject quitPopup;
    private BannerView bannerView;
    private string bannerID = "ca-app-pub-3940256099942544/6300978111";//"ca-app-pub-1622979430769640/6051238610";
    //private RewardBasedVideoAd rewardCarAd;
    private string rewardCarAdId = "ca-app-pub-3940256099942544/5224354917"; //"ca-app-pub-1622979430769640/3237867857";
    bool isRewardCarAdCalled = false;
    private string appID = "ca-app-pub-1622979430769640~2963192222";
    public GameObject xmasAnimObj;
    bool is60secDelayOver = true;
    public Button howToPlayBtn;
    bool isGotoGamePressed = false;

    private RewardedAd rewardedAd;

    void Start()
    {
        //Vector3[] targetpositions;
        //if (targetpositions.Length>1)
        //Debug.LogError("targetpositions.Length" + targetpositions==default);
        //PlayerPrefs.DeleteAll();
        //MobileAds.Initialize(appID);
        if (PlayerPrefs.HasKey("UserName"))
        nameInput.text= PlayerPrefs.GetString("UserName");
        //Debug.Log("start called");
        if (PlayerPrefs.GetInt("Music") == 0)
            MusicToggle.SetActive(true);
        else
            MusicToggle.SetActive(false);
        GameObject.Find("Music").GetComponent<AudioSource>().enabled = MusicToggle.activeSelf;
        //Debug.Log(PlayerPrefs.GetInt("PlayCount"));
        
        if (PlayerPrefs.GetInt("PlayCount") >= 10 && PlayerPrefs.GetInt("PlayCount") % 10 == 0&&!PlayerPrefs.HasKey("Rated"))
        {
            rateUsPopup.SetActive(true);
            worldCanvas.SetActive(false);
        }
        InAppPurchaseInitialization();
        UnLockCars();
        //RequestBanner();//prince beta
        //InitialiseRewardCarAd();
        /*
         * CHIRSTMAS UPDATE
        if (!PlayerPrefs.HasKey("Xmas2020"))
        {
            scrollScript.gameObject.SetActive(false);
            xmasAnimObj.SetActive(true);
        }
        */
    }
    //void InitialiseRewardCarAd()
    //{
    //    rewardCarAd = RewardBasedVideoAd.Instance;   
    //    rewardCarAd.OnAdRewarded += HandleRewardCarVideoRewarded;
    //    rewardCarAd.OnAdClosed += HandleRewardCarVideoClosed;
    //    RequestRewardCarAd();
    //}
    void InAppPurchaseInitialization()
    {
        if (PlayerPrefs.HasKey("IsPurchasedPremium"))
        {
            Debug.Log("Purchase premium");
            removeAdBtn.SetActive(false);
        }

        else if (PlayerPrefs.HasKey("RemoveAdPurchased"))
        {
            removeAdBtn.SetActive(false);
            MobileAds.Initialize(initStatus =>
            {
                Debug.Log("AdMob initialized");
                RequestRewardedAd();
            });
        }
        else {
            MobileAds.Initialize(initStatus =>
            {
                Debug.Log("AdMob initialized");
                RequestBanner();
                RequestRewardedAd();
            });
        }
       

    }


    #region Ads

    private void RequestBanner() {
        // Destroy old banner if exists
        if (bannerView != null)
        {
            bannerView.Destroy();
        }

        bannerView = new BannerView(bannerID, AdSize.Banner, AdPosition.Bottom);
        //AdRequest request = new AdRequest.Builder().Build();
        bannerView.LoadAd(new AdRequest());
    }

    private void RequestRewardedAd() {

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        RewardedAd.Load(rewardCarAdId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                // The ad failed to load.
                return;
            }
            // The ad loaded successfully.

            rewardedAd = ad;

            // (optional) subscribe to events
            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Rewarded ad closed.");
                RequestRewardedAd(); // load the next one automatically
            };
        });

    }


    public void ShowRewardedAds() {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                // The ad was showen and the user earned a reward.
                Debug.Log("Add was shown and rewarded");
                CarRewardAdSuccess();
                RequestRewardedAd();
                
            });
        }

    }
    #endregion

    // Update is called once per frame
    public void QuitApplication()
    {
        Application.Quit();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            //Debug.Log("cancel button pressed case  1");
            quitPopup.SetActive(true);
            worldCanvas.SetActive(false);
            //Debug.Log("cancel button pressed case2");
        }
        if (unlockPopup.activeSelf)
        {
            //if((rewardCarAd.IsLoaded())&&(is60secDelayOver))
            //{
            //    videoBtn[0].interactable = true;
            //    videoBtn[1].interactable = true;
            //}
            //else
            //{
            //    videoBtn[0].interactable = false;
            //    videoBtn[1].interactable = false;
            //}
            
        }
        if ( rateUsPopUp.activeSelf)
        {
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                pointerId = -1,
            };

            pointerData.position = Input.mousePosition;

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count > 0)
            {
                for (int i = 0; i < results.Count; ++i)
                {
                    if(int.TryParse(results[i].gameObject.name,out starNo))
                    {
                        for (int j=0;j<5;j++)
                        {
                            if (starNo > j)
                                starArray[j].sprite = starImg[1];
                            else
                                starArray[j].sprite = starImg[0];
                        }
                    }
                    
                }
            }
        }
       
    }
    /*CHRISTMAS UPDATE
    public void ChristMasGiftReceived()
    {
        PlayerPrefs.SetInt("CurrentPanel", 6);
        //Xmas2020
        PlayerPrefs.SetInt("Xmas2020", 1);
        UnLockCars();
        scrollScript.GetComponent<SimpleScrollSnap>().Setup();
    }
    */
    public void GoToGame()
    {
        if (PlayerPrefs.GetInt("PlayCount") == 0&& !PlayerPrefs.HasKey("HowToPlayClicked"))
        {
            isGotoGamePressed = true;
            howToPlayBtn.onClick.Invoke();
        }
        else
        {
            if (!string.IsNullOrEmpty(nameInput.text) && !string.IsNullOrWhiteSpace(nameInput.text))
                PlayerPrefs.SetString("UserName", nameInput.text);
            //PlayerPrefs.SetInt("SelectedCar", int.Parse(nameInput.text));
            // Debug.LogError("vurrentpanel" + scrollScript.CurrentPanel);
            //Debug.LogError("SelectedCar"+ scrollScript.CurrentPanel);
            //Debug.LogError("SelectedCarSS" + (int.Parse(carParent.GetChild(scrollScript.CurrentPanel).name) - 1));
            // CurrentPanel
            PlayerPrefs.SetInt("CurrentPanel", scrollScript.CurrentPanel);
            //Debug.LogError(scrollScript.CurrentPanel);
            //if(scrollScript.CurrentPanel)
            if (carParent.transform.GetChild(scrollScript.CurrentPanel).transform.Find("Unlock").gameObject.activeSelf)
                carParent.transform.GetChild(scrollScript.CurrentPanel).transform.Find("Unlock").GetComponent<Button>().onClick.Invoke();
            else
            {
                PlayerPrefs.SetInt("SelectedCar", (int.Parse(carParent.GetChild(scrollScript.CurrentPanel).name) - 1));
                SceneManager.LoadScene("Gameplay");//prince
            }
        }
    }
    public void RateUsReviewSend()
    {
        if (starArray[4].sprite == starImg[1])
        {   Application.OpenURL("https://play.google.com/store/apps/details?id=com.Daynextstudios.Car.io");
            PlayerPrefs.SetInt("Rated", 1);
        
        }
        else
        {
            SendEmail();
            //Debug.LogError("sendemail");
        }
    }
    //public void SendEmail()
    //{
    //    string email = "day@gmail.com";
    //    string subject = MyEscapeURL("My Subject:Bugs");
    //    string body = MyEscapeURL("My Body\r\nFull of non-escaped chars");

    //    Application.OpenURL("mailto:" + email + "?subject=" + subject + "&body=" + body);
    //}
    //
    public void SendEmail()
    {
        //email Id to send the mail to
        string email = "daynextstudios@gmail.com";
        //subject of the mail
        string subject = MyEscapeURL("FEEDBACK/SUGGESTION OF CAR.IO");
        //body of the mail which consists of Device Model and its Operating System
        string body = MyEscapeURL("Please Enter your message here\n\n\n\n\n" +
            "******________******" +
            "\n\nPlease Do Not Modify This\n\n" +           
            "Unique_Name :" + SystemInfo.deviceUniqueIdentifier + "\n\n" +
            "Platform :" + Application.platform + "\n\n" +
            "Model : " + SystemInfo.deviceModel + "\n\n" +
            "OS : " + SystemInfo.operatingSystem + "\n\n" +
            "******________******");
        //Open the Default Mail App
        Application.OpenURL("mailto:" + email + "?subject=" + subject + "&body=" + body);
    }

   
    string MyEscapeURL(string URL)
    {
        return WWW.EscapeURL(URL).Replace("+", "%20");
    }
    public void MusicToggleChanged()
    {
       // Debug.Log("music toggled called");
        //Debug.Log("prev" + PlayerPrefs.GetInt("Music"));
       PlayerPrefs.SetInt("Music", (1- PlayerPrefs.GetInt("Music")));
       // Debug.Log("After" + PlayerPrefs.GetInt("Music"));

        if (PlayerPrefs.GetInt("Music") == 0)
            MusicToggle.SetActive(true);
        else
            MusicToggle.SetActive(false);
        GameObject.Find("Music").GetComponent<AudioSource>().enabled = MusicToggle.activeSelf;
    }
        //IEnumerator ShowBannerWhenReady()
        //{
        //    while (!Advertisement.IsReady(banner_id))
        //    {
        //        yield return new WaitForSeconds(0.5f);
        //    //Debug.Log("Banner ad not displayed");
        //    }
        //// Advertisement.ba//.Banner.Show(banner_id);
        ////  bann
        ////Advertisement.Banner.Show(banner_id);//.banner//.Show(banner_id);
        ////Advertisement.Show(banner_id);
        //}
    public void ActiveUnlockPopup(string  text1)
    {
        //Debug.LogError(text1);
        unlockPopup.SetActive(true);
        scrollScript.gameObject.SetActive(false);
       // Debug.LogError("unlockPopup.transform.childCount" + unlockPopup.transform.childCount);
        Transform parent = unlockPopup.transform.GetChild(0);
        //premium
        if (text1 == "premium")
            parent.GetChild(0).gameObject.SetActive(false);
        else
            parent.GetChild(0).gameObject.SetActive(true);
        for (int i = 1; i < parent.childCount; i++)
        {            
            if (parent.GetChild(i).name == text1)
                parent.GetChild(i).gameObject.SetActive(true);
            else
                parent.GetChild(i).gameObject.SetActive(false);
        }
        if (scrollScript.CurrentPanel == 4)
            unlockVideoCount.text = "*" + (3 - PlayerPrefs.GetInt("FirstCarRewardVideo"));
        else if (scrollScript.CurrentPanel == 5)
            unlockVideoCount.text = "*" + (3 - PlayerPrefs.GetInt("SecondCarRewardVideo"));
    }

   public   void UnLockCars()
    {
        //0.play 25 times
        //1.cover 25% of map
        //2. kill 25 people
        //3.video ad
        //4.video ad
        //5.cover 75% of map
        //6.premium only
        //7.iap
         
        if (PlayerPrefs.HasKey("IsPurchasedPremium"))
        {
            for (int i = 0; i < unLocks.Length; i++)
                unLocks[i].SetActive(false);
        }
        else
        {
            if (PlayerPrefs.GetInt("PlayCount") >= 25)
            {
                unLocks[0].SetActive(false);
            }
            if (PlayerPrefs.GetFloat("CoveredArea") >= 25f)
            {
                unLocks[1].SetActive(false);
            }
            if (PlayerPrefs.GetInt("HighestKills")>25)
            {
                unLocks[2].SetActive(false);
            }
            if (PlayerPrefs.GetInt("FirstCarRewardVideo") >= 3)//
            {
                unLocks[3].SetActive(false);
            }
            if (PlayerPrefs.GetInt("SecondCarRewardVideo") >= 3)//
            {
                unLocks[4].SetActive(false);
            }
            if (PlayerPrefs.GetFloat("CoveredArea") >= 75f||PlayerPrefs.HasKey("Xmas2020"))
            {
                unLocks[5].SetActive(false);
            }
            //if (PlayerPrefs.HasKey("IsPurchasedPremium"))//if premium purchased the every cars are available
            //{
            //    unLocks[6].SetActive(false);
            //}
            if (PlayerPrefs.HasKey("IsHelicopterBuyed"))
            {
                unLocks[7].SetActive(false);
            }
        }
    }
    //public void RewardCarAdClicked()
    //{
    //    // Debug.LogError("RewardCarAdClicked");
    //    if (rewardCarAd.IsLoaded())
    //    {
    //        StartCoroutine(Ad60sDelay());
    //        isRewardCarAdCalled = true;
    //        rewardCarAd.Show();
    //    }
    //    //else if (Advertisement.IsReady("RewardCar"))
    //    //{
    //    //    var options = new ShowOptions { resultCallback = HandleDoubleCoinResult };
    //    //    Advertisement.Show("RewardCar", options);
    //    //}
    //}
    IEnumerator Ad60sDelay()
    {
        is60secDelayOver = false;
        yield return new WaitForSecondsRealtime(30f);
        is60secDelayOver = true;
    }
    private void HandleDoubleCoinResult(ShowResult result)
    {
        if (result == ShowResult.Finished)
        {
            CarRewardAdSuccess();
          //  UnLockCars();
        }
    }
    bool start = false;

    void CarRewardAdSuccess()
    {
        if (scrollScript.CurrentPanel == 4)
        {
            //Debug.LogError("scrollScript.CurrentPanel==4");
            PlayerPrefs.SetInt("FirstCarRewardVideo", PlayerPrefs.GetInt("FirstCarRewardVideo") + 1);
            if (PlayerPrefs.GetInt("FirstCarRewardVideo") >= 3)
            {
                // Debug.LogError("case 1");
                unlockPopup.SetActive(false);
                carParent.transform.GetChild(scrollScript.CurrentPanel).transform.Find("Unlock").gameObject.SetActive(false);
                scrollScript.gameObject.SetActive(true);
            }
            else
            {
                //Debug.LogError("case 2");
                unlockVideoCount.text = "*" + (3 - PlayerPrefs.GetInt("FirstCarRewardVideo"));
            }
            //carParent.transform.GetChild(scrollScript.CurrentPanel).
        }
        else if (scrollScript.CurrentPanel == 5)
        {
            //Debug.LogError("scrollScript.CurrentPanel==5");
            PlayerPrefs.SetInt("SecondCarRewardVideo", PlayerPrefs.GetInt("SecondCarRewardVideo") + 1);
            if (PlayerPrefs.GetInt("SecondCarRewardVideo") >= 3)
            {
                //Debug.LogError("case 3");
                unlockPopup.SetActive(false);
                carParent.transform.GetChild(scrollScript.CurrentPanel).transform.Find("Unlock").gameObject.SetActive(false);
                scrollScript.gameObject.SetActive(true);
            }
            else
            {
                // Debug.LogError("case 4");
                unlockVideoCount.text = "*" + (3 - PlayerPrefs.GetInt("SecondCarRewardVideo"));
            }
        }
    }
    public void AfterPurchasedHelicopter()
    {
        if (!start)
        {
            Invoke("AfterPurchasedHelicopter", 0.1f);
            start = true;
            return;
           }
        unlockPopup.SetActive(false);
        PlayerPrefs.SetInt("IsHelicopterBuyed", 1);
        scrollScript.gameObject.SetActive(true);
        UnLockCars();
        start = false;
    }
    public void AfterPurchasedPremium()
    {
        if (!start)
        {
            Invoke("AfterPurchasedPremium", 0.1f);
            start = true;
            return;
        }
        scrollScript.gameObject.SetActive(true);
        PlayerPrefs.SetInt("IsPurchasedPremium", 1);
        PlayerPrefs.Save(); // makes sure it's written to disk
        UnLockCars();
        proPackPopup.SetActive(false);
        unlockPopup.SetActive(false);
        start = false;


        removeAdBtn.SetActive(false);
        if (bannerView != null) {
            bannerView.Destroy();
            bannerView = null;
        }

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }
    }
    public void AfterPurchasedNoAds()
    {
        if (!start)
        {
           // Debug.LogError("case 1");
            Invoke("AfterPurchasedNoAds", 0.1f);
            start = true;
            return;
        }
        else
        {
            //Debug.LogError("case 2");
            PlayerPrefs.SetInt("RemoveAdPurchased",1);
            scrollScript.gameObject.SetActive(true);
            unlockPopup.SetActive(false);
            start = false;
        }

        removeAdBtn.SetActive(false);
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }

      


    }
    public void HowToPlayNextPrev(bool value)
    {
        if(value)
        {
            howToPlayInt++;
        }
        else
        {
            howToPlayInt--;
        }
        //Debug.LogError("howToPlayInt" + howToPlayInt);
        for (int i = 0; i < howToPlayParent.childCount; i++)
        {
            if(howToPlayInt==i||i==(howToPlayParent.childCount-1))
            {
                howToPlayParent.GetChild(i).gameObject.SetActive(true);
            }
            else
            {
                howToPlayParent.GetChild(i).gameObject.SetActive(false);
            }
            //if (((howToPlayInt == 0 && i == 5) || (howToPlayInt == (howToPlayParent.childCount - 1) && i == 6)))
            //{ howToPlayParent.GetChild(i).gameObject.SetActive(false); }
            //else if(i==5&& howToPlayInt !=0&& (howToPlayInt != (howToPlayParent.childCount - 1) && i == 6))
            //{
            //    howToPlayParent.GetChild(i).gameObject.SetActive(true);
            //}
            //else if(i ==howToPlayInt)
            //{ howToPlayParent.GetChild(i).gameObject.SetActive(true); }
            //else
            //{
            //  //  howToPlayParent.GetChild(i).gameObject.SetActive();
            //}
        }
        if (howToPlayInt != (howToPlayParent.childCount - 4))
            howToPlayParent.GetChild(5).gameObject.SetActive(true);
        if (howToPlayInt!=0)
            howToPlayParent.GetChild(6).gameObject.SetActive(true);

        //5next
        //6prev
        //if (howToPlayInt == howToPlayParent.childCount)
        //{
        //    howToPlayInt = -1;
        //    howToPlayParent.gameObject.SetActive(false);
        //}
        //else if (howToPlayInt == 0)
        //{
        //    howToPlayParent.transform.Find("Next").gameObject.SetActive(false);//else true
        //}
        //else if (howToPlayInt == (howToPlayParent.childCount - 1))
        //{
        //    howToPlayParent.transform.Find("Prev").gameObject.SetActive(false);//else true
        //}
    }
    public void HowToPlaySkipPressed()
    {
        PlayerPrefs.SetInt("HowToPlayClicked", 1);
        howToPlayInt = -1;
        howToPlayParent.gameObject.SetActive(false);
        if (PlayerPrefs.GetInt("PlayCount") == 0&&isGotoGamePressed)
        { GoToGame();
        }
    }
    //public void RequestBanner()
    //{
    //    if (!PlayerPrefs.HasKey("RemoveAdPurchased")) //prince beta
    //    {
    //        // Debug.LogError("0000000000RequestBanner");
    //        bannerView = new BannerView(bannerID, AdSize.Banner, AdPosition.Bottom);

    //        AdRequest request = new AdRequest.Builder().Build();

    //        bannerView.LoadAd(request);

    //        bannerView.Show();
    //    }
    //}
   
    public void HandleRewardCarVideoRewarded(object sender, Reward args)
    {
        if(isRewardCarAdCalled)
        {
        CarRewardAdSuccess();
         isRewardCarAdCalled = false;
        }
    }
    public void HandleRewardCarVideoClosed(object sender, EventArgs args)
    {
        //RequestRewardCarAd();
    }
    //public void RequestRewardCarAd()
    //{
    //    AdRequest request = new AdRequest.Builder().Build();
    //    rewardCarAd.LoadAd(request, rewardCarAdId);
    //}
    public void ShowLeaderBoard()
    {
        //PlayGamesController.ShowLeaderboardUI();
    }
    //Debug.LogError("GameObjectName" + howToPlayParent.GetChild(0).gameObject.name);
    //if (howToPlayParent.GetChild(i).gameObject.name == value)
    //{
    //    howToPlayParent.GetChild(i).gameObject.SetActive(true);
    //}
    //else
    //{
    //    howToPlayParent.GetChild(i).gameObject.SetActive(false);
    //}
    //public void ToHelicopterPage()
    //{
    //    scrollScript.gameObject.SetActive(false);
    //    unlockPopUp.SetActive(true);
    //   for(int i=1;i<unlockPopUp.transform.childCount;i++)
    //    {
    //        if (unlockPopUp.transform.GetChild(i).name == "Buy Helicopter")
    //            unlockPopUp.transform.GetChild(i).gameObject.SetActive(true);
    //        else
    //            unlockPopUp.transform.GetChild(i).gameObject.SetActive(false);
    //    }
    //}
    //public void BackFromHelicopterPage()
    //{
    //    scrollScript.gameObject.SetActive(true);
    //    unlockPopUp.SetActive(false);      
    //}
}
