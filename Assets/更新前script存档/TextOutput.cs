using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TextOutput : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
		string S = this.GetComponent<TextMesh>().text;
		if (S.Length == 1) Num = S[0] - '0';
		else if (S[0] == '1') Num = 10 + S[1] - '0';
		else Num = 20;

			if (Num <= 15) this.transform.localScale *= 0.95f+ 0.05f*((float)Num-9f);
			this.GetComponent<TextMesh>().color = Color.Lerp(color[0], color[20], Mathf.Min(1f,Num/10f));//color[min(20,Num)]
        
		//if(Dots_Manager.MOVING==false)
		//{
			this.transform.localScale *= 0.6f+ 0.03f*Mathf.Sin(2 * Mathf.PI * (Time.time+0.1f*id) / 6f);
		//}

    }
	public Color[] color = new Color[30];
	public int Num=0;
	public int id;
    // Update is called once per frame
    void Update()
    {
	}
	int min(int a,int b)
	{
		return (a > b) ? b : a;
	}
}
