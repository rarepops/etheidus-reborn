using UnityEngine;
using System.Collections;

public class Barrel : MonoBehaviour
{
	public RandomRays RR;
	public BarrelManager BM;


	void Awake ()
	{
		RR = transform.GetChild(0).GetComponent<RandomRays>();
		RR.barrel = this;
	}

	void OnDisable ()
	{
		StopAllCoroutines();
	}

	public IEnumerator FireVolley (int bulletCount)
	{
		int actualBulletCount = 0;
		for(int i = 1; i <= 3; i++)
		{
			yield return new WaitForEndOfFrame();
			for(int j = 1; j <= Random.Range(bulletCount / 4, bulletCount / 3 + 1); j++)
			{
				FireProjectile();
				++actualBulletCount;
			}
		}
		bulletCount -= actualBulletCount;
		yield return new WaitForEndOfFrame();
		for(int i = 1; i <= bulletCount; i++)
		{
			FireProjectile();
			++actualBulletCount;
		}
	}

	void FireProjectile ()
	{
		GameObject tmp = (GameObject) Instantiate(BM.TM.projectile, transform.position, transform.localRotation);
		tmp.GetComponent<Projectile>().SetAfterFire(BM.TM.force,BM.TM.target.transform,RR.GetV3(),transform.root.gameObject);
	}
}
