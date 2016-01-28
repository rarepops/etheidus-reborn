using UnityEngine;
using System.Collections;

[ExecuteInEditMode()]
public class LookAtTarget : MonoBehaviour
{
	public Transform target;

	void LateUpdate ()
	{
		transform.LookAt(target);
	}
}
