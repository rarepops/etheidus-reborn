using UnityEngine;

[System.Serializable()]
public abstract class ShotC : ItemC
{
	[SerializeField()]
	protected float _shieldDamage;
	public float shieldDamage
	{
		get
		{
			return _shieldDamage;
		}
		set
		{
			_shieldDamage = value;
		}
	}

	[SerializeField()]
	protected float _hullDamage;
	public float hullDamage
	{
		get
		{
			return _hullDamage;
		}
		set
		{
			_hullDamage = value;
		}
	}

	[SerializeField()]
	protected float _penetrationFactor;
	public float penetrationFactor
	{
		get
		{
			if (_penetrationFactor == 0)
			{
				Debug.LogError(this + " penetration factor is 0!");
				return 1;
			}
			return _penetrationFactor;
		}
		set
		{
			_penetrationFactor = value;
		}
	}

	[SerializeField()]
	protected DamageType _damageType;
	public DamageType damageType
	{
		get
		{
			if(_damageType == DamageType.Undefined)
			{
				Debug.LogWarning(this + " enum is Undefined.");
			}
			return _damageType;
		}
		set
		{
			_damageType = value;
		}
	}

	[SerializeField()]
	protected ShotType _shotType;
	public ShotType shotType
	{
		get
		{
			if(_shotType == ShotType.Undefined)
			{
				Debug.LogWarning(this + " enum is Undefined.");
			}
			return _shotType;
		}
		set
		{
			_shotType = value;
		}
	}

	[SerializeField()]
	protected GameObject _muzzleFlash;
	public GameObject muzzleFlash
	{
		get
		{
			return _muzzleFlash;
		}
		set
		{
			_muzzleFlash = value;
		}
	}

	[SerializeField()]
	protected GameObject _explosion;
	public GameObject explosion
	{
		get
		{
			return _explosion;
		}
		set
		{
			_explosion = value;
		}
	}


	public ShotC ():base()
	{
		hullDamage = 0;
		shieldDamage = 0;
		shotType = ShotType.Undefined;
	}

	public ShotC (ShotC shot) :base(shot)
	{
		this.hullDamage = shot.hullDamage;
		this.shieldDamage = shot.shieldDamage;
		this.shotType = shot.shotType;
	}

	public ShotC (string[] entries, out int i) : base(entries, out i)
	{
		this.hullDamage = float.Parse(entries[i++]);
		this.shieldDamage = float.Parse(entries[i++]);
		this.shotType = (ShotType) int.Parse(entries[i++]);
	}
}
