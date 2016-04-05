using UnityEngine;
using System.Collections.Generic;

public class TurretSystemManager : MonoBehaviour
{
	public GameObject target;
	public SystemsManager sm;
	[Space(10)]
	public GameObject projectile;
	public GameObject gun;

	[Space(10)]
	public bool fire;
	public bool fireAllBarrels;
	[Range(15f, 3000f)]
	public float fireRate;
	[Range(0, 50)]
	public float fireRateErrorPercent;
	[Range(1, 24)]
	public int bulletCount;
	public float baseEnergyRequired;
	public float calculatedEnergyRequired;

	[Space(10)]
	public float degreesPerSecond;
	public float gunDegreesPerSecond;
	public float maxGunAngle;
	[Range(1, 180)]
	public float maxTurretAngle;

	[Space(10)]
	[Range(1, 179)]
	public float spreadAngle;
	public float baseForce;
	public float force;
	public bool advancedTargeting;
	public bool debugDraw;

	[Space(10)]
	public TurretRotation tr;
	public TurretTargeting tt;
	public BarrelManager bm;

	public float projectileLifetime
	{
		get
		{
			if (projectile != null)
			{
				return projectile.GetComponent<Projectile>().lifetime;
			}
			return 0;
		}
	}

	public float range
	{
		get
		{
			return projectileLifetime * force;
		}
	}

	void Awake ()
	{
		calculatedEnergyRequired = baseEnergyRequired;
		tr.turret = this;
		tt.turret = this;
		bm.turret = this;
		force = baseForce;
	}
}
