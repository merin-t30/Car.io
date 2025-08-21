using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
	 Transform target;
	private Vector3 startOffset;
	public Transform cars;
    //private void Awake()
    //{
    //    target = cars.GetChild(PlayerPrefs.GetInt("SelectedCar"));
    //    startOffset = transform.position - target.position;
    //    Debug.LogError("offest" + startOffset);//offest(0.0, 21.2, -16.2)
    //}
    private void Start()
    {
        target = cars.GetChild(PlayerPrefs.GetInt("SelectedCar"));
        startOffset = new Vector3(0.0f, 21.2f, -16.2f);
    }
    private void LateUpdate()
	{
        if(startOffset!=default)
		transform.position = target.position + startOffset;
	}
}