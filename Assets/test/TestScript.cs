using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
	public static GameObject ddObj;	
	private void Awake()
	{
        if (!ddObj)
        {
            ddObj = this.gameObject;
            DontDestroyOnLoad(this);
        }
        else
            Destroy(this.gameObject);

    }
	// Update is called once per frame
	void Update()
    {
        
    }
}
