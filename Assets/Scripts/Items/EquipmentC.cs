using UnityEngine;

[System.Serializable()]
public abstract class EquipmentC : ItemC
{
	[SerializeField()]
	protected float _maxHealth;
	public float maxHealth
	{
		get
		{
			return _maxHealth;
		}
		set
		{
			_maxHealth = value;
		}
	}

	[SerializeField()]
	protected float _health;
	public float currentHealth
	{
		get
		{
			return _health;
		}
		set
		{
			_health = value;
		}
	}

	/// <summary>
	/// Returns a value between 0 and 1.
	/// </summary>
	public float percentageHealth
	{
		get
		{
			return currentHealth / maxHealth;
		}
	}

	[SerializeField()]
	protected SizeClass _sizeClass;
	public SizeClass sizeClass
	{
		get
		{
			return _sizeClass;
		}
		set
		{
			_sizeClass = value;
		}
	}

	[SerializeField()]
	protected EquipmentType _equipmentType;
	public EquipmentType equipmentType
	{
		get
		{
			if (_equipmentType == EquipmentType.Undefined)
			{
				Debug.LogWarning(this + " enum is Undefined.");
			}
			return _equipmentType;
		}
		set
		{
			_equipmentType = value;
		}
	}


	public EquipmentC () : base()
	{
		this.maxHealth = 0;
		this.equipmentType = 0;
	}

	public EquipmentC (string description, int id, string name, Sprite icon, GameObject model, float minPrice, float volume, float mass, float maxHealth, EquipmentType equipmentType) : base(description, id, name, icon, model, minPrice, volume, mass)
	{
		this.maxHealth = maxHealth;
		this.equipmentType = equipmentType;
	}

	public EquipmentC (EquipmentC equipment) : base(equipment)
	{
		this.maxHealth = equipment.currentHealth;
		this.equipmentType = equipment.equipmentType;
	}

	public EquipmentC (string[] entries, out int i) : base(entries, out i)
	{
		this.maxHealth = float.Parse(entries[i++]);
		this.equipmentType = (EquipmentType) int.Parse(entries[i++]);
	}

	public virtual void Initialize ()
	{
		currentHealth = maxHealth;
	}
}