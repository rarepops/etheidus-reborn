using UnityEngine;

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
	private float _fireRateErrorPercent;
	public float fireRateErrorPercent
	{
		get
		{
			return _fireRateErrorPercent;
		}
		set
		{
			_fireRateErrorPercent = value;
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
	

	public WeaponC ():base()
    {
		this.fireRate = 0;
		this.fireRateErrorPercent = 0;
		this.shotsPerVolley = 0;
		this.baseEnergyRequired = 0;
		this.spreadAngle = 0;
		this.weaponType = 0;
		this.shotType = 0;
    }

    public WeaponC (WeaponC weaponC) : base(weaponC)
    {
		this.fireRate = weaponC.fireRate;
		this.fireRateErrorPercent = weaponC.fireRateErrorPercent;
		this.shotsPerVolley = weaponC.shotsPerVolley;
		this.baseEnergyRequired = weaponC.baseEnergyRequired;
		this.spreadAngle = weaponC.spreadAngle;
		this.weaponType = weaponC.weaponType;
		this.shotType = weaponC.shotType;
	}

    public WeaponC (string[] entries, out int i) : base(entries, out i)
    {
		// TODO: HERE
    }
}
