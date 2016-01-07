using UnityEngine;
using System.Collections;


public class SphereGen : MonoBehaviour
{
	public float theta;
	public float thetas;
	public float phi;
	public float phis;
	public float angL;
	public float r;
	public GameObject oX, oY, oZ;
	public bool disableX, disableY, disableZ;
	Vector3 tmpX, tmpY, tmpZ;
	GameObject X, Y, Z;
	float localX, localY, localZ;
	
	void Start()
	{
		X = Instantiate (oX);
		Y = Instantiate (oY);
		Z = Instantiate (oZ);
		X.transform.parent = transform;
		Y.transform.parent = transform;
		Z.transform.parent = transform;
	}
	
	void Update()
	{	
		localX = transform.position.x;
		localY = transform.position.y;
		localZ = transform.position.z;

		if (!disableX)
		{
			X.SetActive(true);
			tmpX.y = localY + r * Mathf.Cos(theta * Mathf.PI / 180) * Mathf.Sin(phi * Mathf.PI / 180);
			tmpX.z = localZ + r * Mathf.Sin(theta * Mathf.PI / 180) * Mathf.Sin(phi * Mathf.PI / 180);
			tmpX.x = localX + r * Mathf.Cos(phi * Mathf.PI / 180);
		}
		else
		{
			X.SetActive(false);
		}

		if (!disableY)
		{
			Y.SetActive(true);
			tmpY.x = localX + r * Mathf.Cos(theta * Mathf.PI / 180) * Mathf.Sin(phi * Mathf.PI / 180);
			tmpY.z = localZ + r * Mathf.Sin(theta * Mathf.PI / 180) * Mathf.Sin(phi * Mathf.PI / 180);
			tmpY.y = localY + r * Mathf.Cos(phi * Mathf.PI / 180);
		}
		else
		{
			Y.SetActive(false);
		}

		if (!disableZ)
		{
			Z.SetActive(true);
			tmpZ.x = localX + r * Mathf.Cos(theta * Mathf.PI / 180) * Mathf.Sin(phi * Mathf.PI / 180);
			tmpZ.y = localY + r * Mathf.Sin(theta * Mathf.PI / 180) * Mathf.Sin(phi * Mathf.PI / 180);
			tmpZ.z = localZ + r * Mathf.Cos(phi * Mathf.PI / 180);
		}
		else
		{
			Z.SetActive(false);
		}


		phi += phis * Time.deltaTime;
		theta += thetas * Time.deltaTime;
		phi %= 360;
		theta %= 360;

		X.transform.position = tmpX;
		Y.transform.position = tmpY;
		Z.transform.position = tmpZ;
	}
}
