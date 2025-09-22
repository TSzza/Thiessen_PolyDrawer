using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquareEdgeBehavior : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
		//OriPos = adjustObject.transform.localPosition;
    }
	//private Vector3 OriPos;
	public GameObject adjustObject;
    // Update is called once per frame
    void Update()
	{
		if (Vector3.Magnitude(this.transform.position) >= 1e6f) return;


		// 将视口坐标转换为世界坐标的射线
		Vector3 leftdown = Camera.main.ViewportToWorldPoint(new Vector3(0.0f, 0.0f, 0));
		Vector3 rightup = Camera.main.ViewportToWorldPoint(new Vector3(1f, 1f, 0));


		float Ax = Mathf.Clamp(adjustObject.transform.position.x, leftdown.x +adjustObject.transform.localScale.x *adjustObject.transform.parent.localScale.x * 0.5f,
																rightup.x -adjustObject.transform.localScale.x *adjustObject.transform.parent.localScale.x * 0.5f);
		float Ay = Mathf.Clamp(adjustObject.transform.position.y, leftdown.y +adjustObject.transform.localScale.y *adjustObject.transform.parent.localScale.y * 0.5f,
																rightup.y -adjustObject.transform.localScale.y *adjustObject.transform.parent.localScale.y * 0.5f);

		this.transform.position = new Vector3(Ax, Ay, 0);

		//if (EdgePoint(0).x < leftdown.x) adjustObject.transform.position = new Vector3(leftdown.x - EdgePoint(0).x, 0, 0);
		//else if (EdgePoint(3).x > rightup.x) adjustObject.transform.position = new Vector3(rightup.x - EdgePoint(3).x, 0, 0);
		//else adjustObject.transform.localPosition = new Vector3( OriPos.x,adjustObject.transform.localPosition.y, 0);

		//if (EdgePoint(0).y < leftdown.y) adjustObject.transform.position = new Vector3(0, leftdown.y - EdgePoint(0).y, 0);
		//else if (EdgePoint(3).y > rightup.y) adjustObject.transform.position = new Vector3(0,rightup.y - EdgePoint(3).y, 0);
		//else adjustObject.transform.localPosition = new Vector3(adjustObject.transform.localPosition.x,OriPos.y,0);
	}
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(EdgePoint(0), 1f);
		Gizmos.DrawWireSphere(EdgePoint(1), 1f);
		Gizmos.DrawWireSphere(EdgePoint(2), 1f);
		Gizmos.DrawWireSphere(EdgePoint(3), 1f);
	}
	public Vector3 EdgePoint(int a) // 0,1,2,3
	{
		int b = (a % 2) * 2 - 1, c = (a / 2) * 2 - 1;
		float Sx =adjustObject.transform.localScale.x *adjustObject.transform.parent.localScale.x * 0.5f;
		float Sy =adjustObject.transform.localScale.y *adjustObject.transform.parent.localScale.y * 0.5f;

		return adjustObject.transform.position + new Vector3(b * Sx, c * Sy, 0);
	}
}
