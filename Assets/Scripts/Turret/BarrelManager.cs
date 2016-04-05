using UnityEngine;
using System.Collections;

public class BarrelManager : MonoBehaviour
{
	public Barrel[] barrels;
	public TurretSystemManager turret;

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
			barrels[i].turret = this.turret;
		}
	}

	void OnEnable ()
	{
		StartCoroutine(Fire());
	}

	void OnDisable ()
	{
		StopAllCoroutines();
	}

	IEnumerator Fire ()
	{
		while (true)
		{
			if (turret.fire)
			{
				if (turret.fireAllBarrels)
				{
					if (turret.sm.pp.HasCapacity(turret.calculatedEnergyRequired))
					{
						turret.sm.pp.RemoveUnits(turret.calculatedEnergyRequired);
						FireAllBarrels();
					}
				}
				else
				{
					if (turret.sm.pp.HasCapacity(turret.calculatedEnergyRequired))
					{
						turret.sm.pp.RemoveUnits(turret.calculatedEnergyRequired / barrelCount);
					StartCoroutine(GetNextBarrel().FireVolley(turret.bulletCount));
					}
				}
				
				float computeFireRate = 60 / (turret.fireRate - Random.Range(0, turret.fireRate * turret.fireRateErrorPercent / 100f));
				if (turret.fireAllBarrels)
				{
					for (int i = 1; i <= barrelCount - 1; i++)
					{
						float tmpCFR = 60 / (turret.fireRate - Random.Range(0, turret.fireRate * turret.fireRateErrorPercent / 100f));
						if (tmpCFR > computeFireRate)
						{
							computeFireRate = tmpCFR;
						}
					}
					yield return new WaitForSeconds(computeFireRate * barrelCount);
				}
				else
				{
					yield return new WaitForSeconds(computeFireRate);
				}
			}
			yield return new WaitForEndOfFrame();
			turret.tt.FetchTargets();
			turret.tt.ComputeClosestTarget();
		}
	}

	void FireAllBarrels ()
	{
		for (int i = 0; i < barrelCount; i++)
		{
			StartCoroutine(barrels[i].FireVolley(turret.bulletCount));
		}
	}

	Barrel GetNextBarrel ()
	{
		Barrel nextBarrel = barrels[barrelIterator];
		++barrelIterator;
		barrelIterator %= barrelCount;

		return nextBarrel;
	}
}
