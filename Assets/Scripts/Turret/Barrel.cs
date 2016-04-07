using UnityEngine;
using System.Collections;

public class Barrel : MonoBehaviour
{
	public RandomRays rr;
	public TurretSystemsManager turret;


	void Start ()
	{
		rr = transform.GetChild(0).GetComponent<RandomRays>();
		rr.turret = turret;
	}

	void OnDisable ()
	{
		StopAllCoroutines();
	}

	public IEnumerator FireVolley (int bulletCount)
	{
		int actualBulletCount = 0;
		for (int i = 1; i <= 3; i++)
		{
			yield return new WaitForEndOfFrame();
			for (int j = 1; j <= Random.Range(bulletCount / 4, bulletCount / 3 + 1); j++)
			{
				FireProjectile();
				++actualBulletCount;
			}
		}
		bulletCount -= actualBulletCount;
		yield return new WaitForEndOfFrame();
		for (int i = 1; i <= bulletCount; i++)
		{
			FireProjectile();
			++actualBulletCount;
		}
	}

	void FireProjectile ()
	{
		GameObject tmp = (GameObject) Instantiate(turret.projectile, transform.position, transform.rotation);
		tmp.GetComponent<Projectile>().SetAfterFire(turret.force, turret.target.transform,rr.GetV3(),transform.root.gameObject);
	}
}
