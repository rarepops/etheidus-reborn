using UnityEngine;
using System.Collections;

public class RandomRays : MonoBehaviour
{
	public TurretManager turret;


	void Update ()
	{
		//GetComponent<Light>().range = turret.range;
		//GetComponent<Light>().spotAngle = turret.spreadAngle;
		if (turret.debugDraw)
		{
			for (int i = 0; i < 200; i++)
			{
				Vector3 target;
				//if (turret.advancedTargeting)
				//{
				//	target = RandomV3Concentrated(GetComponent<Light>());

				//}
				//else
				//{
				//	target = RandomV3Uniform(GetComponent<Light>());
				//}
				//Debug.DrawLine(target, target + Vector3.forward * -0.01f, Color.red, 0.5f);
			}
		}
	}

	public Vector3 GetV3 ()
	{
		//if (turret.advancedTargeting)
		//{
		//	return RandomV3Concentrated(GetComponent<Light>());
		//}
		return RandomV3Uniform(GetComponent<Light>());
	}

	Vector3 RandomV3Uniform (Light spot)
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
		float angle = Random.value * Mathf.PI * 2.0f;
		float radius = Random.value;
		return new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
	}
}