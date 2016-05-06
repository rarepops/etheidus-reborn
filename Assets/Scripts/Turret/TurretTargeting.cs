using UnityEngine;
using System.Collections.Generic;

public class TurretTargeting : MonoBehaviour
{
	public TurretManager TSM;
	public List<GameObject> targets = new List<GameObject>();

	private FactionManager FM;


	void Start ()
	{
		this.FM = FactionManager.instance;
		TSM.fire = false;
	}

	void Update ()
	{
		RaycastHit hit;
		//Ray targetRay = new Ray(transform.position, transform.forward * TSM.range);


        //if(Physics.Raycast(targetRay, out hit, TSM.range))
        //{
        //    if(hit.collider.gameObject == TSM.target && hit.collider != null)
        //    {
        //        TSM.fire = true;
        //        if(TSM.debugDraw)
        //        {
        //            Debug.DrawRay(transform.position, transform.forward * TSM.range, Color.green);
        //        }
        //    }
        //    else
        //    {
        //        TSM.fire = false;
        //        if(TSM.debugDraw)
        //        {
        //            Debug.DrawRay(transform.position, transform.forward * TSM.range, Color.grey);
        //        }
        //    }
        //}
        //else
        //{
        //    TSM.fire = false;
        //    if(TSM.debugDraw)
        //    {
        //        Debug.DrawRay(transform.position, transform.forward * TSM.range, Color.red);
        //    }
        //}
    }

	public void FetchTargets ()
	{
		targets.Clear();
		//if (TSM.sm.radar != null)
		//{
		//	foreach (Collider col in TSM.sm.radar.sr.triggerList)
		//	{
		//		if (col != null)
		//		{
		//			Signature targetSignature = col.gameObject.GetComponent<Signature>();
		//			if (targetSignature != null && TSM.sm.signature != null)
		//			{
		//				float fs = FM.GetStanding(targetSignature.faction, TSM.sm.signature.faction);

		//				if (FM.FloatToStanding(fs) == FactionStanding.Hostile)
		//				{
		//					targets.Add(col.gameObject);
		//				}
		//			}
		//		}
		//	}
		//}
	}

	public void ComputeClosestTarget ()
	{
		if (targets.Count == 0)
		{
			TSM.target = null;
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
			//ComputeClosestTarget();
			return;
		}
		TSM.target = tmp.transform.parent.gameObject;
	}
}
