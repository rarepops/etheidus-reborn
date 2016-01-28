using UnityEngine;
using System.Collections;

public class Turret : MonoBehaviour
{
	public GameObject target;

	[Space(10)]
	public GameObject projectile;
	public GameObject gun;

	[Space(10)]
	public bool fire;
	public bool fireAllBarrels;
	[Range(15f,3000f)]
	public float fireRate;
	[Range(0,50)]
	public float fireRateErrorPercent;
	[Range(1, 24)]
	public int bulletCount;

	[Space(10)]
	public float degreesPerSecond;
	public float gunDegreesPerSecond;
	public float maxGunAngle;

	[Space(10)]
	[Range(1, 179)]
	public float spreadAngle;
	public float baseRange;
	public float baseSpeed;
	public float range;
	public float speed;
	public bool advancedTargeting;
	public bool debugDraw;

	[Space(10)]
	public TurretRotation tr;
	public TurretTargeting tt;
	public BarrelManager bm;	

	void Awake ()
	{
		InvokeRepeating("UpdateBaseProjectileValues", 0, 2);

		tr.turret = this;
		tt.turret = this;
		bm.turret = this;
	}

	void UpdateBaseProjectileValues ()
	{
		GameObject tmpO = (GameObject) Instantiate(projectile, transform.position, transform.rotation);
		baseRange = tmpO.GetComponent<Projectile>().range;
		baseSpeed = tmpO.GetComponent<Projectile>().speed;
		DestroyImmediate(tmpO);

		range = baseRange;
		speed = baseSpeed;
	}

	void Update ()
	{
		
	}
}
