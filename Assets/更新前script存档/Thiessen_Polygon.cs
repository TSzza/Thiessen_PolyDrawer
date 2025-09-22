using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.Mathematics;
using UnityEngine;
using static Base_Script;

public class Thiessen_Polygon : Base_Script  // 由点集生成delaunay剖分，再进一步连接相邻三角形的内接圆形成泰森多边形的边集
{
	public Dots_Manager DOT;
	//DelaunayTriangulation delaunay;
	protected List<Point> DelaunayPoints = new List<Point>();

	public void CreateDelaunay()
	{
		//Debug.Log("Start Create"); //

		foreach (Point p in DOT.DotsPos)
		{
			DelaunayPoints.Add(p);
		}
		Debug.Log("DelaunayPoints Num: " + DelaunayPoints.Count.ToString()); //

		// 执行Delaunay三角剖分
		DOT.Delaunaytriangles = NewTriangulate(DelaunayPoints);  // 完完全全的重头构建

		// 输出结果
		//Debug.Log($"Generated {DOT.Delaunaytriangles.Count} Delaunay triangles:"); //

		foreach (Triangle triangle in DOT.Delaunaytriangles)
		{
			DOT.CreateNewTMDot(triangle);
			// 中心黄点

			foreach (Triangle triangle2 in DOT.Delaunaytriangles)
			{
				if (triangle2.ID >= triangle.ID) continue;
				Edge[] e = triangle.GetEdges();
				if (triangle2.HasEdge(e[0]) || triangle2.HasEdge(e[1]) || triangle2.HasEdge(e[2]) )
				{
					//Debug.Log($"{triangle.ID} {triangle2.ID}");//


					DOT.CreateNewEdge(triangle.TMp, triangle2.TMp);
				}
			}
			// 边
		}

	}


	public GameObject superTri;
	Triangle superTriangle;
	List<Triangle> triangulation = new List<Triangle>();
	Point STria, STrib, STric;
	Triangle AddSuperTri()
	{
		int i = 0;
		foreach (Transform child in superTri.transform)
		{
			if (i == 0) STria = new Point(V3to2(child.transform.position));
			if (i == 1) STrib = new Point(V3to2(child.transform.position));
			if (i == 2) STric = new Point(V3to2(child.transform.position));
			i++;
		}
		superTriangle = new Triangle(STria, STrib, STric);
		return superTriangle;
	}
	public Point AddPoint(Vector2 a,bool Moving = false)
	{
		Point point;
		if(!Moving)
			point = DOT.CreateNewDot(a);
		else
		{
			point = new Point(a);
			DOT.DotsPos.Add(point);
		}

		if (superTriangle.IsPointInTriangle(point))  // 不超边界才能加点
		{
			DelaunayPoints.Add(point);

			//Debug.Log("AddMove:" + point.ID.ToString());

			// 查找包含当前点的所有三角形（坏三角形）
			List<Triangle> badTriangles = new List<Triangle>();
			foreach (Triangle triangle in DOT.Delaunaytriangles)  // 检测每一个点是否在每一个三角形外接圆内，如果是这样，则标记此三角形为烂三角形，需要删除形成空洞
			{
				if (triangle.IsPointInCircumcircle(point))
				{
					badTriangles.Add(triangle);
				}
			}

			// 查找多边形边界
			List<Edge> polygon = new List<Edge>();
			foreach (Triangle triangle in badTriangles)
			{
				Edge[] edges = triangle.GetEdges();
				foreach (Edge edge in edges) // 对于一个坏三角形，找到它的每一个边，并检测是否被共用，不被共用就是空洞的边
				{
					bool shared = false;
					foreach (Triangle other in badTriangles)
					{
						if (triangle == other) continue;

						if (other.HasEdge(edge))
						{
							shared = true;
							break;
						}
					}

					if (!shared)
					{
						polygon.Add(edge);
					}
				}
			}
			// 从三角剖分中移除坏三角形
			foreach (Triangle triangle in badTriangles)
			{
				//Debug.Log("Yes");
				DOT.DeleteEdgeHasDot(triangle.TMp);
				DOT.DeleteTMDot(triangle.TMp);
				DOT.Delaunaytriangles.Remove(triangle);
			}

			// 用新点与多边形边界创建新三角形
			foreach (Edge edge in polygon)
			{
				Triangle newTriangle = new Triangle(edge.P1, edge.P2, point);
				DOT.Delaunaytriangles.Add(newTriangle);
					
				DOT.CreateNewTMDot(newTriangle);

				foreach (Triangle triangle in DOT.Delaunaytriangles)
				{
					// 中心黄点
						if (triangle.ID >= newTriangle.ID) continue;
						Edge[] e = newTriangle.GetEdges();
						if (triangle.HasEdge(e[0]) || triangle.HasEdge(e[1]) || triangle.HasEdge(e[2]))
						{
							//Debug.Log($"{newTriangle.ID} {triangle.ID}");//


						DOT.CreateNewEdge(triangle.TMp, newTriangle.TMp);
					}
					// 边
				}
			}
		}
		return point;
	}

