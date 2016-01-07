using UnityEngine;
using System.Collections;

[ExecuteInEditMode]
public class RandomRays : MonoBehaviour
{
	public float range;
	[Range(1, 179)]
	public float angle;
	public bool advancedTargeting;

	void Update ()
	{
		GetComponent<Light>().range = range;
		GetComponent<Light>().spotAngle = angle;
		for (int i = 0; i < 100; i++)
		{
			Vector3 target;
			if (advancedTargeting)
			{
				target = RandomV3Concentrated(GetComponent<Light>());

			}
			else
			{
				target = RandomV3(GetComponent<Light>());
			}
			Debug.DrawLine(target, target + Vector3.forward * -0.01f, Color.red, 0.5f);
		}
	}

	public Vector3 GetV3 ()
	{
		if (advancedTargeting)
		{
			return RandomV3Concentrated(GetComponent<Light>());
		}
		return RandomV3(GetComponent<Light>());
	}

	Vector3 RandomV3 (Light spot)
	{
		float radius = Mathf.Tan(Mathf.Deg2Rad * spot.spotAngle / 2) * spot.range;
		Vector2 circle = Random.insideUnitCircle * radius;
		Vector3 target = spot.transform.position + spot.transform.forward * spot.range + spot.transform.rotation * new Vector3(circle.x, circle.y);
		return target;
	}

	Vector3 RandomV3Concentrated (Light spot)
	{
		float radius = Mathf.Tan(Mathf.Deg2Rad * spot.spotAngle / 2) * spot.range;
		Vector2 circle = nonUniformInsideUnitCircle() * radius;
		Vector3 target = spot.transform.position + spot.transform.forward * spot.range + spot.transform.rotation * new Vector3(circle.x, circle.y);
		return target;
	}

	Vector2 nonUniformInsideUnitCircle ()
	{
		float angle = Random.value * Mathf.PI * 2f;
		float radius = Random.value;
		return new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
	}
}