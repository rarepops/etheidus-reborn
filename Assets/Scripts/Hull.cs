using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Hull : SubSystem
{
	public float maxCapacity;
	public float armor;
	[SerializeField()]
	private float currentCapacity;
	
	public float unitsPerSecond;
	private IEnumerator update;

	void Update ()
	{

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
		if (currentCapacity < maxCapacity)
		{
			float unitsPerCycle = unitsPerSecond / sm.cyclesPerSecond;
			AddUnits(unitsPerCycle);
		}
		SetUpdating(true);
	}

	public void AddUnits (float units)
	{
		currentCapacity += units;
		if (currentCapacity > maxCapacity)
		{
			currentCapacity = maxCapacity;
		}
	}

	public void AddUnits (float units, float xi)
	{
		float calculatedUnits = units * (xi / armor);
		AddUnits(calculatedUnits);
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

	public void RemoveUnits (float units,float xi)
	{
		if (HasCapacity(units))
		{
			float calculatedUnits = units * (xi / armor);
			currentCapacity -= calculatedUnits;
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
}