	public bool DelaunayPointsHAS(Point point)
	{
		foreach(Point p in DelaunayPoints)
		{
			if (Equals(point, p)) return true;
		}
		return false;
	}
	public void DeletePoint(Point pointToRemove,bool Moving=false)
	{
		Vector2 pos = pointToRemove.Pos();
		if (!Moving)
			DOT.DeleteDot(pointToRemove);
			//Debug.Log("DeleteMoveFirst:" + pointToRemove.ID.ToString());
			//// 0. 边界检查：确保点存在且不是超级三角形的顶点
			//if (Moving)
			//{
			//Debug.Log("DeleteMoveFirst:" + pointToRemove.ID.ToString());
			pointToRemove = DOT.GetSimplePoint(pos);
		//	Debug.Log("DeleteMove:" + pointToRemove.ID.ToString());
		//}
		if (!DelaunayPointsHAS(pointToRemove) || superTriangle.Contains(pointToRemove))
		{
			Debug.LogWarning("Can not find point!");
			return;
		}

		// 1. 查找包含目标点的所有三角形（即它的“星形三角形”）
		List<Triangle> starTriangles = new List<Triangle>();
		foreach (Triangle triangle in DOT.Delaunaytriangles)
		{
			if (triangle.Contains(pointToRemove))
			{
				//Debug.Log("Found Star");
				starTriangles.Add(triangle);
			}
		}

		// 2. 从三角网中移除这些星形三角形
		foreach (Triangle tri in starTriangles)
		{
			DOT.DeleteEdgeHasDot(tri.TMp);
			DOT.DeleteTMDot(tri.TMp);
			DOT.Delaunaytriangles.Remove(tri);
		}

		// 3. 查找空洞的多边形边界（由所有自然邻居点按顺序连接而成）
		//    这个边界由所有不包含 pointToRemove 的边组成

		List<Point> neighborPoints = new List<Point>(); // 收集邻居点
		List<Point> neighborneighborPoints = new List<Point>(); // 收集邻居邻居点

		foreach (Triangle triangle in starTriangles)
		{
			foreach (Edge edge in triangle.GetEdges())
			{
				// 关键：只关心那些不连接被删除点的边
				if (!edge.Contains(pointToRemove))
				{
					if(!neighborPoints.Contains(edge.P1)) neighborPoints.Add(edge.P1);
					if (!neighborPoints.Contains(edge.P2)) neighborPoints.Add(edge.P2);
				}
			}
		}
		//Debug.Log("neibor num: " + neighborPoints.Count.ToString());

		foreach (Triangle triangle in DOT.Delaunaytriangles)//检测所有邻居点的邻居点
		{
			foreach (Point nei in neighborPoints)
			{
				// 关键：只关心那些不连接被删除点的边
				if (!triangle.Contains(pointToRemove) && triangle.Contains(nei))
				{
					if (!neighborneighborPoints.Contains(triangle.A)) neighborneighborPoints.Add(triangle.A);
					if (!neighborneighborPoints.Contains(triangle.B)) neighborneighborPoints.Add(triangle.B);
					if (!neighborneighborPoints.Contains(triangle.C)) neighborneighborPoints.Add(triangle.C);
				}
			}
		}


		//foreach (Point p in neighborPoints)
		//{
		//	Debug.Log(p.Pos());
		//}

		//Debug.Log("Countfirst " + DOT.Delaunaytriangles.Count);

		// 5. 对排序后的凸多边形进行 Delaunay 三角剖分
		List<Triangle> newTriangles = NewTriangulate(neighborPoints,true);

		//Debug.Log("newTrinum: " + newTriangles.Count.ToString());

		//[进行一次验算]//
		// 从最后一个元素开始，遍历到第一个元素（索引0）
		for (int i = newTriangles.Count - 1; i >= 0; i--)
		{
			Triangle newTriangle = newTriangles[i];
			foreach (Point point in neighborneighborPoints)//DOT.DotsPos)//
			{
				if (Equals(point,pointToRemove)) continue;
				if (newTriangle.Contains(point)) continue;
				if (newTriangle.IsPointInCircumcircle(point))
				{
					Debug.Log("InValid! " + point.Pos().ToString());
					newTriangles.Remove(newTriangle);
					break;
				}
			}
		}


		DOT.Delaunaytriangles.AddRange(newTriangles);

		//Debug.Log("Count "+DOT.Delaunaytriangles.Count);

		// 6. 将新生成的三角形加入三角网
		// 用新点与多边形边界创建新三角形
		foreach (Triangle newTriangle in newTriangles)
		{
			DOT.CreateNewTMDot(newTriangle);

			foreach (Triangle triangle in DOT.Delaunaytriangles)
			{
				// 中心黄点
				if (triangle.ID >= newTriangle.ID) continue;
				Edge[] e = newTriangle.GetEdges();
				if (triangle.HasEdge(e[0]) || triangle.HasEdge(e[1]) || triangle.HasEdge(e[2]))
				{
					//Debug.Log($"{newTriangle.ID} {triangle.ID}");//


					DOT.CreateNewEdge(triangle.TMp, newTriangle.TMp);
				}
				// 边
			}
		}


		// 7. 从点集中移除该点
		DelaunayPoints.Remove(pointToRemove);
		if(Moving)
		{
			DOT.DotsPos.Remove(pointToRemove);
		}
	}



