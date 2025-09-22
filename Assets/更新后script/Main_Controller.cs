using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main_Controller : MonoBehaviour
{
	public GameObject dotBoard;
	public GameObject cursor;
	void Start()
	{
		Cursor.visible = false;
#if UNITY_EDITOR
		Cursor.visible = true;
#endif
	}

	// Update is called once per frame
	void Update()
    {
		if(Input.GetKeyDown(KeyCode.D)&& Input.GetKeyDown(KeyCode.E)) Cursor.visible = true;
		if (Input.GetMouseButtonDown(1))
		{
			dotBoard.GetComponent<DotBoardBehavior>().dot = null;
		}
		if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
	}
}
