using UnityEngine;
using System.Collections;

public class QuaternionTest : MonoBehaviour
{
	public Transform target;
	public Quaternion oStart;
	public float angle;

	void Start ()
	{
		oStart = transform.rotation;
	}

	void Update ()
	{
		Quaternion q = Quaternion.AngleAxis(angle, transform.up);
		transform.rotation = Quaternion.RotateTowards(transform.rotation, target.rotation*q , 35 * Time.deltaTime);

		Debug.DrawRay(transform.position, transform.forward * 5, Color.red);
	}

	void DrawGizmos ()
	{
		Gizmos.color = Color.blue;

	}
}
