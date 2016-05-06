using UnityEngine;
using System.Collections;

public class BarrelManager : MonoBehaviour
{
	public Barrel[] barrels;
	public TurretManager TSM;

	private int barrelCount;
	private int barrelIterator;

	void Start ()
	{
		barrelCount = transform.childCount;
		barrels = new Barrel[barrelCount];
		for (int i = 0; i < barrelCount; i++)
		{
			barrels[i] = transform.GetChild(i).GetComponent<Barrel>();
			if (barrels[i] == null)
			{
				barrels[i] = transform.GetChild(i).GetChild(0).GetComponent<Barrel>();
			}
			barrels[i].turret = this.TSM;
		}
	}

	void OnEnable ()
	{
		//StartCoroutine(Fire());
	}

	void OnDisable ()
	{
		StopAllCoroutines();
	}

	//IEnumerator Fire ()
	//{
	//	while (true)
	//	{
	//		if (TSM.fire)
	//		{
	//			if (TSM.fireAllBarrels)
	//			{
	//				if (TSM.weaponHardpoint.sm.pp.HasCapacity(TSM.calculatedEnergyRequired))
	//				{
	//					TSM.sm.pp.RemoveUnits(TSM.calculatedEnergyRequired);
	//					FireAllBarrels();
	//				}
	//			}
	//			else
	//			{
	//				if (TSM.sm.pp.HasCapacity(TSM.calculatedEnergyRequired))
	//				{
	//					TSM.sm.pp.RemoveUnits(TSM.calculatedEnergyRequired / barrelCount);
	//				StartCoroutine(GetNextBarrel().FireVolley(TSM.bulletCount));
	//				}
	//			}
				
	//			float computeFireRate = 60 / (TSM.fireRate - Random.Range(0, TSM.fireRate * TSM.fireRateErrorPercent / 100f));
	//			if (TSM.fireAllBarrels)
	//			{
	//				for (int i = 1; i <= barrelCount - 1; i++)
	//				{
	//					float tmpCFR = 60 / (TSM.fireRate - Random.Range(0, TSM.fireRate * TSM.fireRateErrorPercent / 100f));
	//					if (tmpCFR > computeFireRate)
	//					{
	//						computeFireRate = tmpCFR;
	//					}
	//				}
	//				yield return new WaitForSeconds(computeFireRate * barrelCount);
	//			}
	//			else
	//			{
	//				yield return new WaitForSeconds(computeFireRate);
	//			}
	//		}
	//		yield return new WaitForEndOfFrame();
	//		TSM.tt.FetchTargets();
	//		TSM.tt.ComputeClosestTarget();
	//	}
	//}

	//void FireAllBarrels ()
	//{
	//	for (int i = 0; i < barrelCount; i++)
	//	{
	//		StartCoroutine(barrels[i].FireVolley(TSM.bulletCount));
	//	}
	//}

	//Barrel GetNextBarrel ()
	//{
	//	Barrel nextBarrel = barrels[barrelIterator];
	//	++barrelIterator;
	//	barrelIterator %= barrelCount;

	//	return nextBarrel;
	//}
}
