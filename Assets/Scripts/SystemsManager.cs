using UnityEngine;
using System.Collections;

public class SystemsManager : MonoBehaviour
{
	public PowerPlant pp;
	public ShieldGenerator sg;
	public Hull hull;
	public Radar radar;
	public HardpointManager hm;
	public Signature signature;
	[Range(1, 30)]
	public int cyclesPerSecond;

	private bool isUpdating;
	private IEnumerator updateCycle;

	void Awake ()
	{
		updateCycle = UpdateCycle();
		pp.sm = this;
		sg.sm = this;
		hull.sm = this;
		hm.sm = this;
		if (radar != null)
		{
			radar.sm = this;
		}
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
