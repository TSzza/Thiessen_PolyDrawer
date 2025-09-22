using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Dot_Button : Base_Button
{
	Bounce bounce;
	Main_Controller main_controller;
	public void Start()
	{
		if (!this.GetComponent<Bounce>()) Debug.LogError($"{this.transform.parent.name}-{this.name}: loss bounce");
		bounce = this.GetComponent<Bounce>();
		main_controller = GameObject.Find("MainController").GetComponent<Main_Controller>();
	}
	public override void OnMouseEnter()
	{
		if (!Dots_Manager.SHOWDOTS) return;
		bounce.DragMulty = 1.1f;
	}
	public override void OnMouseExit()
	{
		if (!Dots_Manager.SHOWDOTS) return;
		bounce.DragMulty = 1f;
	}
	public override void OnMouseDown()
	{
		if (!Dots_Manager.SHOWDOTS) return;
		base.OnMouseDown();
		bounce.ClickMulty = 1.2f;
		bounce.IsChoosing = true;
		bounce.start = true;      // ¿ªµ¯
	}
	public override void OnMouseDrag()
	{
		if (!Dots_Manager.SHOWDOTS) return;
		//Debug.Log("Drag!!");
		bounce.DragMulty = 1.1f;
		bounce.IsChoosing = true;

		if (Time.time - MouseDownTime >= 0.15f)
		{
			Vector3 screenPosition = new Vector3(
				Hear_Mouse.MousePos.x,
				Hear_Mouse.MousePos.y, 0);

			transform.position = V3zero(main_controller.cursor.transform.position,transform.position.z);

			this.GetComponent<Moving>().OriPos = this.transform.position;
		}
	}
	public override void OnMouseTap()
	{
		if (!Dots_Manager.SHOWDOTS) return;
		//Debug.Log("Tap!!");
		DotBoardBehavior DB = main_controller.dotBoard.GetComponent<DotBoardBehavior>();
		Dots_Manager.INPUTMODE = false;
		if (DB.dot == this)
		{
			DB.dot = null;
		}
		else
		{
			DB.dot = this;
			this.GetComponent<Dot_Simple>().DOT.MovePoint(this.GetComponent<Dot_Simple>().myPoint);
		}
	}
	public override void OnMouseUp()
	{
		if (!Dots_Manager.SHOWDOTS) return;
		base.OnMouseUp();
		bounce.ClickMulty = 1f;
		bounce.IsChoosing = false;
		if (bounce.IsBouncing == false)
		{
			bounce.start = true;
			bounce.lastBounceTime = Time.time;
		}
	}
	private Vector3 V3zero(Vector3 a,float z)
	{
		return new Vector3(a.x, a.y, z);
	}
}
