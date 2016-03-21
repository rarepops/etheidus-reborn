using UnityEngine;
using System.Collections;

public class PlaneRotation : MonoBehaviour
{
	void Update ()
	{
		transform.Rotate(new Vector3(0f, 1f, 0f) * Time.deltaTime);
	}
}
