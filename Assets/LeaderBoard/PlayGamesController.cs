using System.Collections;
using System.Collections.Generic;
using UnityEngine;


using UnityEngine.SocialPlatforms;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayGamesController : MonoBehaviour {

    //public Text mainText;
    public static bool isSignedIn = false;
    private void Awake()
    {
        DontDestroyOnLoad(this);
        if (FindObjectsOfType(GetType()).Length > 1)
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        //AuthenticateUser();
    }
    
    //void AuthenticateUser()
    //{
    //    PlayGamesClientConfiguration config = new PlayGamesClientConfiguration.Builder().Build();
    //    PlayGamesPlatform.InitializeInstance(config);
    //    PlayGamesPlatform.Activate();
    //    Social.localUser.Authenticate((bool success) =>
    //    {
    //        if (success == true)
    //        {
    //            isSignedIn = true;
    //            //SceneManager.LoadScene("LeaderboardUI");
    //        }
    //        else
    //        {
    //            isSignedIn = false;
    //            //mainText.text = "Could not login to Google Play Games Services";
    //            //mainText.color = Color.red;
    //        }
    //    });
        
    //}

    //public static void PostToLeaderboard(int score)
    //{
    //    //Debug.LogError(score);
    //    if (isSignedIn)
    //    {
    //        Social.ReportScore(/*PlayerPrefs.GetInt("CoinsCount")*/score, GPGSIds.leaderboard_rank, (bool success) =>
    //        {
    //            if (success)
    //            {
    //                //Debug.Log("Posted new score to leaderboard");
    //            }
    //            else
    //            {
    //               // Debug.LogError("Unable to post new score to leaderboard");
    //            }
    //        });
    //    }
        
    //}

    //public static void ShowLeaderboardUI()
    //{
    //   // Debug.LogError("if (Social.localUser.authenticated value" + Social.localUser.authenticated);
    //    if (isSignedIn)
    //    {
    //        PlayGamesPlatform.Instance.ShowLeaderboardUI(GPGSIds.leaderboard_rank);
    //    }
    //    else
    //    {
    //      //  Debug.Log("user not signed in before to show leaderboard");
    //    }
    //}
}
