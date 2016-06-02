using UnityEngine;

[System.Serializable()]
public class ProjectileC : ShotC
{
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
}
