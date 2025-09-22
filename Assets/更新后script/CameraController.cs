using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
	public float minZoom = 0.3836f;
	public float maxZoom = 8.1761f;
	private Vector3 dragStartPosition;
	private bool isDragging = false;
	private Vector3 currentDragPosition;

	void Update()
	{
		float scroll = Input.GetAxis("Mouse ScrollWheel");
		bool movescroll = true;

		if (scroll > 0) Camera.main.orthographicSize *= 0.95f;
		else if (scroll < 0) Camera.main.orthographicSize *= 1.0526f;
		else if (Input.GetKey(KeyCode.DownArrow)) Camera.main.orthographicSize *= 0.99f;// Input.GetKey(KeyCode.S)||
		else if (Input.GetKey(KeyCode.UpArrow)) Camera.main.orthographicSize *= 1.0101f;// Input.GetKey(KeyCode.W) || 
		else movescroll = false;
		if (movescroll == true)
		{
			Hear_Camera.Moving = true;
		}


			Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize, minZoom, maxZoom);

		// 鼠标缩放



		// 检测鼠标中键按下
		if (Input.GetMouseButtonDown(1)|| Input.GetMouseButtonDown(2)) // 2代表鼠标中键
		{
			StartDrag();
		}

		// 检测鼠标中键按住状态
		if (Input.GetMouseButton(1) || Input.GetMouseButton(2)) // 中键持续按住
		{
			if (isDragging)
			{
				ContinueDrag();
			}
		}

		// 检测鼠标中键释放
		if (Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
		{
			EndDrag();
		}
	}

	void StartDrag()
	{
		isDragging = true;
		dragStartPosition = Input.mousePosition;
		currentDragPosition = dragStartPosition;
		//Debug.Log("开始中键拖动");
	}

	void ContinueDrag()
	{
		Vector3 previousPosition = currentDragPosition;
		currentDragPosition = Input.mousePosition;

		// 计算拖动距离（像素）
		Vector3 dragDelta = currentDragPosition - previousPosition;

		if (dragDelta.magnitude > 0)
		{
			//Debug.Log($"拖动中 - 偏移量: {dragDelta}");

			// 这里可以实现拖动逻辑，比如移动相机或物体
			HandleDragMovement(dragDelta);
		}
	}

	void EndDrag()
	{
		isDragging = false;
		Vector3 totalDrag = Input.mousePosition - dragStartPosition;
		//Debug.Log($"结束拖动，总偏移: {totalDrag}");
	}

	public float dragSpeed = 0.01f;
	void HandleDragMovement(Vector3 delta)
	{
		Hear_Camera.Moving = true;
		// 示例：用中键拖动移动相机
		Camera.main.transform.position -= new Vector3(delta.x, delta.y, 0) * dragSpeed;
	}





















	//// 获取鼠标滚轮输入
	//float scroll = Input.GetAxis("Mouse ScrollWheel");

	//// 如果有滚轮输入
	//if (scroll != 0f) // 普通鼠标是正负0.1
	//{

	//	Vector3 mouseMousePosition = Input.mousePosition; // 这是屏幕position


	//	mouseMousePosition.z = 0;
	//	mouseMousePosition.x = Mathf.Clamp(mouseMousePosition.x, 0.1f, Screen.width - 0.1f);
	//	mouseMousePosition.y = Mathf.Clamp(mouseMousePosition.y, 0.1f, Screen.height - 0.1f);

	//	//Vector3 MousePos = Camera.main.ScreenToWorldPoint(mouseMousePosition);
	//	//Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseMousePosition);
	//	//// 计算鼠标位置在世界坐标和视图坐标中的偏移

	//	Vector3 worldPointBeforeZoom = Camera.main.ScreenToWorldPoint(mouseMousePosition);




	//	// 计算缩放因子：滚轮向上放大，向下缩小
	//	float zoomFactor = 1.0f + (scroll * zoomSpeed);

	//	// 应用缩放（这里以相机缩放为例）
	//	Camera.main.orthographicSize = Mathf.Clamp(
	//		Camera.main.orthographicSize * zoomFactor,
	//		minZoom,
	//		maxZoom
	//	);
	//	// 计算缩放后的鼠标位置
	//	Vector2 worldPointAfterZoom = Camera.main.ScreenToWorldPoint(mouseMousePosition);

	//	// 调整相机位置以保持鼠标指向的点不变
	//	this.transform.position += (Vector3)worldPointBeforeZoom - (Vector3)worldPointAfterZoom;
	//}

}
