using UnityEngine;
using System.Collections.Generic;

public class TurretManager : MonoBehaviour, IDamageable, IDestroyable, IRepairable
{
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

	public float calculatedFireRate
	{
		get
		{
			if(turret != null && isAttached)
			{
				return turret.fireRate + turret.fireRate * turret.fireRateReliability;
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
					return turret.baseEnergyRequired * turret.barrelCount;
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
	}

	private List<GameObject> targets = new List<GameObject>(1);

	public void TakeDamage (GameObject source, float amount)
	{
		//TODO: Implement
	}

	public void DestroySequence ()
	{
		//TODO: Implement
	}

	public void Repair (float amount)
	{
		//TODO: implement
	}

	private void FetchTargets ()
	{

	}

	private void ComputeClosestTarget ()
	{

	}
}
