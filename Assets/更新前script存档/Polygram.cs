using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class Polygram : Base_Script  // 由泰森多边形的边集搜索出每一个多边形的边数，并进行输出
{
	public Dots_Manager DOT;
	public GameObject TextFBX;
	public GameObject Canvas;
	int ID;
	List<bool> used = new List<bool>();
	public void CheckPolygram()
	{
		ID = 0;
		lines = new List<Line>();
		used = new List<bool>();
		foreach (Edge e in DOT.EdgesPos)
		{
			lines.Add(new Line(e.P1.Pos(), e.P2.Pos(), ID++));
			used.Add(false);
		}
		DoubleLine();
		for(int i=0;i<lines.Count;i++)
		{
			if (!used[i]) SearchHole(0, lines[i].Pos1, lines[i].id, lines[i].Pos1);
		}

	}
	void ResultOutPut(int EdgeNum,Vector2 Pos)  //输出到屏幕
	{
		GameObject text = Instantiate(TextFBX);
		text.GetComponent<TextMesh>().text = EdgeNum.ToString();
		text.transform.parent=Canvas.transform;
		text.transform.position = Dots_Manager.D2to3(Pos);
		text.GetComponent<TextOutput>().id = ID++;
	}
	void SearchHole(int EdgeNum, Vector2 PosSum, int LastlineID, Vector2 StartPoint)  // 搜索
	{
		used[LastlineID] = true;

		//Debug.Log($"{EdgeNum} {PosSum} {LastlineID} {StartPoint} "); ////

		float minAngle = 2f;
		int maxLineID = 0;
		for (int i = 0; i < lines.Count; i++)
		{
			if (i == LastlineID) continue;
			if (used[i] == true) continue;
			Line l = lines[i];
			if (l.Pos1 == lines[LastlineID].Pos2) //起点相同，寻找夹角大于等于0的点，并用最大的继续
			{
				float left = IsLeft(lines[LastlineID], l);
				float small = IsSmall(lines[LastlineID], l);
				if (Mathf.Approximately(left, 0) && small < 0) //刚好反向，不继续
				{
					continue;
				}
				else if (left <= 0 || Mathf.Approximately(left, 0))
				{
					if (small < minAngle)
					{
						maxLineID = l.id;
						minAngle = small;
					}
				}
			}
		}
		if (minAngle <= 1f)
		{
			if (StartPoint == lines[maxLineID].Pos2 && EdgeNum>0)
			{
				used[maxLineID] = true;
				EdgeNum += 2;
				ResultOutPut(EdgeNum, (PosSum + lines[maxLineID].Pos1) / EdgeNum);
				//Debug.Log($"%%%%%%%%%%%%%%%%%%%%Find: {EdgeNum}  ---> mid {(PosSum+ lines[maxLineID].Pos1) / EdgeNum}");
				return;
			}
			else SearchHole(EdgeNum + 1, PosSum + lines[maxLineID].Pos1, maxLineID, StartPoint);
		}
	}
	
	void DoubleLine() //复制双向图
	{
		int n = lines.Count;
		for(int i = 0; i < n; i++)
		{
			lines.Add(new Line(lines[i].Pos2, lines[i].Pos1,i+n));
			used.Add(false);
		}
	}
	float IsLeft(Line a, Line b) //夹角,当大于等于0的时候可以继续
	{
		Vector2 A = a.Pos2 - a.Pos1;
		Vector2 B = b.Pos2 - b.Pos1;
		return Cross(A, B);
	}
	float IsSmall(Line a, Line b) //夹角,越小越好
	{
		Vector2 A = a.Pos2 - a.Pos1;
		Vector2 B = b.Pos2 - b.Pos1;
		return Vector2.Dot(A.normalized, B.normalized);
	}
	float Cross(Vector2 a,Vector2 b)
	{
		return a.x * b.y - a.y * b.x;
	}
	public struct Line
	{
		public Line(Vector2 p1, Vector2 p2,int Id)
		{
			Pos1 = p1;
			Pos2 = p2;
			id = Id;
			used = false;
		}
		public Vector2 Pos1, Pos2;
		public int id;
		public bool used;
	}
	public List<Line> lines = new List<Line>();

}