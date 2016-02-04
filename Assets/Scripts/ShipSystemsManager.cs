using UnityEngine;
using System.Collections;

public class ShipSystemsManager : MonoBehaviour
{
	public PowerPlant pp;
	public ShieldGenerator sg;
	public Hull hull;
	public Radar radar;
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
