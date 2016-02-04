using UnityEngine;
using System.Collections;

public class ShieldGenerator : SubSystem
{
	public float maxCapacity;
	[SerializeField()]
	private float currentCapacity;

	public float restartTimer;
	public float unitsPerSecond;
	public float powerDrain;
	private IEnumerator restartTimed;

	void Start ()
	{
		restartTimed = RestartAfterSeconds();
		currentCapacity = 0;
	}

	void Update ()
	{
		if (currentCapacity < 0)
		{
			currentCapacity = 0;
			if (IsUpdating() && (!IsRestarting() || !IsDisabled()))
			{
				restartTimed = RestartAfterSeconds();
				StartCoroutine(restartTimed);
			}
		}
		if (currentCapacity != 0 && IsDisabled())
		{
			currentCapacity = 0;
		}
	}

	void OnEnable ()
	{
		StartAddUnitCycle();
	}

	void OnDisable ()
	{
		StopAddUnitCycle();
	}

	public void AddUnitCycle ()
	{
		if (IsDisabled() || IsRestarting() || IsRechargeDisabled())
		{
			return;
		}
		if (currentCapacity < maxCapacity)
		{
			float unitsPerCycle = unitsPerSecond / ssm.cyclesPerSecond;
			if (IsRechargeDisabled())
			{
				unitsPerCycle = 0;
			}
			AddUnits(unitsPerCycle);
		}
		SetUpdating(true);
	}

	void RestartImmediate ()
	{
		StopAddUnitCycle();
		StartAddUnitCycle();
	}

	IEnumerator RestartAfterSeconds ()
	{
		SetRestarting(true);
		StopAddUnitCycle();
		yield return new WaitForSeconds(restartTimer);
		if (!IsDisabled())
		{
			StartAddUnitCycle();
		}
		SetRestarting(false);
	}

	IEnumerator DisableSeconds (float timeDisable)
	{
		SetDisabled(true);
		StopAddUnitCycle();
		float savedCapacity = currentCapacity;
		currentCapacity = 0;
		yield return new WaitForSeconds(timeDisable);
		AddUnits(savedCapacity);
		StartAddUnitCycle();
		SetDisabled(false);
	}
	
	public void AddUnits (float units)
	{
		currentCapacity += units;
		if (currentCapacity > maxCapacity)
		{
			currentCapacity = maxCapacity;
		}
	}

	public void RemoveUnits (float units)
	{
		if (HasCapacity(units))
		{
			currentCapacity -= units;
		}
		else
		{
			currentCapacity = -1;
		}
	}

	void StartAddUnitCycle ()
	{
		if (!IsUpdating())
		{
			SetUpdating(true);
		}
	}

	void StopAddUnitCycle ()
	{
		if (IsUpdating())
		{
			SetUpdating(false);
		}
	}
	
	public bool HasCapacity (float units)
	{
		if (currentCapacity - units > 0)
		{
			return true;
		}
		return false;
	}

	public float Level ()
	{
		return currentCapacity;
	}

	public float Percentage ()
	{
		return currentCapacity / maxCapacity;
	}


	//TESTING METHODS

	public void AddBattery ()
	{
		float power = 200f;
		if (currentCapacity < maxCapacity && !IsDisabled())
		{
			if (IsRestarting())
			{
				SetRestarting(false);
				StopCoroutine(restartTimed);
				RestartImmediate();
			}
			AddUnits(power);
		}
	}

	public void DisableFor4Seconds ()
	{
		if (IsDisabled())
		{
			//return false;
		}
		else
		{
			StartCoroutine(DisableSeconds(4));
		}
		//return true;
	}
}
