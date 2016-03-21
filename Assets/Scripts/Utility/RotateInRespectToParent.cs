using UnityEngine;
using System.Collections;

public class RotateInRespectToParent : MonoBehaviour
{
	public bool rotateR = false;
	public float rpmR = 30;
	public bool rotateF = false;
	public float rpmF = 30;
	public bool rotateU = false;
	public float rpmU = 30;
	public float radius;
	public float radiusSpeed;
	

	void Update ()
	{
		if (rotateR)
		{
			transform.RotateAround(transform.parent.position, transform.parent.right, rpmR * 6 * Time.deltaTime);
		}
		if (rotateF)
		{
			transform.RotateAround(transform.parent.position, transform.parent.forward, rpmF * 6 * Time.deltaTime);
		}
		if (rotateU)
		{
			transform.RotateAround(transform.parent.position, transform.parent.up, rpmU * 6 * Time.deltaTime);
		}

		Vector3 desiredPosition = (transform.position - transform.parent.position).normalized * radius + transform.parent.position;
		transform.position = Vector3.MoveTowards(transform.position, desiredPosition, Time.deltaTime * radiusSpeed);
	}
}
