using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class Dot_Simple : Base_Script
{
    // Start is called before the first frame update
    void Start()
	{
		if (Dots_Manager.SHOWDOTS == false)
		{
			this.transform.GetComponent<Bounce>().Ring.SetActive(false);
		}
		lastPos = this.transform.position;
		DOT = GameObject.Find("MainController").GetComponent<Dots_Manager>();
	}
	public static bool IsDraggingDot;
	public ulong ID;
	public Point myPoint;
	public enum Kind {simple,tmdot};
	public Kind kind;
	public Vector3 lastPos;
	public Dots_Manager DOT;
	//public bool NotAwake;
	//public GameObject Circle;
    // Update is called once per frame

	void Awaken() // 唤醒，把自己加进计算当中
	{
		myPoint = DOT.GetComponent<Thiessen_Polygon>().AddPoint(this.transform.position,true);
		myPoint.FBX = this.gameObject;
	}
	bool NearEdge()
	{
		float W = Vector3.Magnitude(Camera.main.ViewportToWorldPoint(new Vector3(0.05f, 0.1f, 0))
								- Camera.main.ViewportToWorldPoint(new Vector3(0.55f, 0.1f, 0))
								) * 2;
		float H = Vector3.Magnitude(Camera.main.ViewportToWorldPoint(new Vector3(0.1f, 0.05f, 0))
								- Camera.main.ViewportToWorldPoint(new Vector3(0.1f, 0.55f, 0))
								) * 2;
		Vector3 leftdown = Camera.main.ViewportToWorldPoint(new Vector3(0.01f, 0.01f, 0));
		Vector3 rightup = Camera.main.ViewportToWorldPoint(new Vector3(0.99f, 0.99f, 0));
		if (leftdown.x - W * 0.1f <= this.transform.position.x && this.transform.position.x <= rightup.x + W * 0.1f  &&
			leftdown.x - H * 0.15f <= this.transform.position.y && this.transform.position.y <= rightup.y + H * 0.15f)
			return true;
		return false;
	}

	void LateUpdate()
	{
		if (kind == Kind.simple)
		{
			//if(NotAwake&& NearEdge())// Circle.GetComponent<SpriteRenderer>().isVisible)
			//{
			//	// 获取自身的渲染器组件
			//	NotAwake = false;
			//	Awaken();
			//	Debug.Log("Awake " + this.myPoint.ID.ToString());
			//}

			try
			{
				ID = myPoint.ID;
			}
			catch
			{
				Debug.Log("FBXMissing!");
			}


			if(lastPos!=this.transform.position)
			{
				DOT.MovePoint(myPoint);
				IsDraggingDot = true;
			}

			if (Dots_Manager.SHOWDOTS == false)
			{
				this.transform.GetComponent<Bounce>().Ring.SetActive(false);
			}
			else if (this.transform.GetComponent<Bounce>().Ring.activeSelf == false)
			{
				this.transform.GetComponent<Bounce>().Ring.SetActive(true);
				this.transform.GetComponent<Bounce>().lastBounceTime = Time.time;
			}
			lastPos = this.transform.position;
		}
	}
}
