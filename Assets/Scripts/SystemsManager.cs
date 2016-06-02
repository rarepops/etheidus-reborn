using UnityEngine;
using System.Collections;

public class SystemsManager : MonoBehaviour, IDamageable
{
	public PowerPlant pp;
	public ShieldGenerator sg;
	public Hull hull;
	public Radar radar;
	public HardpointManager hm;
	public Signature signature;
	public DamageManager dm;
	public CargoHold ch;
	[Range(1, 30)]
	public int cyclesPerSecond;

	private bool isUpdating;
	private IEnumerator updateCycle;


	void Awake ()
	{
		updateCycle = UpdateCycle();
		if (pp != null)
		{
			pp.sm = this;
		}
		if (sg != null)
		{
			sg.sm = this;
		}
		if (hull != null)
		{
			hull.sm = this;
		}
		if (hm != null)
		{
			hm.sm = this;
		}
		if (radar != null)
		{
			radar.sm = this;
		}
		if (ch != null)
		{
			ch.sm = this;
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

	public void TakeDamage (GameObject source, float amount)
	{
		Debug.Log("YES");
		if (sg != null)
		{
			if (sg.Level() != 0)
			{
				dm.MonitorDamage(source, amount);
				sg.RemoveUnits(amount);
				return;
			}
		}
		//dm.MonitorDamage(source, amount);
		//hull.RemoveUnits(amount);
	}

	IEnumerator UpdateCycle ()
	{
		while (true)
		{
			//pp.AddUnitCycle();
			if (sg != null)
			{
				sg.AddUnitCycle();
			}
			//hull.AddUnitCycle();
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
