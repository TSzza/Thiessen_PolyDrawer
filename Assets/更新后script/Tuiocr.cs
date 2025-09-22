/*using System;
using System.Collections;
using System.Collections.Generic;
using TouchScript.Gestures;
using TouchScript.Gestures.TransformGestures;
using TouchScript.Hit;
using UnityEngine;

public class Tuiocr : MonoBehaviour
{
	private Vector3 Offset;
	private float zCoordinate;
	private void OnEnable()
	{
		if (kind == Kind.Tap)
		{
			GetComponent<TapGesture>().Tapped += endHandler;
			GetComponent<PressGesture>().Pressed += pressedHandler;
			GetComponent<TapGesture>().Cancelled += endHandler;
			GetComponent<PressGesture>().Cancelled += endHandler;
		}
		if (kind == Kind.Drag)
		{
			GetComponent<TapGesture>().Tapped += endHandler;
			GetComponent<TransformGesture>().Transformed += OnTransformed;
			GetComponent<TransformGesture>().TransformCompleted += endHandler;
			GetComponent<PressGesture>().Pressed += pressedHandler;
			GetComponent<TapGesture>().Cancelled += endHandler;
			GetComponent<PressGesture>().Cancelled += endHandler;
			GetComponent<TransformGesture>().Cancelled += endHandler;

			zCoordinate = Camera.main.WorldToScreenPoint(transform.position).z;
		}
	}
	private void OnDisable()
	{
		if (kind == Kind.Tap)
		{
			GetComponent<TapGesture>().Tapped -= endHandler;
			GetComponent<PressGesture>().Pressed -= pressedHandler;
			GetComponent<TapGesture>().Cancelled -= endHandler;
			GetComponent<PressGesture>().Cancelled -= endHandler;
		}
		if (kind == Kind.Drag)
		{
			GetComponent<TapGesture>().Tapped -= endHandler;
			GetComponent<TransformGesture>().Transformed -= OnTransformed;
			GetComponent<TransformGesture>().TransformCompleted -= endHandler;
			GetComponent<PressGesture>().Pressed -= pressedHandler;
			GetComponent<TapGesture>().Cancelled -= endHandler;
			GetComponent<PressGesture>().Cancelled -= endHandler;
			GetComponent<TransformGesture>().Cancelled -= endHandler;

			zCoordinate = Camera.main.WorldToScreenPoint(transform.position).z;
		}
	}
	public Kind kind;
	public enum Kind
	{
		Tap=0,Drag=1
	}
	private void endHandler(object sender, EventArgs e)
	{
		Debug.Log("END!");
		var B = GetComponent<Bounce>();
		B.EndingTUIO = true;
	}
	private void pressedHandler(object sender, EventArgs e)
	{
		Debug.Log("PRESS!");
		var B = GetComponent<Bounce>();
		B.ClickingTUIO = true;
		if (kind == Kind.Drag)
		{
			var transformGesture = GetComponent<TransformGesture>();
			Vector3 screenPosition = new Vector3(
				transformGesture.ScreenPosition.x,
				transformGesture.ScreenPosition.y,
				zCoordinate);
			Offset = transform.position - Camera.main.ScreenToWorldPoint(screenPosition) ;
		}
	}


	private void OnTransformed(object sender, System.EventArgs e)
	{
		Debug.Log("DRAG!");
		var B = GetComponent<Bounce>();
		B.DraggingTUIO = true;
		// 更新物体位置
		var transformGesture = GetComponent<TransformGesture>();
		Vector3 screenPosition = new Vector3(
			transformGesture.ScreenPosition.x,
			transformGesture.ScreenPosition.y,
			zCoordinate);

		transform.position = Camera.main.ScreenToWorldPoint(screenPosition) + Offset;
	}
	void Update()
    {
        
    }
}
*/