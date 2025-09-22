using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dots_Manager : Base_Script  // 总控代码
{
	static public bool MOVING = false;
	static public bool RETRY = false;
	static public bool SHOWNUM = false;
	static public bool SHOWDOTS = true;
	static public bool SHOWAXIS = false;
	static public bool INPUTMODE = false;

	[SerializeField] private bool moving, retry, shownum, showdots, showaxis;  // 用于Debug展示（只读）
	[SerializeField] private ulong pointIDmax,edgeIDmax,triIDmax;  // 用于Debug展示（只读）
	private void DebugShow()
	{
		pointIDmax = PointIDMax;
		edgeIDmax = EdgeIDMax;
		triIDmax = TriangleIDMax;

		moving = MOVING;
		retry = RETRY;
		shownum = SHOWNUM;
		showdots = SHOWDOTS;
		showaxis = SHOWAXIS;
	}
	//   首先，我们需要delta三角剖分，三角剖分后再进一步连接【相邻三角形】的【内接圆圆心】即可形成泰森多边形的边集，最后，再由边集输出边的数字

	//  已知三角剖分需要“变更点”，变更点就需要变动线，变成新三角形，我们可能需


	public List<Point> DotsPos = new List<Point>();
	public List<Point> TMDotsPos = new List<Point>();
	public List<Edge> EdgesPos = new List<Edge>();
	public List<Triangle> Delaunaytriangles = new List<Triangle>();

#if UNITY_EDITOR
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		foreach (Triangle t in Delaunaytriangles)
		{
			Gizmos.DrawLine(new Vector3(t.A.X, t.A.Y, 0), new Vector3(t.B.X, t.B.Y, 0));
			Gizmos.DrawLine(new Vector3(t.A.X, t.A.Y, 0), new Vector3(t.C.X, t.C.Y, 0));
			Gizmos.DrawLine(new Vector3(t.B.X, t.B.Y, 0), new Vector3(t.C.X, t.C.Y, 0));
		}
		//Gizmos.color = Color.red;
		//foreach (Triangle t in Delaunaytriangles)
		//{
		//	Gizmos.DrawWireSphere(new Vector3(t.TMp.X, t.TMp.Y, 0), Dis2D(t.TMp.Pos(),t.A.Pos()));
		//}
	}
