using UnityEngine;
using System.Collections;

public class ShipSystemsManager : MonoBehaviour
{
	public PowerPlant pp;
	public ShieldGenerator sg;
	public Hull hull;
	[Range(1, 30)]
	public int cyclesPerSecond;

	private bool isUpdating;
	private IEnumerator updateCycle;

	void Awake ()
	{
		updateCycle = UpdateCycle();
		pp.ssm = this;
		sg.ssm = this;
		hull.ssm = this;
	}

	void OnEnable ()
	{
		StartUpdateCycle();
	}

	void OnDisable ()
	{
		StopUpdateCycle();
	}

	IEnumerator UpdateCycle ()
	{
		while (true)
		{
			pp.AddUnitCycle();
			sg.AddUnitCycle();
			hull.AddUnitCycle();
			isUpdating = true;
			yield return new WaitForSeconds(1f / cyclesPerSecond);
		}
	}

	void StartUpdateCycle ()
	{
		if (!isUpdating)
		{
			isUpdating = true;
			StartCoroutine(updateCycle);
		}
	}

	void StopUpdateCycle ()
	{
		if (isUpdating)
		{
			isUpdating = false;
			StopCoroutine(updateCycle);
		}
	}
}
