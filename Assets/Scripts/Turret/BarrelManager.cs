using UnityEngine;
using System.Collections;

public class BarrelManager : MonoBehaviour
{
	public Barrel[] barrels;
	public Turret turret;

	private int barrelCount;
	private int barrelIterator;

	void Start ()
	{
		barrelCount = transform.childCount;
		barrels = new Barrel[barrelCount];
		for (int i = 0; i < barrelCount; i++)
		{
			barrels[i] = transform.GetChild(i).GetComponent<Barrel>();
			barrels[i].turret = this.turret;
		}
		StartCoroutine(Fire());
	}

	IEnumerator Fire ()
	{
		while (true)
		{
			if (turret.fire)
			{
				if (turret.fireAllBarrels)
				{
					FireAllBarrels();
				}
				else
				{
					StartCoroutine(GetNextBarrel().FireVolley(turret.bulletCount));
				}
			}
			if (turret.fireAllBarrels)
			{
				yield return new WaitForSeconds(60 / turret.fireRate * barrelCount);
			}
			else
			{
				yield return new WaitForSeconds(60 / turret.fireRate);
			}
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
