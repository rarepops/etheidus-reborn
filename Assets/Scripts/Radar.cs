using UnityEngine;
using System.Collections;

public class Radar : SubSystem
{
	public float shortRange;
	public float longRange;
	public float cargoRange;

	public Scanner sr;
	public Scanner lr;
	[Range(0.2f, 6)]
	public float cyclesPerSecond;
	IEnumerator scanCycle;

	void Awake ()
	{
		sr = transform.GetChild(0).GetComponent<Scanner>();
		sr.sphereCollider.radius = shortRange;
		sr.gameObject.layer = 8;
		sr.sphereCollider.isTrigger = true;
		sr.radar = this;

		lr = transform.GetChild(1).GetComponent<Scanner>();
		lr.sphereCollider.radius = longRange;
		lr.gameObject.layer = 8;
		lr.sphereCollider.isTrigger = true;
		lr.radar = this;

		scanCycle = ScanCycle();
	}

	void Start ()
	{
		sm.radar = this;
	}

	IEnumerator ScanCycle ()
	{
		while (true)
		{
			SetUpdating(true);
			yield return new WaitForSeconds(1f / cyclesPerSecond);
		}
	}

	void OnEnable ()
	{
		StartUpdateCycle();
	}

	void OnDisable ()
	{
		StopUpdateCycle();
	}

	void StartUpdateCycle ()
	{
		if (!IsUpdating())
		{
			SetUpdating(true);
			StartCoroutine(scanCycle);
		}
	}

	void StopUpdateCycle ()
	{
		if (IsUpdating())
		{
			SetUpdating(false);
			StopCoroutine(scanCycle);
		}
	}
}
