using UnityEngine;
using System.Collections;

public class Hull : MonoBehaviour
{
	public ShipSystemsManager ssm;
	public float maxCapacity;
	public float armor;
	[SerializeField()]
	private float currentCapacity;
	
	public float unitsPerSecond;
	[SerializeField()]
	private bool isUpdating = false;
	[SerializeField()]
	private bool isImmune = false; //TODO
	private IEnumerator update;

	void Start ()
	{

	}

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
			float unitsPerCycle = unitsPerSecond / ssm.cyclesPerSecond;
			AddUnits(unitsPerCycle);
		}
		isUpdating = true;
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
}
