using UnityEngine;

[System.Serializable()]
public class EquipmentC : ItemC
{
	[SerializeField()]
	private float _health;
	public float health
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

	[SerializeField()]
	private float _maxHealth;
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
	public int _equipmentTypeID;
	public EquipmentType equipmentType
	{
		get
		{
			return (EquipmentType) _equipmentTypeID;
		}
		set
		{
			_equipmentTypeID = (int) value;
		}
	}

	public EquipmentC () : base()
	{
		this.maxHealth = 0;
		this.equipmentType = 0;
	}

	public EquipmentC (string description, int id, string name, Sprite icon, GameObject container, GameObject model, float minPrice, float volume, float mass, float maxHealth, EquipmentType equipmentType) : base(description, id, name, icon, container, model, minPrice, volume, mass)
	{
		this.container = model;
		this.maxHealth = maxHealth;
		this.equipmentType = equipmentType;
	}

	public EquipmentC (EquipmentC equipment) : base(equipment)
	{
		this.container = equipment.model;
		this.maxHealth = equipment.health;
		this.equipmentType = equipment.equipmentType;
	}

	public EquipmentC (string[] entries, out int i) : base(entries, out i)
	{
		this.container = model;
		this.maxHealth = float.Parse(entries[i++]);
		this.equipmentType = (EquipmentType) int.Parse(entries[i++]);
	}

	public void Initialize ()
	{
		health = maxHealth;
	}
}