using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleLine : MonoBehaviour
{
	public Transform pointA;
	public Transform pointB;
	private Vector3 lastA,lastB;

	private LineRenderer lineRenderer;

	void Start()
	{
		this.transform.position = Vector3.zero;
		lineRenderer = gameObject.GetComponent<LineRenderer>();
		lineRenderer.positionCount = 4;
	}

	void Update()
	{
		// 实时更新线条位置
		if (pointA != null && pointB != null && pointA.position != lastA && pointB.position != lastB)
		{
			if (pointA.position != lastA)
			{
				lastA = pointA.position;
				lineRenderer.SetPosition(0, pointA.position);
				lineRenderer.SetPosition(1, pointA.position);
			}
			if (pointB.position != lastB)
			{
				lastB = pointB.position;
				lineRenderer.SetPosition(2, pointB.position);
				lineRenderer.SetPosition(3, pointB.position);
			}
		}
	}
}
