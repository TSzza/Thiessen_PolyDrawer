using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Base_Button : MonoBehaviour  // 实现几个：鼠标悬停，鼠标悬停结束（划过部分），鼠标点击，鼠标拖拽，鼠标快速点击，鼠标点击结束，鼠标拖拽结束
{
	public virtual void OnMouseEnter() // 鼠标开始悬停
	{

	}

	public virtual void OnMouseExit() // 鼠标停止悬停
	{

	}
	public float MouseDownTime = float.MaxValue;
	public virtual void OnMouseDown() // 鼠标点击
	{
		MouseDownTime = Time.time;
	}
	public virtual void OnMouseDrag() // 鼠标拖拽
	{

	}
	public virtual void OnMouseUp() // 鼠标脱离
	{
		if(Time.time-MouseDownTime<=0.2f)
		{
			OnMouseTap();
		}
	}
	public virtual void OnMouseTap() // 鼠标轻点
	{

	}
}
