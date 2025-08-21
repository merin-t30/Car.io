using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtraLifeSkipSCript : MonoBehaviour
{
    // Start is called before the first frame update
    public MainMenu mm;
    public GameObject extraLife;
    public void Skip()
    {
        //LeanTween.scale(extraLife,Vector3.one*1.25f,0.)
        //this.GetComponent<Animator>().runtimeAnimatorController.
        mm.GameOver();
        extraLife.SetActive(false);
    }
    public void SkipButtonPressed()
    {
        //extraLife.GetComponent<Animator>().enabled = false;
       // Debug.LogError("ExtraLife"+extraLife.GetComponent<Animator>().speed);
        extraLife.GetComponent<Animator>().speed = 5f;
        //LeanTween.scale(extraLife, Vector3.one * 1.25f, 0.1f).setOnComplete(
        //    () =>
        //    {
        //        LeanTween.scale(extraLife, Vector3.zero, 0.2f);
        //    }
        //    );
       // this.GetComponent<Animator>().Play(240);
    }
}
