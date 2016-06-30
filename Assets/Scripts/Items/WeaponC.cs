using UnityEngine;

[System.Serializable()]
public abstract class WeaponC : EquipmentC
{
	[SerializeField()]
	protected float _fireRate;
	public float fireRate
	{
		get
		{
			if (_fireRate >= 0.5f)
			{
				return _fireRate;
			}
			Debug.Log(itemName + " firerate is too low! ");
			return 0.5f;
		}
		set
		{
			_fireRate = value;
		}
	}

	/// <summary>
	/// Lower is better. Values from 0 to 50.
	/// </summary>
	[Range(0,50)]
	[SerializeField()]
	protected float _fireRateErrorPercent;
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
	protected int _shotsPerVolley;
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
	protected float _baseEnergyRequired;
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
	protected bool _trueShot;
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
	protected float _spreadAngle;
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
	protected WeaponType _weaponType;
	public WeaponType weaponType
	{
		get
		{
			return _weaponType;
		}
		set
		{
			_weaponType = value;
		}
	}
	

	public WeaponC () : base()
	{
		this.fireRate = 0;
		this.fireRateErrorPercent = 0;
		this.shotsPerVolley = 0;
		this.baseEnergyRequired = 0;
		this.trueShot = false;
		this.spreadAngle = 0;
		this.weaponType = 0;
	}

	public WeaponC (WeaponC weaponC) : base(weaponC)
	{
		this.fireRate = weaponC.fireRate;
		this.fireRateErrorPercent = weaponC.fireRateErrorPercent;
		this.shotsPerVolley = weaponC.shotsPerVolley;
		this.baseEnergyRequired = weaponC.baseEnergyRequired;
		this.trueShot = weaponC.trueShot;
		this.spreadAngle = weaponC.spreadAngle;
		this.weaponType = weaponC.weaponType;
	}

	public WeaponC (string[] entries, out int i) : base(entries, out i)
	{
		this.fireRate = float.Parse(entries[i++]);
		this.fireRateErrorPercent = float.Parse(entries[i++]);
		this.shotsPerVolley = int.Parse(entries[i++]);
		this.baseEnergyRequired = float.Parse(entries[i++]);
		this.trueShot = bool.Parse(entries[i++]);
		this.spreadAngle = float.Parse(entries[i++]);
		this.weaponType = (WeaponType) int.Parse(entries[i++]);
	}
}
