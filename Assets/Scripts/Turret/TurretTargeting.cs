using UnityEngine;
using System.Collections;

public class TurretTargeting : MonoBehaviour
{
	public float range;
	public BarrelManager barrelManager;
	public bool fire;
	public GameObject projectile;
	public GameObject target;
	

	void Start ()
	{
		fire = false;
	}


	void Update ()
	{
		RaycastHit hit;
		Ray targetRay = new Ray(transform.position, transform.forward * range);

		if (Physics.Raycast(targetRay, out hit, range))
		{
			if (hit.collider.gameObject==target && hit.collider != null)
			{
				Debug.DrawRay(transform.position, transform.forward * range, Color.green);
				fire = true;
			}
			else
			{
				Debug.DrawRay(transform.position, transform.forward * range, Color.grey);
				fire = false;
			}
		}
		else
		{
			Debug.DrawRay(transform.position, transform.forward * range, Color.red);
			fire = false;
		}
	}
}
