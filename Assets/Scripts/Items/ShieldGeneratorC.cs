using UnityEngine;

[System.Serializable()]
public class ShieldGeneratorC : EquipmentC
{
	[SerializeField()]
	protected float _maxCapacity;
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
	protected float _currentCapacity;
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
	protected float _baseUnitsPerSecond;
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


	public ShieldGeneratorC () : base()
	{
		this.maxCapacity = 0;
		this.currentCapacity = 0;
		this.baseUnitsPerSecond = 0;
	}

	public ShieldGeneratorC (ShieldGeneratorC shieldC) : base(shieldC)
	{
		this.maxCapacity = shieldC.maxCapacity;
		this.currentCapacity = shieldC.currentCapacity;
		this.baseUnitsPerSecond = shieldC.baseUnitsPerSecond;
	}

	public ShieldGeneratorC (string[] entries, out int i) : base(entries, out i)
	{
		this.maxCapacity = float.Parse(entries[i++]);
		this.baseUnitsPerSecond = float.Parse(entries[i++]);
	}

	public override void Initialize ()
	{
		base.Initialize();
		currentCapacity = maxCapacity;
	}
}
