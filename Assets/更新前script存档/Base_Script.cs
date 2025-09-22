using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Base_Script : MonoBehaviour
{
	protected static ulong PointIDMax = 0;
	protected static ulong EdgeIDMax = 0;
	protected static ulong TriangleIDMax = 0;
	protected void IDReset()
	{
		PointIDMax = EdgeIDMax = 0;
	}

	//public Dictionary<int, Point> PointDictionary = new Dictionary<int, Point>();

	//// 通过ID获取游戏对象
	//public GameObject GetPointObject(int id)
	//{
	//	if (gameObjectDictionary.TryGetValue(id, out GameObject gameObject))
	//	{
	//		return gameObject;
	//	}

	//	Debug.LogWarning($"找不到ID为 {id} 的游戏对象");
	//	return null;
	//}
	
		//if (!gameObjectDictionary.ContainsKey(id))
		//{
		//	gameObjectDictionary.Add(id, gameObject);
		//}
//// 移除游戏对象
//public bool RemoveGameObject(int id)
//{
//	return gameObjectDictionary.Remove(id);
//}





	public struct Point
	{
		public float X { get; private set; }
		public float Y { get; private set; }
		public ulong ID { get; }
		public GameObject FBX;

		public Point(float x, float y)
		{
			X = x;
			Y = y;
			ID = PointIDMax++;
			FBX = null;
		}
		public Point(Vector2 a)
		{
			X = a.x;
			Y = a.y;
			ID = PointIDMax++;
			FBX = null;
		}
		public bool Equals(Point other)
		{
			return (ID == other.ID);
		}
		public float Distance(Point other)
		{
			float dx = X - other.X;
			float dy = Y - other.Y;
			return dx * dx + dy * dy;
		}
		public Vector2 Pos()
		{
			return new Vector2(X, Y);
		}
		public void ResetPos()
		{
			X = FBX.transform.position.x;
			Y = FBX.transform.position.y;
		}
		public void DeleteFBX()
		{
			if (FBX != null)
			{
				Destroy(FBX);
			}
		}
	}
	public struct Edge
	{
		public Point P1 { get; }
		public Point P2 { get; }
		public ulong ID;
		public GameObject FBX;

		public Edge(Point p1, Point p2)
		{
			P1 = p1;
			P2 = p2;
			ID = EdgeIDMax++;
			FBX = null;
		}
		public bool Contains(Point point)
		{
			return (Equals(P1, point) || Equals(P2, point));
		}
		public Point OtherPoint(Point point)
		{
			if (Equals(P1, point)) return P2;
			else return P1;
		}
		public bool Equals(Edge other)
		{
			return (Point.Equals(P1, other.P1) && Point.Equals(P2, other.P2) || Point.Equals(P1, other.P2) && Point.Equals(P2, other.P1));
		}
		public void DeleteFBX()
		{
			if (FBX != null)
			{
				Destroy(FBX);
			}
			else
			{
				Debug.LogWarning("FBX edge not found!");
			}
		}
	}
	public class Triangle
	{
		public ulong ID;
		public Point TMp;
		public Edge[] GetEdges()
		{
			return new Edge[]
			{
				new Edge(A, B),
				new Edge(B, C),
				new Edge(C, A)
			};
		}
		public bool Equals(Triangle other)
		{
			Edge[] otherEdges = other.GetEdges();
			return HasEdge(otherEdges[0]) && HasEdge(otherEdges[1]) && HasEdge(otherEdges[2]);
		}
		public bool Contains(Point point)
		{
			return (Equals(A, point) || Equals(B, point) || Equals(C, point));
		}
		public bool HasEdge(Edge edge)
		{
			return (Equals(A, edge.P1) && Equals(B, edge.P2)) || (Equals(B, edge.P1) && Equals(A, edge.P2)) ||
				   (Equals(B, edge.P1) && Equals(C, edge.P2)) || (Equals(C, edge.P1) && Equals(B, edge.P2)) ||
				   (Equals(C, edge.P1) && Equals(A, edge.P2)) || (Equals(A, edge.P1) && Equals(C, edge.P2));
		}
		public Point A { get; }
		public Point B { get; }
		public Point C { get; }

		public Triangle(Point a, Point b, Point c)
		{
			A = a;
			B = b;
			C = c;
			ID = TriangleIDMax++;
		}

		public bool IsPointInTriangle(Point p)
		{
			// 使用重心坐标法判断点是否在三角形内
			float d = (B.Y - C.Y) * (A.X - C.X) + (C.X - B.X) * (A.Y - C.Y);
			float u = ((B.Y - C.Y) * (p.X - C.X) + (C.X - B.X) * (p.Y - C.Y)) / d;
			float v = ((C.Y - A.Y) * (p.X - C.X) + (A.X - C.X) * (p.Y - C.Y)) / d;
			float w = 1 - u - v;

			return u >= 0 && v >= 0 && w >= 0;
		}

		public bool IsPointInCircumcircle(Point p)
		{
			// 计算点是否在三角形的外接圆内
			Point center = CalculateCircumcenter();
			float radiusSquared = center.Distance(A);
			float distanceSquared = center.Distance(p);

			return distanceSquared < radiusSquared;
		}

		public Point CalculateCircumcenter()
		{
			float D = 2 * (A.X * (B.Y - C.Y) + B.X * (C.Y - A.Y) + C.X * (A.Y - B.Y));

			float aSq = A.X * A.X + A.Y * A.Y;
			float bSq = B.X * B.X + B.Y * B.Y;
			float cSq = C.X * C.X + C.Y * C.Y;

			float Ux = (aSq * (B.Y - C.Y) + bSq * (C.Y - A.Y) + cSq * (A.Y - B.Y)) / D;
			float Uy = (aSq * (C.X - B.X) + bSq * (A.X - C.X) + cSq * (B.X - A.X)) / D;

			return new Point(Ux, Uy);
		}
	}
	static public Vector3 D2to3(Vector2 pos)
	{
		return new Vector3(pos.x, pos.y, 0);
	}
	static public Vector2 V3to2(Vector3 pos)
	{
		return new Vector2(pos.x, pos.y);
	}
	static public float Dis2D(Vector2 a, Vector2 b)
	{
		float dx = a.x - b.x;
		float dy = a.y - b.y;
		return Mathf.Sqrt(dx * dx + dy * dy);
	}
}
