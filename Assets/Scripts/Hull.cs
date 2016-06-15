using UnityEngine;
using UnityEngine.UI;

[System.Serializable()]
public class Hull : MonoBehaviour
{
	[SerializeField()]
	private float _maxCapacity;
	public float maxCapacity
	{
		get
		{
			return _maxCapacity;
		}
		set
		{
			_maxCapacity = value;
		}
	}

	[SerializeField()]
	private float _currentCapacity;
	public float currentCapacity
	{
		get
		{
			return _currentCapacity;
		}
		set
		{
			_currentCapacity = value;
		}
	}

	/// <summary>
	/// Returns a value between 0 and 1.
	/// </summary>
	public float percentageCapacity
	{
		get
		{
			return currentCapacity / maxCapacity;
		}
	}

	[SerializeField()]
	private float _armor;
	public float armor
	{
		get
		{
			return _armor;
		}
		set
		{
			_armor = value;
		}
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

	public void RemoveUnits (float units, float penetrationFactor)
	{
		if (HasCapacity(units))
		{
			if (armor != 0)
			{
				if (penetrationFactor != 0)
				{
					float calculatedUnits = units * (penetrationFactor / armor);
					currentCapacity -= calculatedUnits;
				}
			}
			else
			{
				Debug.LogWarning("Armor is 0!");
				currentCapacity -= units;
			}
		}
		else
		{
			currentCapacity = -1;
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
}