#endif
	void Start()
    {
		//WriteDots();
		//CollectEveryDots();
		//CreateEveryTMDots();


		CreateRandomDots();
		this.GetComponent<Thiessen_Polygon>().CreateDelaunay();
		
		//DrawEveryEdges();
		//CheckPolygram(); /////////////////
	}
	void Update()
	{
#if UNITY_EDITOR
		DebugShow();
#endif
		//if (RETRY==true)
		//{
		//	RETRY = false;
		//	Initialize();
		//	CreateRandomDots();
		//	this.GetComponent<Thiessen_Polygon>().CreateDelaunay();
		//	if (SHOWNUM) CheckPolygram();
		//}
		//else 
		if(MOVING||Hear_Camera.Moving ||Dot_Simple.IsDraggingDot)
		{
			if (SHOWNUM) CheckPolygram();
		}
		Dot_Simple.IsDraggingDot = false;
	}
	void Initialize()
	{
		ClearAllDots();
		ClearAllTMDots();
		ClearAllEdges();
		IDReset();

		//WriteDots();
		//foreach (Transform child in this.GetComponent<Polygram>().Canvas.transform) // 【 这里是输出数字的，等会儿再调试 】
		//{
		//	Destroy(child.gameObject);
		//}
	}
	public void ClearAllNum()// 【 这里是输出数字的，等会儿再调试 】
	{
		foreach (Transform old in Nums.transform)
		{
			Destroy(old.gameObject);
		}
	}
	public void CheckPolygram()
	{
		ClearAllNum();
		this.GetComponent<Polygram>().CheckPolygram();
	}
	[SerializeField] protected GameObject edgeFBX;
	[SerializeField] protected GameObject Edges;
	[SerializeField] protected GameObject DotFBX;
	[SerializeField] protected GameObject Dots;
	[SerializeField] protected GameObject TMDotFBX;
	[SerializeField] protected GameObject TMDots;
	[SerializeField] protected GameObject Nums;

	[SerializeField] protected GameObject BigEdge;
	[SerializeField] protected int RandomVector2Num;

	public void CreateRandomDots(int samplesBeforeRejection = 100)
	{
		float W = BigEdge.transform.localScale.x;
		float H = BigEdge.transform.localScale.y;
		float L = BigEdge.transform.position.x - W / 2f;
		float T = BigEdge.transform.position.y - H / 2f;
		float R = BigEdge.transform.position.x + W / 2f;
		float B = BigEdge.transform.position.y + H / 2f;
		List<Vector2> points = new List<Vector2>();

		//Debug.LogFormat("{0} {1} {2} {3} {4} {5}", W, H, L, T, R, B);

		//for (int i = 0; i < Dotnum; i++) points.Add(DotsPos[i]);

		if(RandomVector2Num<=0) RandomVector2Num = 3;
		// 自动计算最小距离 (基于区域面积和期望点数)
		float minDistance = Mathf.Sqrt((W * H) / ((float)RandomVector2Num * Mathf.PI)) * 1.5f;

		// 计算网格单元大小 (加速邻近点搜索)
		float cellSize = minDistance / Mathf.Sqrt(2);
		int gridWidth = (int)Mathf.Ceil(W / cellSize);
		int gridHeight = (int)Mathf.Ceil(H / cellSize);
		int?[,] grid = new int?[gridWidth, gridHeight];

		//Debug.Log($"{minDistance} {cellSize} {gridWidth} {gridHeight}");////////////

		// 初始点
		Vector2 firstVector2 = new Vector2(
			L + W * UnityEngine.Random.Range(0.3f,0.7f),
			T + H * UnityEngine.Random.Range(0.3f,0.7f));
		points.Add(firstVector2);
		grid[(int)((firstVector2.x - L) / cellSize),
			 (int)((firstVector2.y - T) / cellSize)] = 0;

		List<int> activeList = new List<int> { 0 };

		while (activeList.Count > 0 && points.Count < RandomVector2Num)
		{
			int activeIndex = UnityEngine.Random.Range(0,activeList.Count);
			Vector2 point = points[activeList[activeIndex]];
			bool found = false;

			// 在环形区域(r,2r)内生成候选点
			for (int k = 0; k < samplesBeforeRejection; k++)
			{
				// 随机角度和半径
				float angle = 2 * Mathf.PI * UnityEngine.Random.Range(0f,1f);
				float radius = minDistance * (1 + UnityEngine.Random.Range(0f,1f));

				Vector2 candidate = new Vector2(
					point.x + radius * Mathf.Cos(angle),
					point.y + radius * Mathf.Sin(angle));

				// 检查是否在区域内
				if (candidate.x < L || candidate.x >= R ||
					candidate.y < T || candidate.y >= B)
					continue;

				// 检查网格邻近单元
				int cellX = (int)((candidate.x - L) / cellSize);
				int cellY = (int)((candidate.y - T) / cellSize);

				bool valid = true;
				for (int i = Mathf.Max(0, cellX - 2); i <= Mathf.Min(gridWidth - 1, cellX + 2) && valid; i++)
				{
					for (int j = Mathf.Max(0, cellY - 2); j <= Mathf.Min(gridHeight - 1, cellY + 2) && valid; j++)
					{
						if (grid[i, j].HasValue)
						{
							Vector2 neighbor = points[grid[i, j].Value];
							if (Dis2D(candidate, neighbor) < minDistance)
							{
								valid = false;
							}
						}
					}
				}

				if (valid)
				{
					points.Add(candidate);
					grid[cellX, cellY] = points.Count - 1;
					activeList.Add(points.Count - 1);
					found = true;
					break;
				}
			}

			if (!found)
			{
				activeList.RemoveAt(activeIndex);
			}
		}
		

		//for (int i = 0; i < Dotnum; i++) points.Remove(DotsPos[i]);
		foreach (Vector2 pos in points)
		{
			CreateNewDot(pos);
		}
	}






	//void WriteDots()  // 旧的绑点函数
	//{
	//	int id = 0;
	//	foreach (Transform dot in Dots.transform)
	//	{
	//		if (dot.gameObject.activeInHierarchy == false) continue;



	//		if (dot.GetComponent<Dot_Simple>() == null)
	//		{
	//			Debug.LogWarning("a dot does not have script !");
	//			continue;
	//		}
	//		DotsPos[id] = V3to2(dot.transform.position);
	//		dot.GetComponent<Dot_Simple>().ID = id;
	//		id++;
	//	}
	//	Dotnum = id;
	//}
	//public void DrawEveryEdges()  // 重绘方法再考虑考虑
	//{
	//	foreach (Edge e in EdgesPos)
	//	{
	//		CreateEdge(EdgesPos[i].pos1, EdgesPos[i].pos2);
	//	}
	//}
	public void CollectEveryDots()
	{
		foreach (Point p in DotsPos)
		{
			foreach (Point p2 in DotsPos)
			{
				if (p2.ID > p.ID)
					CreateNewEdge(p, p2);
			}
		}
	}
	public void CreateEveryTMDots()
	{
		foreach (Triangle t in Delaunaytriangles)
		{
			CreateNewTMDot(t);
		}
	}



	public Point GetSimplePoint(Vector2 pos)
	{
		foreach (Point p in DotsPos)
		{
			if (Mathf.Approximately(Dis2D(p.Pos(), pos), 0))
			{
				return p;
			}
		}
		return new Point(0, 0);
	}
	public Point GetTMPoint(Vector2 pos)
	{
		foreach (Point p in TMDotsPos)
		{
			if (Mathf.Approximately(Dis2D(p.Pos(), pos), 0))
			{
				return p;
			}
		}
		return new Point(0, 0);
	}

	public void MovePoint(Point p)
	{
		this.GetComponent<Thiessen_Polygon>().DeletePoint(p, true);
		p.ResetPos();
		Point newPoint = this.GetComponent<Thiessen_Polygon>().AddPoint(p.Pos(), true);
		newPoint.FBX = p.FBX;
		p.FBX.GetComponent<Dot_Simple>().myPoint = newPoint;

		Debug.Log(p.FBX.GetComponent<Dot_Simple>().myPoint.ID);
		Debug.Log(newPoint.ID);
	}

	//******************** ------------  删点和加点的代码 ------------ ********************//
	public void DeleteDot(Point p)
	{
		p.DeleteFBX();

		//p = GetSimplePoint(p.Pos());
		DotsPos.Remove(p);
	}
	public List<Point> DeleteEdgeHasDot(Point p)
	{
		List<Point> other = new List<Point>();
		// 从最后一个元素开始，遍历到第一个元素（索引0）
		for (int i = EdgesPos.Count - 1; i >= 0; i--)
		{
			Edge e = EdgesPos[i];
			// 检查当前边是否包含点 p
			if (EdgesPos[i].Contains(p))
			{
				// 安全地移除当前元素
				other.Add(e.OtherPoint(p));
				DeleteEdge(e);
			}
		}
		return other;
	}
	public void DeleteTMDot(Point p)
	{
		p.DeleteFBX();
		TMDotsPos.Remove(p);
	}
	public void DeleteDot(GameObject g)
	{
		Point p = g.GetComponent<Dot_Simple>().myPoint;
		DotsPos.Remove(p);
		Destroy(g);
	}
	public void DeleteEdge(Edge p)
	{
		//Debug.Log("delete!");
		p.DeleteFBX();
		EdgesPos.Remove(p);
	}
	//void DeleteEdge(int ID) // 另一种删法还没有想好
	//{

	//	Point p = g.GetComponent<Dot_Simple>().myPoint;
	//	DotsPos.Remove(p);
	//	Destroy(g);
	//}
	void ClearAllDots()
	{
		foreach (Point child in DotsPos)
		{
			child.DeleteFBX();
		}
		DotsPos.Clear();
	}
	void ClearAllTMDots()
	{
		foreach (Point child in TMDotsPos)
		{
			child.DeleteFBX();
		}
		TMDotsPos.Clear();
	}
	void ClearAllEdges()
	{
		foreach (Edge child in EdgesPos)
		{
			child.DeleteFBX();
		}
		EdgesPos.Clear();
	}
	public void CreateNewEdge(Point P1,Point P2)
	{
		Edge newEdge = new Edge(P1, P2);

		//Debug.Log("NewEdge " + P1.Pos()+" "+P2.Pos());

		GameObject newedgeTrans = Instantiate(edgeFBX) as GameObject;
		newEdge.FBX = newedgeTrans;   // 绑线的FBX

		//Debug.Log(newedgeTrans.name);

		newedgeTrans.transform.parent = Edges.transform;
		newedgeTrans.GetComponent<LineRenderer>().SetPosition(0, D2to3(P1.Pos()));
		newedgeTrans.GetComponent<LineRenderer>().SetPosition(1, D2to3(P2.Pos()));
		EdgesPos.Add(newEdge);
	}
	public Point CreateNewDot(Vector2 a)
	{
		Point newDot = new Point(a);

		//Debug.Log("NewDot " + a);

		GameObject newDotTrans = Instantiate(DotFBX) as GameObject;
		newDot.FBX = newDotTrans;   // 绑点的FBX
																	//newDotTrans.GetComponent<Dot_Simple>().ID = newDot.ID; // 绑FBX的点ID
		newDotTrans.GetComponent<Dot_Simple>().myPoint = newDot; // 绑FBX的点
		newDotTrans.transform.parent = Dots.transform;
		newDotTrans.transform.position = D2to3(a);

		DotsPos.Add(newDot);
		return newDot;
	}
	public void CreateNewTMDot(Triangle t)
	{
		float D = 2 * (t.A.X * (t.B.Y - t.C.Y) + t.B.X * (t.C.Y - t.A.Y) + t.C.X * (t.A.Y - t.B.Y));

		if (Mathf.Approximately(D,0)) return; // 三点共线

		float ASq = t.A.X * t.A.X + t.A.Y * t.A.Y;
		float BSq = t.B.X * t.B.X + t.B.Y * t.B.Y;
		float CSq = t.C.X * t.C.X + t.C.Y * t.C.Y;

		float UX = (ASq * (t.B.Y - t.C.Y) + BSq * (t.C.Y - t.A.Y) + CSq * (t.A.Y - t.B.Y)) / D;
		float UY = (ASq * (t.C.X - t.B.X) + BSq * (t.A.X - t.C.X) + CSq * (t.B.X - t.A.X)) / D;

		Vector2 a = new Vector2(UX, UY);

		Point newDot = new Point(a);

		//Debug.Log("NewTMDot " + a);

		GameObject newDotTrans = Instantiate(TMDotFBX) as GameObject;
		newDot.FBX = newDotTrans;   // 绑点的FBX
		t.TMp = newDot; // 绑三角形的中心点

		newDotTrans.GetComponent<Dot_Simple>().myPoint = newDot; // 绑FBX的点
		newDotTrans.transform.parent = TMDots.transform;
		newDotTrans.transform.position = D2to3(a);
		TMDotsPos.Add(newDot);
	}
}
