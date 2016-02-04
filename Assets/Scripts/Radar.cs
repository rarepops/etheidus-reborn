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
		scanCycle = ScanCycle();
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
