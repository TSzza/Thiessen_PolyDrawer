using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bounce : MonoBehaviour
{
	// Start is called before the first frame update

	public GameObject Ring;
	public Vector3 OriR;

	public float BreatheMaxTime = 2f, BreatheAverageTime = 2f, BreatheRange = 0.1f , Breathe, lastBreathTime;

	public bool IsBouncing;
	public bool IsChoosing;
	public float lastBounceTime;
	public AnimationCurve curve;
	public float MaxTime = 1f;
	public float Multy = 0.6f;
	public float DragMulty = 1f;
	public float ClickMulty = 2f;
	//public float ClickMultySet = 1.5f;

	public bool start;
	void Start()
	{
		if (Ring != null) OriR = Ring.transform.localScale;
		//BreatheMaxTime = BreatheAverageTime * UnityEngine.Random.Range(0.7f, 1.4f);
		//lastBreathTime = BreatheAverageTime * UnityEngine.Random.Range(0f, 1f);
	}
	// Update is called once per frame
	void Update()  // UI 优先
	{
		//if (Hear_Mouse.Click == false && Hear_Mouse.Drag == false
		//		&&
		//		(Dots_Manager.MOVING==false|| !IsSimpleDot )
		//		) //在普通点不进行操作时，进行呼吸
		//	{
		//	Breathe = Mathf.Sin(((Time.time - lastBreathTime) / BreatheMaxTime) * 2 * Mathf.PI) * BreatheRange;
		//	if (Time.time - lastBreathTime > BreatheMaxTime)
		//	{
		//		BreatheMaxTime = BreatheAverageTime * UnityEngine.Random.Range(0.7f, 1.4f);
		//		lastBreathTime = Time.time;
		//	}
		//}
		//else
		//{
		//	Breathe = Mathf.Lerp(Breathe, 0, 0.9f);
		//}

		if (start == true)  // 开弹
		{
			start = false;
			IsBouncing = true;
			lastBounceTime = Time.time;
		}
	}
	float lastChangeTime;
	//public AudioSource Audio;
	//bool AudioFlag = false;
	void LateUpdate()
	{
		if (Ring != null) Ring.transform.localScale = OriR // + new Vector3(Breathe, Breathe, 0)) 
													* Multy * ClickMulty * DragMulty * curve.Evaluate((Time.time - lastBounceTime) / MaxTime);
		if (Time.time - lastBounceTime > MaxTime) IsBouncing = false;
	}
}

/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Bounce : MonoBehaviour
{
	// Start is called before the first frame update

	public GameObject MainController;
	public GameObject Ring;
	public Vector3 OriR;
	public bool IsBouncing;
	public float lastBounceTime;
	public AnimationCurve curve;
	public float MaxTime = 1f;
	public float Multy = 0.6f;
	public float DragMulty = 1f;
	public float ClickMultySet = 2f;
	public bool IsChoosing;
	
	static public bool IsDraggingDot;

	public bool IsPlay, IsStop, IsRetry ,IsNum , IsDotShower, IsMus, IsAxis , IsUI , IsInputer;
	void Start()
	{
		if (IsPlay || IsStop || IsRetry || IsNum || IsDotShower || IsMus || IsAxis || IsInputer ) IsUI = true;
		
		if (Ring == null)
		{
			Debug.LogError("!"+name);
		}////////////////////
		if (Ring != null) OriR = Ring.transform.localScale;
		MainController = GameObject.Find("MainController");
	}
	// Update is called once per frame
	void Update()  // UI 优先检测
	{
		if(!IsUI) return;

		if (Dots_Manager.Dis2D(Hear_Mouse.MousePos, this.transform.position) <= OriR.x * 0.8f)
		{
			if (Hear_Mouse.Click == true)
			{
				Hear_Mouse.Click = false;
				IsChoosing = true;
				DragMulty = 1.2f;

				if (IsPlay == true)
				{
					Dots_Manager.MOVING = true;
				}
				if (IsStop == true)
				{
					Dots_Manager.MOVING = false;
				}
				if (IsRetry == true)
				{
					Dots_Manager.RETRY = true;
				}
				if(IsNum == true)
				{
					Dots_Manager.SHOWNUM = !Dots_Manager.SHOWNUM;
					Debug.Log($"SHOWNUM!!--{Dots_Manager.SHOWNUM}--{Time.time}");
					if (Dots_Manager.SHOWNUM == false) MainController.GetComponent<Dots_Manager>().ClearNum();
					else MainController.GetComponent<Polygram>().CheckPolygram();
				}
			}
		}
		//if (IsChoosing == true && IsNum == true && Time.time - lastChangeTime > 0.3f)
		//{
		//	lastChangeTime = Time.time;
		//	Dots_Manager.SHOWNUM = !Dots_Manager.SHOWNUM;
		//	if (Dots_Manager.SHOWNUM == false) MainController.GetComponent<Dots_Manager>().ClearNum();
		//}
		//if (IsChoosing == true && IsDotShower == true && Time.time - lastChangeTime > 0.3f)
		//{
		//	lastChangeTime = Time.time;
		//	Dots_Manager.SHOWDOTS = !Dots_Manager.SHOWDOTS;
		//}
		//if (IsChoosing == true && IsMus == true && Time.time - lastChangeTime > 0.3f)
		//{
		//	lastChangeTime = Time.time;
		//	if (AudioFlag == false)
		//	{
		//		AudioFlag = true;
		//		Audio.Play();
		//	}
		//	else
		//	{
		//		Audio.mute = !Audio.mute;
		//	}
		//}
		//if (IsChoosing == true && IsAxis == true && Time.time - lastChangeTime > 0.3f)
		//{
		//	lastChangeTime = Time.time;
		//	Dots_Manager.SHOWAXIS = !Dots_Manager.SHOWAXIS;
		//	if (Dots_Manager.SHOWAXIS == false) MainController.GetComponent<DrawAxis>().ClearAxis();
		//}

	}
	float lastChangeTime;
	public AudioSource Audio;
	bool AudioFlag = false;
	void LateUpdate()
	{
		if (IsChoosing == true && Hear_Mouse.Drag == false)
		{
			if(!IsUI) IsDraggingDot = false;  // 标示拖拽点
			IsChoosing = false;
			DragMulty = 1f;
		}
		if (!IsUI && IsChoosing == true && Hear_Mouse.Drag == true) // 拖拽移动
		{
			IsDraggingDot = true;
			DragMulty = 1.2f;
			this.transform.position = Dots_Manager.D2to3(Dots_Manager.V3to2(Hear_Mouse.MousePos));
			this.GetComponent<Moving>().OriPos = this.transform.position;
		}


        if(Dots_Manager.Dis2D(Hear_Mouse.MousePos,this.transform.position)<=OriR.x*0.5f)
		{
			if(Hear_Mouse.Click==true)   // 点击
			{
				Hear_Mouse.Click = false;
				IsChoosing = true;
				DragMulty = 1.2f;
			}
			if(IsBouncing==false)		// 靠近弹跳
			{
				IsBouncing = true;
				lastBounceTime = Time.time;
				OriR *= ClickMultySet;

			}
		}
		else
		{
			if(IsBouncing==true)
			{
				IsBouncing = false;
				lastBounceTime = Time.time;
				OriR /= ClickMultySet;
			}
		}
		if(Ring!=null) Ring.transform.localScale = OriR* Multy * DragMulty * curve.Evaluate((Time.time - lastBounceTime) / MaxTime);
	}
}
*/