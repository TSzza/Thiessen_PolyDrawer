using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawAxis : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
	{
	}

	public bool On = false;

    // Update is called once per frame
    void Update()
	{
		if (Dots_Manager.SHOWAXIS == true && On == false) // 打开一瞬间显示
		{
			On = true;
			DrawMyAxis();
		}
		if (Dots_Manager.SHOWAXIS == false && On == true) // 关闭一瞬间清除
		{
			On = false;
			ClearAxis();
		}
		if (Hear_Camera.Moving&&On) // 移动时刷新
		{
			DrawMyAxis();
		}
	}
	public GameObject Axisline;
	public GameObject AxisLines;
	public Color MainAxis;
	public Color BigAxis;
	public void ClearAxis()
	{
		foreach(Transform old in AxisLines.transform)
		{
			Destroy(old.gameObject);
		}
	}
	public void DrawMyAxis()
	{
		ClearAxis();

		Vector3 leftdown = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
		Vector3 rightup = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));

		int smallGap = 1, bigGap = 5;


		int w = Mathf.RoundToInt(rightup.x) - Mathf.RoundToInt(leftdown.x);
		int a = 1;
		while (a*3 < w) a *= 5;
		if (a >= 25)
		{
			smallGap = a / 25;
			bigGap = a / 5;
		}

		for (int i = Mathf.RoundToInt(leftdown.x); i <= Mathf.RoundToInt(rightup.x); i++)
		{
			if (i % smallGap != 0) continue;
			GameObject newline = Instantiate(Axisline) as GameObject;
			newline.transform.parent = AxisLines.transform;
			newline.GetComponent<LineRenderer>().SetPosition(0, new Vector3((float)i, leftdown.y, 0));
			newline.GetComponent<LineRenderer>().SetPosition(1, new Vector3((float)i, rightup.y, 0));
			newline.GetComponent<LineRenderer>().startWidth *= smallGap;
			if (i % bigGap == 0)
			{
				newline.GetComponent<LineRenderer>().startWidth *= 1.5f;
				Gradient old = newline.GetComponent<LineRenderer>().colorGradient;
				newline.GetComponent<LineRenderer>().colorGradient = CreateGradientWithNewAlpha(old, BigAxis);
			}
			if (i == 0)
			{
				newline.GetComponent<LineRenderer>().startWidth *= 1.5f;
				Gradient old = newline.GetComponent<LineRenderer>().colorGradient;
				newline.GetComponent<LineRenderer>().colorGradient = CreateGradientWithNewAlpha(old, MainAxis);
			}
		}

		for (int i = Mathf.RoundToInt(leftdown.y); i <= Mathf.RoundToInt(rightup.y); i++)
		{
			if (i % smallGap != 0) continue;
			GameObject newline = Instantiate(Axisline) as GameObject;
			newline.transform.parent = AxisLines.transform;
			newline.GetComponent<LineRenderer>().SetPosition(0, new Vector3( leftdown.x, (float)i,0));
			newline.GetComponent<LineRenderer>().SetPosition(1, new Vector3(rightup.x,(float)i,  0));
			newline.GetComponent<LineRenderer>().startWidth *= smallGap;
			if (i % bigGap == 0)
			{
				newline.GetComponent<LineRenderer>().startWidth *= 1.5f;
				Gradient old = newline.GetComponent<LineRenderer>().colorGradient;
				newline.GetComponent<LineRenderer>().colorGradient = CreateGradientWithNewAlpha(old, BigAxis);
			}
			if (i == 0)
			{
				newline.GetComponent<LineRenderer>().startWidth *= 1.5f;
				Gradient old = newline.GetComponent<LineRenderer>().colorGradient;
				newline.GetComponent<LineRenderer>().colorGradient = CreateGradientWithNewAlpha(old, MainAxis);
			}
		}
	}
	public Gradient CreateGradientWithNewAlpha(Gradient originalGradient, Color c)
	{
		Gradient newGradient = new Gradient();

		// 获取原始的颜色键和alpha键
		GradientColorKey[] colorKeys = originalGradient.colorKeys;
		GradientAlphaKey[] alphaKeys = originalGradient.alphaKeys;

		// 创建新的alpha键，所有值都设置为指定的alpha
		GradientAlphaKey[] newAlphaKeys = new GradientAlphaKey[alphaKeys.Length];
		for (int i = 0; i < alphaKeys.Length; i++)
		{
			newAlphaKeys[i] = new GradientAlphaKey(c.a, alphaKeys[i].time);
		}

		GradientColorKey[] newColorKeys = new GradientColorKey[colorKeys.Length];
		for (int i = 0; i < colorKeys.Length; i++)
		{
			newColorKeys[i] = new GradientColorKey(c, colorKeys[i].time);
		}

		// 设置新的gradient
		newGradient.SetKeys(newColorKeys, newAlphaKeys);

		return newGradient;
	}
}
