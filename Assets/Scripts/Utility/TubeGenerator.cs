using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class TubeGenerator : MonoBehaviour
{
	public float globalScale = 1;
	public float radius = 1;
	public float scale = 1;
	public float step = 1;
	[Range(-360, 360)]
	public float angleStep = 0;
	public int number = 32;
	[Range(1, 4)]
	public int tubeNumber = 1;
	[Range(1, 4)]
	public int sections = 1;
	public bool refresh = true;
	public List<GameObject> prefabs;

	public bool debugView = true;

	private float angle;

	void Update ()
	{
		if(refresh)
		{
			GenerateTube();
		}
	}

	private void GenerateTube ()
	{
		ClearChildren();
		refresh = false;
		for(int i = 0; i < tubeNumber * 2; i++)
		{
			float startingAngle = (360f / sections / tubeNumber) * i;
			if(i % 2 == 0)
			{
				GenerateSegment(prefabs[0], startingAngle);
			}
			else if(i % 2 == 1)
			{
				GenerateSegment(prefabs[1], startingAngle);
			}
			else if(i % 2 == 2)
			{
				GenerateSegment(prefabs[2], startingAngle);
			}
			else if(i % 2 == 3)
			{
				GenerateSegment(prefabs[3], startingAngle);
			}
		}
	}

	private void GenerateSegment (GameObject obj, float angle)
	{
		Vector3 normalizeVector = new Vector3(number * (step * globalScale) / 2, 0f, 0f);
		GameObject tmpG;
		this.angle = angle;
		for(int i = 0; i < number; i++)
		{
			tmpG = (GameObject) Instantiate(obj, CalculatePosition(i,angle) - normalizeVector, Quaternion.identity);
			tmpG.transform.localScale = tmpG.transform.localScale * scale * globalScale;
			tmpG.transform.parent = transform;
			this.angle += angleStep;
			this.angle %= 360;
		}
	}

	private void GenerateSegmentDebug (float angle, Color color)
	{
		Vector3 normalizeVector = new Vector3(number * (step * globalScale) / 2, 0f, 0f);
		this.angle = angle;
		for(int i = 0; i < number; i++)
		{
			Gizmos.color = color;
			Gizmos.DrawWireSphere(CalculatePosition(i, this.angle) - normalizeVector, scale * globalScale / 2);
			this.angle += angleStep;
			this.angle %= 360;
		}
	}

	private Vector3 CalculatePosition (int i, float angle)
	{
		Vector3 tmpV;
		tmpV.x = transform.position.x + i * step * globalScale;
		tmpV.y = transform.position.y + (radius * globalScale) * Mathf.Sin(this.angle * Mathf.PI / 180);
		tmpV.z = transform.position.z + (radius * globalScale) * Mathf.Cos(this.angle * Mathf.PI / 180);
		return tmpV;
	}

	private void ClearChildren ()
	{
		foreach(Transform trans in transform)
		{
			Destroy(trans.gameObject);
		}
	}

	private void OnDrawGizmosSelected ()
	{
		if(debugView)
		{
			for(int i = 0; i < tubeNumber * sections; i++)
			{
				float startingAngle = (360f / sections / tubeNumber) * i;
				if(i % sections == 0)
				{
					GenerateSegmentDebug(startingAngle, new Color(0f, 0.8f, 0f));
				}
				else if(i % sections == 1)
				{
					GenerateSegmentDebug(startingAngle, new Color(0.5f, 0f, 1f));
				}
				else if(i % sections == 2)
				{
					GenerateSegmentDebug(startingAngle, new Color(1f, 0.5f, 0f));
				}
				else if(i % sections == 3)
				{
					GenerateSegmentDebug(startingAngle, new Color(1f, 1f, 0f));
				}
			}
		}
	}
}
