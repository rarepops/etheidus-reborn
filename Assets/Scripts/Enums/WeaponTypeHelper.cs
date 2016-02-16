using UnityEngine;
using System.Collections;

public enum WeaponType
{
	Gun = 1,
	Turret = 2,
	Missile = 4,
	Torpedo = 8,
	Mine = 16,
	Countermeasure = 32
}

public static class WeaponTypeHelper
{
	public static void Set (ref WeaponType source, WeaponType destination)
	{
		destination = source;
	}

	public static bool IsGun (WeaponType destination)
	{
		return FlagsHelper.IsSet(destination, WeaponType.Gun);
	}

	public static bool IsTurret (WeaponType destination)
	{
		return FlagsHelper.IsSet(destination, WeaponType.Turret);
	}

	public static bool IsMissile (WeaponType destination)
	{
		return FlagsHelper.IsSet(destination, WeaponType.Missile);
	}

	public static bool IsTorpedo (WeaponType destination)
	{
		return FlagsHelper.IsSet(destination, WeaponType.Torpedo);
	}

	public static bool IsMine (WeaponType destination)
	{
		return FlagsHelper.IsSet(destination, WeaponType.Mine);
	}

	public static bool IsCountermeasure (WeaponType destination)
	{
		return FlagsHelper.IsSet(destination, WeaponType.Countermeasure);
	}

	public static void SetGun (WeaponType source,bool state)
	{
		if (state)
		{
			FlagsHelper.Set(ref source, WeaponType.Gun);
		}
		else
		{
			FlagsHelper.Unset(ref source, WeaponType.Gun);
		}
	}

	public static void SetTurret (WeaponType source, bool state)
	{
		if (state)
		{
			FlagsHelper.Set(ref source, WeaponType.Turret);
		}
		else
		{
			FlagsHelper.Unset(ref source, WeaponType.Turret);
		}
	}

	public static void SetMissile (WeaponType source, bool state)
	{
		if (state)
		{
			FlagsHelper.Set(ref source, WeaponType.Missile);
		}
		else
		{
			FlagsHelper.Unset(ref source, WeaponType.Missile);
		}
	}

	public static void SetTorpedo (WeaponType source, bool state)
	{
		if (state)
		{
			FlagsHelper.Set(ref source, WeaponType.Torpedo);
		}
		else
		{
			FlagsHelper.Unset(ref source, WeaponType.Torpedo);
		}
	}

	public static void SetMine (WeaponType source, bool state)
	{
		if (state)
		{
			FlagsHelper.Set(ref source, WeaponType.Mine);
		}
		else
		{
			FlagsHelper.Unset(ref source, WeaponType.Mine);
		}
	}

	public static void SetCountermeasure (WeaponType source, bool state)
	{
		if (state)
		{
			FlagsHelper.Set(ref source, WeaponType.Countermeasure);
		}
		else
		{
			FlagsHelper.Unset(ref source, WeaponType.Countermeasure);
		}
	}
}