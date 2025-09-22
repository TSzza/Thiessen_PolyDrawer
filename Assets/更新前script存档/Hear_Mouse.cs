using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hear_Mouse : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
	static public Vector3 MousePos;
	static public bool Click;
	static public bool Drag;
	static public bool End;
	public bool click;
	public bool drag;
	public bool end;
	public float Dis2D(Vector3 pos)
	{
		float d = (MousePos.x - pos.x) * (MousePos.x - pos.x) + (MousePos.y - pos.y) * (MousePos.y - pos.y);
		return Mathf.Sqrt(d);
	}
	// Update is called once per frame
	void Update()
	{
		Vector3 mouseMousePosition = Input.mousePosition;
		mouseMousePosition.z = 0;
		MousePos = Camera.main.ScreenToWorldPoint(mouseMousePosition);

		if (Input.GetMouseButton(0))
		{
			End = false;
			if (Drag == false)
			{
				Click = true;
				Drag = true;
			}
			else if (Click == true)
			{
				Click = false;
				Drag = true;
			}
			else Drag = true;
		}
		if (Input.GetMouseButtonUp(0))
		{
			End = true;
			Click = false;
			Drag = false;
		}
		click = Click;
		drag = Drag;
		end = End;
	}
}
