using UnityEngine;

public class BarrelManager : MonoBehaviour
{
	public Barrel[] barrels;
	public TurretManager TM;

	private int barrelCount;
	private int barrelIterator;
	private float nextShot;

	void Start ()
	{
		barrelCount = transform.childCount;
		barrels = new Barrel[barrelCount];
		for(int i = 0; i < barrelCount; i++)
		{
			barrels[i] = transform.GetChild(i).GetComponent<Barrel>();
			if(barrels[i] == null)
			{
				barrels[i] = transform.GetChild(i).GetChild(0).GetComponent<Barrel>();
			}
			barrels[i].turret = this.TM;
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

	void Update ()
	{
		//Fire();
	}

	//private void Fire ()
	//{
	//	nextShot -= Time.deltaTime;
	//	if(TM.canFire)
	//	{
	//		if(TM.fireAllBarrels)
	//		{
	//			if(TSM.weaponHardpoint.sm.pp.HasCapacity(TSM.calculatedEnergyRequired))
	//			{
	//				TSM.sm.pp.RemoveUnits(TSM.calculatedEnergyRequired);
	//				FireAllBarrels();
	//			}
	//		}
	//		else
	//		{
	//			if(TSM.sm.pp.HasCapacity(TSM.calculatedEnergyRequired))
	//			{
	//				TSM.sm.pp.RemoveUnits(TSM.calculatedEnergyRequired / barrelCount);
	//				StartCoroutine(GetNextBarrel().FireVolley(TSM.bulletCount));
	//			}
	//		}

	//		float computeFireRate = 60 / (TSM.fireRate - Random.Range(0, TSM.fireRate * TSM.fireRateErrorPercent / 100f));
	//		if(TSM.fireAllBarrels)
	//		{
	//			for(int i = 1; i <= barrelCount - 1; i++)
	//			{
	//				float tmpCFR = 60 / (TSM.fireRate - Random.Range(0, TSM.fireRate * TSM.fireRateErrorPercent / 100f));
	//				if(tmpCFR > computeFireRate)
	//				{
	//					computeFireRate = tmpCFR;
	//				}
	//			}
	//			yield return new WaitForSeconds(computeFireRate * barrelCount);
	//		}
	//		else
	//		{
	//			yield return new WaitForSeconds(computeFireRate);
	//		}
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