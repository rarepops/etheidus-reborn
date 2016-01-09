using UnityEngine;
using System.Collections;

public class TurretTargeting : MonoBehaviour
{
	public Turret turret;


	void Start ()
	{
		turret.fire = false;
	}

	void Update ()
	{
		RaycastHit hit;
		Ray targetRay = new Ray(transform.position, transform.forward * turret.range);


		if (Physics.Raycast(targetRay, out hit, turret.range))
		{
			if (hit.collider.gameObject == turret.target && hit.collider != null)
			{
				turret.fire = true;
				if (turret.debugDraw)
				{
					Debug.DrawRay(transform.position, transform.forward * turret.range, Color.green);
				}
			}
			else
			{
				turret.fire = false;
				if (turret.debugDraw)
				{
					Debug.DrawRay(transform.position, transform.forward * turret.range, Color.grey);
				}
			}
		}
		else
		{
			turret.fire = false;
			if (turret.debugDraw)
			{
				Debug.DrawRay(transform.position, transform.forward * turret.range, Color.red);
			}
		}
	}
}
