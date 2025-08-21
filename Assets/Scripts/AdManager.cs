using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds.Api;
using System;
//#if UNITY_ADS
using UnityEngine.Advertisements; // only compile Ads code on supported platforms
//#endif
public class AdManager : MonoBehaviour/*, IUnityAdsListener*/
{
    // Start is called before the first frame update
    string gameId = "3792233";
    //private RewardBasedVideoAd videoAd;
    private string videoAdId = "ca-app-pub-1622979430769640/6907140819";
    public void Awake()
    {
        DontDestroyOnLoad(this);
        if (FindObjectsOfType(GetType()).Length > 1)
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        //Advertisement.AddListener(this);
        //Advertisement.Initialize(gameId, false);
        //InitialiseRewardCarAd();//prince beta test
        //adBtn.interactable = false;
    }
    //void InitialiseRewardCarAd()
    //{
    //    videoAd = RewardBasedVideoAd.Instance;
    //    //videoAd.OnAdLoaded += HandleRewardCarVideoLoaded;
    //    //videoAd.OnAdFailedToLoad += HandleRewardCarVideoFailedToLoad;
    //    //videoAd.OnAdRewarded += HandleRewardCarVideoRewarded;
    //    videoAd.OnAdClosed += VideoAdClosed;
    //    RequestVideoAd();
    //}
    //public void RequestVideoAd()
    //{
    //    AdRequest request = new AdRequest.Builder().Build();
    //    videoAd.LoadAd(request, videoAdId);
    //}
    public void VideoAdClosed(object sender, EventArgs args)
    {
        //RequestVideoAd();
    }
    public  void ShowAd()
    {
        if (!PlayerPrefs.HasKey("RemoveAdPurchased")) //prince beta
        {
            //if (videoAd.IsLoaded())
            //{
            //    videoAd.Show();
            //}
            //#if UNITY_ADS
            //else
            //{
            //    if (!Advertisement.IsReady())
            //    {
            //        //Debug.Log("advertisement is not ready");
            //        return;
            //    }
            //    Advertisement.Show("video");
            //}
//#endif
        }
       
    }
    
    public void ShowVideoAd()
    {
        ShowAd();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    //
    //public void DoubleCoinNow()
    //{
    //    if (Advertisement.IsReady("double_coin"))
    //    {
    //        var options = new ShowOptions { resultCallback = HandleDoubleCoinResult };
    //        Advertisement.Show("double_coin", options);
    //    }
    //}

    private void HandleDoubleCoinResult(ShowResult result)
    {
        switch (result)
        {
            case ShowResult.Finished:

                //Transform reward_double = GameObject.Find("x2_effect").transform.GetChild(0);
                //reward_double.GetComponent<Text>().text = "$" + reward;
                //reward_double.gameObject.SetActive(true);

                //reward = reward * 2;
                //score = reward * 250;
                //// GameObject.Find("Reward").GetComponent<Text>().text = "$" + reward;
                //cashForSend = MainmenuManager.cash + reward;
                //hashString = score + cashForSend + MainmenuManager.gameMode + WebServices.secretkey + MainmenuManager.rentedBikeCoupon;
                // Debug.LogError("1");
                // Give coins etc.
                break;
            case ShowResult.Skipped:
                //Debug.Log("The ad was skipped before reaching the end.");
                break;
            case ShowResult.Failed:
                //Debug.LogError("The ad failed to be shown.");
                break;
        }
       // GameObject.Find("Testad").transform.GetChild(0).gameObject.GetComponent<Text>().text = "" + result;
    }

    public void OnUnityAdsReady(string placementId)
    {
       // throw new System.NotImplementedException();
    }

    public void OnUnityAdsDidError(string message)
    {
      //  throw new System.NotImplementedException();
    }

    public void OnUnityAdsDidStart(string placementId)
    {
      //  throw new System.NotImplementedException();
    }

    public void OnUnityAdsDidFinish(string placementId, ShowResult showResult)
    {
      //  throw new System.NotImplementedException();
    }
    //
}
