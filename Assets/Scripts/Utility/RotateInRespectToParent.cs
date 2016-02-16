using UnityEngine;
using System.Collections;

public class RotateInRespectToParent : MonoBehaviour
{
	public bool rotateR = false;
	public float rpmR = 60;
	public bool rotateF = false;
	public float rpmF = 60;


	void Start ()
	{

	}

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
	}
}
