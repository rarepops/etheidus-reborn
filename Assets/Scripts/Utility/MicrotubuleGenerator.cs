using UnityEngine;
using System.Collections;


public class MicrotubuleGenerator : MonoBehaviour
{
	public float distance;
	public float step;
	public float angleStep;
	public int number;
	[Range(1, 3)]
	public int tubeNumber;
	public bool refresh;
	public GameObject alphaTubulin;
	public GameObject betaTubulin;

	public bool debugView;

	private float angle;
	private GameObject parent;

	void Start ()
	{
		for (int i = 0; i < tubeNumber * 2; i++)
		{
			float startingAngle = (180f / tubeNumber) * i;
			if (i % 2 == 0)
			{
				GenerateTube(alphaTubulin, startingAngle);
			}
			else
			{
				GenerateTube(betaTubulin, startingAngle);
			}
		}
	}

	void GenerateTube (GameObject obj, float angle)
	{
		GameObject tmpG;
		this.angle = angle;
		Vector3 tmpV = new Vector3();
		for (int i = 0; i < number; i++)
		{
			tmpV.x = transform.position.x + i * step;
			tmpV.y = transform.position.y + distance * Mathf.Sin(this.angle * Mathf.PI / 180);
			tmpV.z = transform.position.z + distance * Mathf.Cos(this.angle * Mathf.PI / 180);
			tmpG = (GameObject) Instantiate(obj, tmpV, Quaternion.identity);
			tmpG.transform.parent = transform;
			this.angle += angleStep;
			this.angle %= 360;
		}
	}

	void GenerateTube (float angle, Color color)
	{
		Vector3 tmpV = new Vector3();
		this.angle = angle;
		for (int i = 0; i < number; i++)
		{
			tmpV.x = transform.position.x + i * step;
			tmpV.y = transform.position.y + distance * Mathf.Sin(this.angle * Mathf.PI / 180);
			tmpV.z = transform.position.z + distance * Mathf.Cos(this.angle * Mathf.PI / 180);
			Gizmos.color = color;
			Gizmos.DrawWireSphere(tmpV, distance / 2);
			this.angle += angleStep;
			this.angle %= 360;
		}
	}

	void OnDrawGizmosSelected ()
	{
		if (debugView)
		{
			for (int i = 0; i < tubeNumber * 2; i++)
			{
				float startingAngle = (180f / tubeNumber) * i;
				if (i % 2 == 0)
				{
					GenerateTube(startingAngle, new Color(0.5f, 0f, 1f));
				}
				else
				{
					GenerateTube(startingAngle, new Color(0f, 0.8f, 0f));
				}
			}
		}
	}
}
