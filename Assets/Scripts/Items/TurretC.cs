using UnityEngine;

[System.Serializable()]
public class TurretC : WeaponC
{
	[SerializeField()]
	protected float _turretDegreesPerSecond;
	public float turretDegreesPerSecond
	{
		get
		{
			return _turretDegreesPerSecond;
		}
		set
		{
			_turretDegreesPerSecond = value;
		}
	}

	[SerializeField()]
	protected float _gunDegreesPerSecond;
	public float gunDegreesPerSecond
	{
		get
		{
			return _gunDegreesPerSecond;
		}
		set
		{
			_gunDegreesPerSecond = value;
		}
	}

	[Range(0, 180)]
	[SerializeField()]
	protected float _maxGunAngle;
	public float maxGunAngle
	{
		get
		{
			return _maxGunAngle;
		}
		set
		{
			_maxGunAngle = value;
		}
	}


	public TurretC () : base()
	{
		this.turretDegreesPerSecond = 0;
		this.gunDegreesPerSecond = 0;
		this.maxGunAngle = 0;
	}

	public TurretC (TurretC turretC) : base(turretC)
	{
		this.turretDegreesPerSecond = turretC.turretDegreesPerSecond;
		this.gunDegreesPerSecond = turretC.gunDegreesPerSecond;
		this.maxGunAngle = turretC.maxGunAngle;
	}

	public TurretC (string[] entries, out int i) : base(entries, out i)
	{
		this.turretDegreesPerSecond = float.Parse(entries[i++]);
		this.gunDegreesPerSecond = float.Parse(entries[i++]);
		this.maxGunAngle = float.Parse(entries[i++]);
	}
}
