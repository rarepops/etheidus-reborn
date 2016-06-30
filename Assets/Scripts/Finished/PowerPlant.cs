using UnityEngine;
using UnityEngine.UI;

[System.Serializable()]
public class PowerPlant : MonoBehaviour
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
	private float _baseUnitsPerSecond;
	public float baseUnitsPerSecond
	{
		get
		{
			if (_baseUnitsPerSecond == 0)
			{
				return maxCapacity / 45f;
			}
			return _baseUnitsPerSecond;
		}
		set
		{
			_baseUnitsPerSecond = value;
		}
	}

	[SerializeField()]
	private float _deltaUnitsPerSecond;
	public float deltaUnitsPerSecond
	{
		get
		{
			return _deltaUnitsPerSecond;
		}
		set
		{
			_deltaUnitsPerSecond = value;
		}
	}

	public float calculatedUnitsPerSecond
	{
		get
		{
			return baseUnitsPerSecond + deltaUnitsPerSecond;
		}
	}

	[SerializeField()]
	private float _regenTimeDisabled;
	public float regenTimeDisabled
	{
		get
		{
			return _regenTimeDisabled;
		}
		set
		{
			_regenTimeDisabled = value;
		}
	}

	public bool isRegenDisabled
	{
		get
		{
			return regenTimeDisabled > 0 ? true : false;
		}
	}
	

	void Update ()
	{
		if (isRegenDisabled)
		{
			regenTimeDisabled -= Time.deltaTime;
		}
		else
		{
			regenTimeDisabled = 0;
			AddUnits(calculatedUnitsPerSecond * Time.deltaTime);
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

	public void RemoveUnits (float units, out bool unitsRemoved)
	{
		unitsRemoved = false;
		if (HasCapacity(units))
		{
			currentCapacity -= units;
			unitsRemoved = true;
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
