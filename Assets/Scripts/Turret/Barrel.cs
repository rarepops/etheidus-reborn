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
		if(BM.TM.muzzle!=null)
		{
			//GameObject muzzle = (GameObject) Instantiate(BM.TM.muzzle, transform.position, transform.rotation);
			//Destroy(muzzle, 5);
		}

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

	private void FireProjectile ()
	{
		GameObject tmp = PoolingSystem.instance.InstantiatePS("Projectile",transform.position,transform.rotation);
		tmp.GetComponent<Projectile>().SetAfterFire(BM.TM.force,BM.TM.target.transform,RR.GetV3(),transform.root.gameObject);
	}
}
