using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hear_Camera : MonoBehaviour
{
	private int lastWidth;
	private int lastHeight;
	private float lastSize;
	static public bool Moving;
	public bool moving;
	public Vector3 lastPos;

	// Start is called before the first frame update
	void Start()
	{
		lastWidth = Screen.width;
		lastHeight = Screen.height;
		lastPos = this.transform.position;
		lastSize = Camera.main.orthographicSize;
	}

	// Update is called once per frame
	void Update()
	{
		if (Screen.width != lastWidth || Screen.height != lastHeight
			|| lastSize != Camera.main.orthographicSize
			|| lastPos != this.transform.position)
		{
			Moving = true;
			lastWidth = Screen.width;
			lastHeight = Screen.height;
			lastSize = Camera.main.orthographicSize;
			lastPos = this.transform.position;
		}
		else
		{
			Moving = false;
		}
		moving = Moving;
	}
}
