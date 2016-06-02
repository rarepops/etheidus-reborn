using UnityEngine;

[System.Serializable()]
public class BarrelManager : MonoBehaviour
{
	public Barrel[] barrels;
	public TurretManager TM;

	private int barrelIterator;

	[SerializeField()]
	private float timeUntilFire;


	void Awake ()
	{
		TM.barrelCount = transform.childCount;
		barrels = new Barrel[TM.barrelCount];
		for(int i = 0; i < TM.barrelCount; i++)
		{
			barrels[i] = transform.GetChild(i).GetComponent<Barrel>();
			if(barrels[i] == null)
			{
				barrels[i] = transform.GetChild(i).GetChild(0).GetComponent<Barrel>();
			}
			barrels[i].BM = this;
		}
	}

	void Update ()
	{
		Fire();
	}

	private void Fire ()
	{
		timeUntilFire -= Time.deltaTime;
		timeUntilFire %= 10;
		if(TM.canFire)
		{
			if(timeUntilFire < 0)
			{
				timeUntilFire = TM.calculatedFireRate;
				//if(TM.weaponHardpoint.sm.pp.HasCapacity(TM.calculatedEnergyRequired))
				//{
				//TM.weaponHardpoint.sm.pp.RemoveUnits(TM.calculatedEnergyRequired);
				if(TM.fireAllBarrels)
				{
					for(int i = 0; i < TM.barrelCount; i++)
					{
						StartCoroutine(barrels[i].FireVolley(TM.turret.shotsPerVolley));
					}
				}
				else
				{
					StartCoroutine(GetNextBarrel().FireVolley(TM.turret.shotsPerVolley));
				}
				//}
			}
		}
	}

	private Barrel GetNextBarrel ()
	{
		Barrel nextBarrel = barrels[barrelIterator];
		++barrelIterator;
		barrelIterator %= TM.barrelCount;

		return nextBarrel;
	}
}