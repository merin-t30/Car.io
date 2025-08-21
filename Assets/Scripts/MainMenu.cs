using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
	public GameObject gameOver;
	int adCount = 4;
	private void Awake()
	{
		GameManager.gm.mm = this;
	}
    private void Start()
    {
		if(RemoteSettings.GetInt("AdCount")!=0)
		adCount= RemoteSettings.GetInt("AdCount");
	}
	
	public void PlayAgain()
    {
		Time.timeScale = 1;
		SceneManager.LoadScene("Mainmenu");
	}
	public void GameOver()
	{
		if(PlayerPrefs.GetInt("PlayCount")%adCount==0)//prince beta
        {
			GameObject.Find("AdManager").GetComponent<AdManager>().ShowVideoAd();
        }
		gameOver.SetActive(true);
	}
}