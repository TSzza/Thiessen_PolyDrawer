using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorController : MonoBehaviour
{
	public float OriZ;
	void Start()
	{
		OriZ = this.transform.position.z;
	}

    // Update is called once per frame
    void Update()
    {
        this.transform.position = V3zero(Camera.main.ScreenToWorldPoint(Input.mousePosition));
    }
	Vector3 V3zero(Vector3 a)
	{
		return new Vector3(a.x, a.y, OriZ);
	}
}
