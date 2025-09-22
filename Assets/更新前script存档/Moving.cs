using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moving : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
		OriPos = this.transform.position;
		LastStartTime = Time.time;
	}
	public Vector2 OriPos,Turn,Speed;
	public AnimationCurve curve;
	public float MaxTime = 1f;
	public float MaxRange = 4f;
	float LastStartTime;
	float Back = 1f;
	public float SpeedMulty = 0.6f;
	// Update is called once per frame
	void LateUpdate()
    {
		if(!this.GetComponent<Bounce>())
		{
			Debug.LogError(name);
		}////////////////////
		if (this.GetComponent<Bounce>() && this.GetComponent<Bounce>().IsChoosing == false && Dots_Manager.MOVING == true)
		{
			float Speed = curve.Evaluate(((Time.time - LastStartTime)) / MaxTime);
			transform.position += Dots_Manager.D2to3(Turn) * Speed * Back * SpeedMulty;

			if (Dots_Manager.Dis2D(OriPos, this.transform.position) >= MaxRange) Back = -0.5f;

			if (Time.time - LastStartTime >= MaxTime) ChangeTurn();
		}

	}
	void ChangeTurn()
	{
		Turn = Random.insideUnitCircle;
		LastStartTime = Time.time;
		Back = 1f;
		MaxTime = UnityEngine.Random.Range(2f, 4f);
	}
}
