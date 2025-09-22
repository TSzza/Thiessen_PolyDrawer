using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Button : Base_Button
{
	public enum Kind {IsPlay, IsStop, IsRetry, IsNum, IsDotShower, IsMus, IsAxis, IsInputter,IsAdd,IsDelete,IsTips }
	public Kind kind;
	Bounce bounce;
	static public bool CanAdd,CanDelete;
	Main_Controller main_Controller;
	public void Start()
	{
		if (!this.GetComponent<Bounce>()) Debug.LogError($"{this.transform.parent.name}-{this.name}: loss bounce");
		bounce = this.GetComponent<Bounce>();
		main_Controller = GameObject.Find("MainController").GetComponent<Main_Controller>();
	}
	public void Update()
	{
		if (kind == Kind.IsAdd)
		{
			Vector3 worldPosition = WorldCenter();
			// 检测该点上是否有碰撞体
			Collider2D collider = Physics2D.OverlapPoint(worldPosition);

			if (collider != null)
			{
				//Debug.Log("屏幕中心有碰撞体: " + collider.name);
				this.transform.parent.GetComponent<SpriteRenderer>().color = Color.grey;
			}
			else
			{
				//Debug.Log("屏幕中心没有碰撞体");
				this.transform.parent.GetComponent<SpriteRenderer>().color = Color.white;
			}
		}
		if (kind == Kind.IsDelete)
		{
			if(main_Controller.dotBoard.GetComponent<DotBoardBehavior>().dot == null)
			{
				this.transform.parent.GetComponent<SpriteRenderer>().color = Color.grey;
			}
			else
			{
				this.transform.parent.GetComponent<SpriteRenderer>().color = Color.white;
			}
		}
	}
	public GameObject Aim;
	public Vector3 WorldCenter()
	{
		// 获取屏幕中心的世界坐标
		Vector3 worldPosition = Aim.transform.position;
		worldPosition.z = 0;
		return worldPosition;
	}
	public override void OnMouseEnter()
	{
		bounce.DragMulty = 1.2f;
	}
	public override void OnMouseExit()
	{
		bounce.DragMulty = 1f;
	}
	public override void OnMouseDown()
	{
		base.OnMouseDown();
		bounce.ClickMulty = 1.5f;
		bounce.IsChoosing = true;
		bounce.start = true;      // 开弹
	}
	public override void OnMouseTap()
	{
		if (kind == Kind.IsInputter)
		{
			Dots_Manager.INPUTMODE = !Dots_Manager.INPUTMODE;
			if(Dots_Manager.INPUTMODE==false)
			{
				main_Controller.dotBoard.GetComponent<DotBoardBehavior>().EndInput();
			}
		}
	}
	public override void OnMouseDrag()
	{
		bounce.DragMulty = 1.1f;
		bounce.IsChoosing = true;
		//Vector3 screenPosition = new Vector3(
		//	Hear_Mouse.MousePos.x,
		//	Hear_Mouse.MousePos.y, 0);

		//transform.position = Camera.main.ScreenToWorldPoint(screenPosition);

		//this.GetComponent<Moving>().OriPos = this.transform.position;
	}
	public override void OnMouseUp()
	{
		base.OnMouseUp();

		if (kind == Kind.IsPlay)
		{
			Dots_Manager.MOVING = true;
		}
		if (kind == Kind.IsStop)
		{
			Dots_Manager.MOVING = false;
		}
		if (kind == Kind.IsRetry)
		{
			Dots_Manager.RETRY = true;
		}
		if (kind == Kind.IsNum)
		{
			Dots_Manager.SHOWNUM = !Dots_Manager.SHOWNUM;
			if (Dots_Manager.SHOWNUM == true)
			{
				main_Controller.GetComponent<Polygram>().CheckPolygram();
			}
			else
			{
				main_Controller.GetComponent<Dots_Manager>().ClearAllNum();
			}
		}
		if (kind == Kind.IsDotShower)
		{
			Dots_Manager.SHOWDOTS = !Dots_Manager.SHOWDOTS;
		}
		if (kind == Kind.IsAxis)
		{
			Dots_Manager.SHOWAXIS = !Dots_Manager.SHOWAXIS;
		}
		if (kind == Kind.IsAdd)
		{
			if (this.transform.parent.GetComponent<SpriteRenderer>().color == Color.white)
			{
				main_Controller.GetComponent<Thiessen_Polygon>().AddPoint(WorldCenter());
				if (Dots_Manager.SHOWNUM) main_Controller.GetComponent<Dots_Manager>().CheckPolygram();
			}
		}
		if (kind == Kind.IsDelete)
		{
			if(main_Controller.dotBoard.GetComponent<DotBoardBehavior>().dot != null)
			{
				main_Controller.GetComponent<Thiessen_Polygon>().DeletePoint(
									main_Controller.dotBoard.GetComponent<DotBoardBehavior>().
									dot.GetComponent<Dot_Simple>().myPoint);
				if (Dots_Manager.SHOWNUM) main_Controller.GetComponent<Dots_Manager>().CheckPolygram();
			}
		}
		if(kind==Kind.IsTips)
		{
			if(Aim.activeInHierarchy==false)
			{
				Aim.SetActive(true);
				Aim.GetComponent<AdjustScreen>().Adjust();
			}
			else
				Aim.SetActive(false);
		}

		bounce.ClickMulty = 1f;
		bounce.IsChoosing = false;
		if (bounce.IsBouncing == false)
		{
			bounce.start = true;
			bounce.lastBounceTime = Time.time;
		}
	}
}
