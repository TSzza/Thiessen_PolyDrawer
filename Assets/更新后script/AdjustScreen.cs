using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdjustScreen : MonoBehaviour
{
	//public Vector3 Offset;
	public Vector2 ViewPos;
	public float ScaleNum;
	public bool savePos;
	public bool CanMove;
	public float OriZ;
#if UNITY_EDITOR
	public void OnValidate()
	{
		if (savePos)
		{
			savePos = false;

			ViewPos = Camera.main.WorldToScreenPoint(this.transform.position);

			//if (AnchorLeft)
			//{
			//	Vector3 leftup = Camera.main.ViewportToWorldPoint(new Vector3(0.01f, 0.99f, 0));
			//	Offset = this.transform.position - leftup;
			//}
			//if (AnchorRight)
			//{
			//	Vector3 rightup = Camera.main.ViewportToWorldPoint(new Vector3(0.99f, 0.99f, 0));
			//	Offset = this.transform.position - rightup;
			//}
			ScaleNum = WorldWidth() / this.transform.localScale.x;
		}
	}

#endif
	// Start is called before the first frame update
	void Start()
    {
		OriZ = this.transform.position.z;
		Adjust();
	}

    // Update is called once per frame
    void LateUpdate()
    {
		if (Hear_Camera.Moving)
		{
			Adjust();
		}
    }
	public void Adjust()
	{
		if(!CanMove) this.transform.position = V3zero(Camera.main.ScreenToWorldPoint(ViewPos));
		//if (AnchorLeft)
		//{
		//	Vector3 leftup = Camera.main.ViewportToWorldPoint(new Vector3(0.01f, 0.99f, 0));
		//	this.transform.position = Offset + leftup;
		//}
		//if (AnchorRight)
		//{
		//	Vector3 rightup = Camera.main.ViewportToWorldPoint(new Vector3(0.99f, 0.99f, 0));
		//	this.transform.position = Offset + rightup;
		//}


		//Debug.Log(WorldWidth());
		//Debug.Log(this.transform.localScale.x);

		this.transform.localScale *= (WorldWidth() / ScaleNum) / this.transform.localScale.x;
	}
	Vector3 V3zero(Vector3 a)
	{
		return new Vector3(a.x, a.y, OriZ);
	}
	float WorldWidth()
	{
		return Vector3.Magnitude(Camera.main.ViewportToWorldPoint(new Vector3(0.05f, 0.1f, 0))
								- Camera.main.ViewportToWorldPoint(new Vector3(0.55f, 0.1f, 0))
								)*2;
	}
}
