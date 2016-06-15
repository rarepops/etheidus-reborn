using UnityEngine;
using System.Collections.Generic;

public class TurretManager : MonoBehaviour, IDamageable, IDestroyable, IRepairable
{
	public BarrelManager BM;

	[SerializeField()]
	public TurretC turret;

	[SerializeField()]
	public WeaponHardpoint weaponHardpoint;

	public bool isAttached
	{
		get
		{
			if(weaponHardpoint != null)
			{
				return true;
			}
			return false;
		}
	}

	public float maxTurretAngle
	{
		get
		{
			if(isAttached)
			{
				return weaponHardpoint.maxTurretAngle;
			}
			return 180;
		}
	}

	[SerializeField()]
	private float _range;
	public float range
	{
		get
		{
			if(turret != null)
			{
				if(projectile.GetComponent<Projectile>().projectile.shotType == ShotType.Projectile)
				{
					return force * projectile.GetComponent<Projectile>().projectile.lifetime * GameMaster.GLOBAL_SCALE;
				}
				else
				{
					return _range * GameMaster.GLOBAL_SCALE;
				}
			}
			return float.MaxValue;
		}
	}

	[SerializeField()]
	private float _force;
	public float force
	{
		get
		{
			return _force;
		}
		set
		{
			_force = value;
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

	/// <summary>
	/// Converts fireRateErrorPercent into fireRateError 
	/// </summary>
	public float calculatedFireRateError
	{
		get
		{
			if(turret != null)
			{
				return Random.Range(0f, turret.fireRate * turret.fireRateErrorPercent / 100f);
			}
			return 0;
		}
	}

	/// <summary>
	/// Calculates the actual fire rate, accounting for the fireRateError. 
	/// Returns the delay between shots.
	/// <para>60 shots/minute -> 1 second between shots</para>
	/// <para>180 shots/minute -> 0.33 seconds between shots</para>
	/// </summary>
	public float calculatedFireRate
	{
		get
		{
			if(turret != null && isAttached)
			{
				if(fireAllBarrels)
				{
					return 60 / (turret.fireRate / barrelCount - calculatedFireRateError);
				}
				return 60 / (turret.fireRate - calculatedFireRateError);
			}
			return 0;
		}
	}

	public float calculatedEnergyRequired
	{
		get
		{
			if(turret != null && isAttached)
			{
				if(fireAllBarrels)
				{
					return turret.baseEnergyRequired * barrelCount;
				}
				return turret.baseEnergyRequired;
			}
			return 0;
		}
	}

	[SerializeField()]
	private GameObject _target;
	public GameObject target
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
		}
	}

	[SerializeField()]
	private GameObject _gun;
	public GameObject gun
	{
		get
		{
			return _gun;
		}
		set
		{
			_gun = value;
		}
	}

	[SerializeField()]
	private GameObject _projectile;
	public GameObject projectile
	{
		get
		{
			return _projectile;
		}
		set
		{
			_projectile = value;
		}
	}

	[SerializeField()]
	private bool _canFire;
	public bool canFire
	{
		get
		{
			return _canFire;
		}
		set
		{
			_canFire = value;
		}
	}

	[SerializeField()]
	private bool _fireAllBarrels;
	public bool fireAllBarrels
	{
		get
		{
			return _fireAllBarrels;
		}
		set
		{
			_fireAllBarrels = value;
		}
	}


	void Awake ()
	{
		gun = transform.GetChild(0).gameObject;
		weaponHardpoint = transform.parent.GetComponent<WeaponHardpoint>();
		BM.TM = this;
	}

	public void TakeDamage (GameObject source, float amount, float penetrationFactor)
	{
		//TODO: Implement
	}

	public void DestroySequence ()
	{
		//TODO: Implement
	}

	public void Repair (float amount)
	{
		//TODO: Implement
	}

	private void FetchTargets ()
	{

	}

	private void ComputeClosestTarget ()
	{

	}
}
