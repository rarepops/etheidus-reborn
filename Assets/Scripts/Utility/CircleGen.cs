using UnityEngine;
using System.Collections;

[AddComponentMenu("Transform/CircleGen",3)]
public class CircleGen : MonoBehaviour
{
	public float theta;
	public float thetas;
	[Range(-90, 90)]
	public float phi;
	public float phis;
	public float r;
	public float distance;
	public GameObject oX, oY, oZ;
	public bool disableX, disableY, disableZ;
	Vector3 tmpX, tmpY, tmpZ;
	GameObject X, Y, Z;
	float localX, localY, localZ;

	void Start ()
	{
		X = (GameObject) Instantiate(oX);
		Y = (GameObject) Instantiate(oY);
		Z = (GameObject) Instantiate(oZ);
		X.transform.parent = transform;
		Y.transform.parent = transform;
		Z.transform.parent = transform;
	}

	void Update ()
	{
		localX = transform.position.x;
		localY = transform.position.y;
		localZ = transform.position.z;

		if (!disableX)
		{
			X.GetComponent<TrailRenderer>().time = 1;
			X.GetComponent<MeshRenderer>().enabled = true;

			tmpX.y = localY + r * Mathf.Cos(theta * Mathf.PI / 180);
			tmpX.z = localZ + r * Mathf.Sin(theta * Mathf.PI / 180) * Mathf.Cos(phi * Mathf.PI / 180);
			tmpX.x = localX + distance + r * Mathf.Sin(theta * Mathf.PI / 180) * Mathf.Sin(phi * Mathf.PI / 180);
		}
		else
		{
			X.GetComponent<TrailRenderer>().time = 0;
			X.GetComponent<MeshRenderer>().enabled = false;
		}

		if (!disableY)
		{
			Y.GetComponent<TrailRenderer>().time = 1;
			Y.GetComponent<MeshRenderer>().enabled = true;
			tmpY.x = localX + r * Mathf.Cos(theta * Mathf.PI / 180);
			tmpY.z = localZ + r * Mathf.Sin(theta * Mathf.PI / 180);
			tmpY.y = localY + distance;
		}
		else
		{
			Y.GetComponent<TrailRenderer>().time = 0;
			Y.GetComponent<MeshRenderer>().enabled = false;
		}

		if (!disableZ)
		{
			Z.GetComponent<TrailRenderer>().time = 1;
			Z.GetComponent<MeshRenderer>().enabled = true;
			tmpZ.x = localX + r * Mathf.Cos(theta * Mathf.PI / 180);
			tmpZ.y = localY + r * Mathf.Sin(theta * Mathf.PI / 180);
			tmpZ.z = localZ + distance;
		}
		else
		{
			Z.GetComponent<TrailRenderer>().time = 0;
			Z.GetComponent<MeshRenderer>().enabled = false;
		}
		theta += thetas * Time.deltaTime;
		phi += phis * Time.deltaTime;
		theta %= 360;
		phi %= 360;

		X.transform.position = tmpX;
		Y.transform.position = tmpY;
		Z.transform.position = tmpZ;
	}
}
