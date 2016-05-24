using UnityEngine;

[System.Serializable()]
public abstract class WeaponC : EquipmentC
{
	[SerializeField()]
	private float _fireRate;
	public float fireRate
	{
		get
		{
			return _fireRate;
		}
		set
		{
			_fireRate = value;
		}
	}

	[SerializeField()]
	private float _fireRateReliability;
	public float fireRateReliability
	{
		get
		{
			return _fireRateReliability;
		}
		set
		{
			_fireRateReliability = value;
		}
	}

	[SerializeField()]
	private int _barrelCount;
	public int barrelCount
	{
		get
		{
			return _barrelCount;
		}
		set
		{
			_barrelCount = value;
		}
	}

	[SerializeField()]
	private int _shotsPerVolley;
	public int shotsPerVolley
	{
		get
		{
			return _shotsPerVolley;
		}
		set
		{
			_shotsPerVolley = value;
		}
	}

	[SerializeField()]
	private float _baseEnergyRequired;
	public float baseEnergyRequired
	{
		get
		{
			return _baseEnergyRequired;
		}
		set
		{
			_baseEnergyRequired = value;
		}
	}

	[SerializeField()]
	private bool _trueShot;
	public bool trueShot
	{
		get
		{
			return _trueShot;
		}
		set
		{
			_trueShot = value;
		}
	}

	[SerializeField()]
	private float _spreadAngle;
	public float spreadAngle
	{
		get
		{
			return _spreadAngle;
		}
		set
		{
			_spreadAngle = value;
		}
	}

	[SerializeField()]
	private int _weaponTypeID;
	public WeaponType weaponType
	{
		get
		{
			return (WeaponType) _weaponTypeID;
		}
		set
		{
			_weaponTypeID = (int) value;
		}
	}

	[SerializeField()]
	private int _shotTypeID;
	public ShotType shotType
	{
		get
		{
			return (ShotType) _shotTypeID;
		}
		set
		{
			_shotTypeID = (int) value;
		}
	}

	
	public WeaponC () : base()
	{
		this.fireRate = 0;
		this.fireRateReliability = 0;
		this.barrelCount = 0;
		this.shotsPerVolley = 0;
		this.baseEnergyRequired = 0;
		this.trueShot = false;
		this.spreadAngle = 0;
		this.weaponType = 0;
		this.shotType = 0;
	}

	public WeaponC (WeaponC weaponC) : base(weaponC)
	{
		this.fireRate = weaponC.fireRate;
		this.fireRateReliability = weaponC.fireRateReliability;
		this.barrelCount = weaponC.barrelCount;
		this.shotsPerVolley = weaponC.shotsPerVolley;
		this.baseEnergyRequired = weaponC.baseEnergyRequired;
		this.trueShot = weaponC.trueShot;
		this.spreadAngle = weaponC.spreadAngle;
		this.weaponType = weaponC.weaponType;
		this.shotType = weaponC.shotType;
	}

	public WeaponC (string[] entries, out int i) : base(entries, out i)
	{
		this.fireRate = float.Parse(entries[i++]);
		this.fireRateReliability = float.Parse(entries[i++]);
		this.barrelCount = int.Parse(entries[i++]);
		this.shotsPerVolley = int.Parse(entries[i++]);
		this.baseEnergyRequired = float.Parse(entries[i++]);
		this.trueShot = bool.Parse(entries[i++]);
		this.spreadAngle = float.Parse(entries[i++]);
		this.weaponType = (WeaponType) int.Parse(entries[i++]);
		this.shotType = (ShotType) int.Parse(entries[i++]);
	}
}