	public List<Triangle> NewTriangulate(List<Point> points, bool DelSuper = false)
	{
		//if (points.Count < 3)
		//{
		//	Debug.LogError("At least 3 points are required for triangulation");
		//	return null;
		//}

		// 创建超级三角形，包含所有点
		superTriangle = AddSuperTri();
		triangulation = new List<Triangle> { superTriangle };  // 这里归零了所有点，直接重新算

		// 逐点添加
		foreach (Point point in points)
		{
			// 查找包含当前点的所有三角形（坏三角形）
			List<Triangle> badTriangles = new List<Triangle>();
			foreach (Triangle triangle in triangulation)  // 检测每一个点是否在每一个三角形外接圆内，如果是这样，则标记此三角形为烂三角形，需要删除形成空洞
			{
				if (triangle.IsPointInCircumcircle(point))
				{
					badTriangles.Add(triangle);
				}
			}

			// 查找多边形边界
			List<Edge> polygon = new List<Edge>();
			foreach (Triangle triangle in badTriangles)
			{
				Edge[] edges = triangle.GetEdges();
				foreach (Edge edge in edges) // 对于一个坏三角形，找到它的每一个边，并检测是否被共用，不被共用就是空洞的边
				{
					bool shared = false;
					foreach (Triangle other in badTriangles)
					{
						if (triangle == other) continue;

						if (other.HasEdge(edge))
						{
							shared = true;
							break;
						}
					}

					if (!shared)
					{
						polygon.Add(edge);
					}
				}
			}

			// 从三角剖分中移除坏三角形
			foreach (Triangle triangle in badTriangles)
			{
				triangulation.Remove(triangle);
			}

			// 用新点与多边形边界创建新三角形
			foreach (Edge edge in polygon)
			{
				Triangle newTriangle = new Triangle(edge.P1, edge.P2, point);
				triangulation.Add(newTriangle);
			}
		}

		//// 移除与超级三角形顶点相关的三角形
		if (DelSuper)
		{
			triangulation.RemoveAll(t =>
				Equals(t.A, superTriangle.A) || Equals(t.A, superTriangle.B) || Equals(t.A, superTriangle.C) ||
				Equals(t.B, superTriangle.A) || Equals(t.B, superTriangle.B) || Equals(t.B, superTriangle.C) ||
				Equals(t.C, superTriangle.A) || Equals(t.C, superTriangle.B) || Equals(t.C, superTriangle.C));
		}

		return triangulation;
	}

	private Triangle CreateSuperTriangle(List<Point> points)
	{
		// 计算包含所有点的矩形边界
		float minX = float.MaxValue, minY = float.MaxValue;
		float maxX = float.MinValue, maxY = float.MinValue;

		foreach (Point p in points)
		{
			minX = Math.Min(minX, p.X);
			minY = Math.Min(minY, p.Y);
			maxX = Math.Max(maxX, p.X);
			maxY = Math.Max(maxY, p.Y);
		}

		// 创建足够大的超级三角形
		float dx = maxX - minX;
		float dy = maxY - minY;
		float deltaMax = Math.Max(dx, dy);
		float midX = (minX + maxX) / 2;
		float midY = (minY + maxY) / 2;

		Point p1 = new Point(midX - 20 * deltaMax, midY - deltaMax);
		Point p2 = new Point(midX, midY + 20 * deltaMax);
		Point p3 = new Point(midX + 20 * deltaMax, midY - deltaMax);

		return new Triangle(p1, p2, p3);
	}
}