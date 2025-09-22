using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

public class DotBoardBehavior : MonoBehaviour
{
	public TextMesh textmesh;
    // Start is called before the first frame update
    void Start()
    {
        
    }
	public Dot_Button dot;
	public bool state;  // 0左 1 右
	public string input;
	private bool lastInputMode;
	public float inputX=1e7f,inputY=1e7f;
    // Update is called once per frame
    void Update()
    {
		if (dot!=null)			// 跟随点运动
		{
			this.transform.position = dot.transform.position;
		}
		else
		{
			this.transform.position = new Vector3(1e6f,1e6f,1e6f);
			Dots_Manager.INPUTMODE = false;
		}

		if(Dots_Manager.INPUTMODE)  // 输入框
		{
			if(lastInputMode==false)  // 初始化
			{
				Debug.Log("RESET");
				inputX = inputY = 1e7f;
				input = "";
				state = false;
			}

			if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) input += "1";
			else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) input += "2";
			else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) input += "3";
			else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) input += "4";
			else if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5)) input += "5";
			else if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6)) input += "6";
			else if (Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.Keypad7)) input += "7";
			else if (Input.GetKeyDown(KeyCode.Alpha8) || Input.GetKeyDown(KeyCode.Keypad8)) input += "8";
			else if (Input.GetKeyDown(KeyCode.Alpha9) || Input.GetKeyDown(KeyCode.Keypad9)) input += "9";
			else if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0)) input += "0";
			else if (Input.GetKeyDown(KeyCode.Period) || Input.GetKeyDown(KeyCode.KeypadPeriod)) input += ".";
			else if (Input.GetKeyDown(KeyCode.Plus) || Input.GetKeyDown(KeyCode.KeypadPlus)) input += "+";
			else if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus)) input += "-";
			else if ((Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Delete)) && input.Length > 0) input = input.Substring(0, input.Length - 1);

			else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||Input.GetKeyDown(KeyCode.RightArrow))
			{
				if(float.TryParse(input,out float res))
				{
					if (state == false) inputX = res;
					else inputY = res;

					Debug.Log("SUCCESS!   " + res.ToString());
				}
				else
				{
					Debug.Log("FAILED!   " + inputX.ToString() + "   "+inputY.ToString());


					if (state == false) inputX = 1e7f;
					else inputY = 1e7f;
				}
				state = !state;
				if (state == false && inputX < 1e6f) input = inputX.ToString();
				else if (state == true && inputY < 1e6f) input = inputY.ToString();
				else input = "";
			}
			else if (Input.GetKeyDown(KeyCode.KeypadEnter)||Input.GetKeyDown(KeyCode.Return))  // 结束输入
			{
				EndInput();
			}
			else if (Input.GetKeyDown(KeyCode.Escape))  // 强制结束
			{
				Dots_Manager.INPUTMODE = false;
			}


			if (state == false)
			{
				textmesh.text = "Pos[  ";
				textmesh.text += input;
				if (Mathf.RoundToInt(Time.time*2f) % 2 == 0) textmesh.text += " ";
				else textmesh.text += "|";
				textmesh.text += "  ,  ";
				if (inputY < 1e6) textmesh.text += SmartRound(inputY) + " ]";
				else textmesh.text += SmartRound(this.transform.position.y) + " ]";
			}
			if (state == true)
			{
				if (inputX < 1e6) textmesh.text = "Pos[  " + SmartRound(inputX) + "  ,  ";
				else textmesh.text = "Pos[  " + SmartRound(this.transform.position.x) + "  ,  ";
				textmesh.text += input;
				if (Mathf.RoundToInt(Time.time * 2f) % 2 == 0) textmesh.text += " ";
				else textmesh.text += "|";
				textmesh.text += " ]";
			}
		}
		else
			textmesh.text = "Pos[  " + SmartRound(this.transform.position.x) + "  ,  " + SmartRound(this.transform.position.y) + " ]";


		lastInputMode = Dots_Manager.INPUTMODE;
	}
	public void EndInput()
	{
		if (float.TryParse(input, out float res))
		{
			if (state == false) inputX = res;
			else inputY = res;

			Debug.Log("SUCCESS!   " + res.ToString());
		}
		else
		{
			Debug.Log("FAILED!   " + inputX.ToString() + "   " + inputY.ToString());


			if (state == false) inputX = 1e7f;
			else inputY = 1e7f;
		}
		input = "";


		dot.transform.position = new Vector3((inputX < 1e6) ? inputX : dot.transform.position.x,
												(inputY < 1e6) ? inputY : dot.transform.position.y, dot.transform.position.z);  // 瞬移
		dot.GetComponent<Moving>().OriPos = this.transform.position;

		Dots_Manager.INPUTMODE = false;
	}
	public string SmartRound(float a)
	{
		int Ra = Mathf.RoundToInt(a * 100);
		string b = "";
		if (Ra < 0)
		{
			Ra *= -1;
			b = "-";
		}
		b += (Ra / 100).ToString() + '.';
		if (Ra / 10 == 0) b += '0';
		b += (Ra % 100).ToString();
		while (b[b.Length - 1] == '0') b = b.Substring(0, b.Length - 1);
		while (b[b.Length - 1] == '.') b = b.Substring(0, b.Length - 1);
		if (b.Length == 0 || b == "-") b = "0";
		return b;
	}
}
