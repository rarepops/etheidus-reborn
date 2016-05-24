using UnityEngine;

[System.Serializable()]
public class ShotC : ItemC
{
	[SerializeField()]
	private float _shieldDamage;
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
	private float _hullDamage;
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
	private float _lifetime;
	public float lifetime
	{
		get
		{
			return _lifetime;
		}
		set
		{
			_lifetime = value;
		}
	}

	public ShotC ()
	{
		hullDamage = 0;
		shieldDamage = 0;
		lifetime = 0;
	}

	public ShotC (ShotC shot)
	{
		this.hullDamage = shot.hullDamage;
		this.shieldDamage = shot.shieldDamage;
		this.lifetime = shot.lifetime;
	}

	public ShotC (string[] entries, out int i) : base(entries, out i)
	{
		this.hullDamage = float.Parse(entries[i++]);
		this.shieldDamage = float.Parse(entries[i++]);
		this.lifetime = float.Parse(entries[i++]);
	}
}
