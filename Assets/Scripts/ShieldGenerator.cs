using UnityEngine;
using System.Collections;

public class ShieldGenerator : MonoBehaviour
{
	public ShipSystemsManager ssm;
	public float maxCapacity;
	[SerializeField()]
	private float currentCapacity;

	public float restartTimer;
	public float unitsPerSecond;
	[SerializeField()]
	private bool isRestarting = false;
	[SerializeField()]
	private bool isUpdating = false;
	[SerializeField()]
	private bool isDisabled = false;
	[SerializeField()]
	private bool isRechargeDisabled = false; //TODO
	[SerializeField()]
	private bool isImmune = false; //TODO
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
			if (isUpdating && (!isRestarting || !isDisabled))
			{
				restartTimed = RestartAfterSeconds();
				StartCoroutine(restartTimed);
			}
		}
		if (currentCapacity != 0 && isDisabled)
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
		if (isDisabled || isRestarting || isRechargeDisabled)
		{
			return;
		}
		if (currentCapacity < maxCapacity)
		{
			float unitsPerCycle = unitsPerSecond / ssm.cyclesPerSecond;
			if (isRechargeDisabled)
			{
				unitsPerCycle = 0;
			}
			AddUnits(unitsPerCycle);
		}
		isUpdating = true;
	}

	void RestartImmediate ()
	{
		StopAddUnitCycle();
		StartAddUnitCycle();
	}

	IEnumerator RestartAfterSeconds ()
	{
		isRestarting = true;
		StopAddUnitCycle();
		yield return new WaitForSeconds(restartTimer);
		if (!isDisabled)
		{
			StartAddUnitCycle();
		}
		isRestarting = false;
	}

	IEnumerator DisableSeconds (float timeDisable)
	{
		isDisabled = true;
		StopAddUnitCycle();
		float savedCapacity = currentCapacity;
		currentCapacity = 0;
		yield return new WaitForSeconds(timeDisable);
		AddUnits(savedCapacity);
		StartAddUnitCycle();
		isDisabled = false;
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
			currentCapacity = 0;
		}
	}

	void StartAddUnitCycle ()
	{
		if (!isUpdating)
		{
			isUpdating = true;
		}
	}

	void StopAddUnitCycle ()
	{
		if (isUpdating)
		{
			isUpdating = false;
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

	public bool IsUpdating ()
	{
		return isUpdating;
	}

	public bool IsRestarting ()
	{
		return isRestarting;
	}

	public bool IsDisabled ()
	{
		return isDisabled;
	}

	//TESTING METHODS

	public void AddBattery ()
	{
		float power = 200f;
		if (currentCapacity < maxCapacity && !isDisabled)
		{
			if (isRestarting)
			{
				isRestarting = false;
				StopCoroutine(restartTimed);
				RestartImmediate();
			}
			AddUnits(power);
		}
	}

	public void DisableFor4Seconds ()
	{
		if (isDisabled)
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
