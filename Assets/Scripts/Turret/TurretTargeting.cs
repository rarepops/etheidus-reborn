using UnityEngine;
using System.Collections.Generic;

public class TurretTargeting : MonoBehaviour
{
	public Turret turret;
	public List<GameObject> targets = new List<GameObject>();

	private FactionManager FM;


	void Start ()
	{
		this.FM = FactionManager.FM;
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

	public void FetchTargets ()
	{
		targets.Clear();
		if (turret.sm.radar != null)
		{
			foreach (Collider col in turret.sm.radar.sr.triggerList)
			{
				if (col != null)
				{
					Signature targetSignature = col.gameObject.GetComponent<Signature>();
					if (targetSignature != null)
					{
						if (turret.sm.signature != null)
						{
							float fs = 0;
							if (turret.sm.signature.isPlayer)
							{
								fs = FM.GetStanding(targetSignature.factionAI, turret.sm.signature.faction);
							}
							else
							{
								fs = FM.GetStanding(targetSignature.factionAI, turret.sm.signature.factionAI);
							}
							if (FM.FloatToStanding(fs) == FactionStanding.Hostile)
							{
								targets.Add(col.gameObject);
							}
						}
					}
				}
			}
		}
	}

	public void ComputeClosestTarget ()
	{
		if (targets.Count == 0)
		{
			turret.target = null;
			return;
		}
		float minDistance = float.MaxValue;
		GameObject tmp = null;
		foreach (GameObject col in targets)
		{
			float distance = Vector3.Distance(col.transform.position, transform.position);
			if (distance < minDistance)
			{
				minDistance = distance;
				tmp = col;
			}
		}
		if (tmp == null)
		{
			ComputeClosestTarget();
			return;
		}
		turret.target = tmp.transform.parent.gameObject;
	}
}
