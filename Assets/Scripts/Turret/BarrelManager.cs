using UnityEngine;
using System.Collections;

public class BarrelManager : MonoBehaviour
{
	public bool fireAllBarrels;
	public float fireRate;
	[Range(1, 20)]
	public int bulletCount;
	public TurretTargeting tt;
	public Barrel[] barrels;
	int barrelCount;
	int barrelIterator;

	void Start ()
	{
		barrelCount = transform.childCount;
		barrels = new Barrel[barrelCount];
		for (int i = 0; i < barrelCount; i++)
		{
			barrels[i] = transform.GetChild(i).GetComponent<Barrel>();
		}
		StartCoroutine(Fire());
	}

	IEnumerator Fire ()
	{
		while (true)
		{
			if (tt.fire)
			{
				if (fireAllBarrels)
				{
					FireAllBarrels();
				}
				else
				{
					StartCoroutine(GetNextBarrel().FireVolley(bulletCount));
				}
			}

			if (fireAllBarrels)
			{
				yield return new WaitForSeconds(60 / fireRate / barrelCount);
			}
			{
				yield return new WaitForSeconds(60 / fireRate);
			}
		}
	}

	void FireAllBarrels ()
	{
		for (int i = 0; i < barrelCount; i++)
		{
			StartCoroutine(barrels[i].FireVolley(bulletCount));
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
