using UnityEngine;
using System.Collections;

public abstract class SubSystem : MonoBehaviour
{
	public ShipSystemsManager ssm;
	[Range(-1, 100)]
	public float health = 100;
	protected SubSystemStates states;

	public bool IsUpdating ()
	{
		return FlagsHelper.IsSet(states, SubSystemStates.Updating);
	}

	public bool IsRestarting ()
	{
		return FlagsHelper.IsSet(states, SubSystemStates.Restarting);
	}

	public bool IsDisabled ()
	{
		return FlagsHelper.IsSet(states, SubSystemStates.Disabled);
	}

	public bool IsImmune ()
	{
		return FlagsHelper.IsSet(states, SubSystemStates.Immune);
	}

	public bool IsRechargeDisabled ()
	{
		return FlagsHelper.IsSet(states, SubSystemStates.RechargeDisabled);
	}

	public void SetUpdating (bool x)
	{
		if (x)
		{
			FlagsHelper.Set(ref states, SubSystemStates.Updating);
		}
		else
		{
			FlagsHelper.Unset(ref states, SubSystemStates.Updating);
		}
	}

	public void SetRestarting (bool x)
	{
		if (x)
		{
			FlagsHelper.Set(ref states, SubSystemStates.Restarting);
		}
		else
		{
			FlagsHelper.Unset(ref states, SubSystemStates.Restarting);
		}
	}

	public void SetDisabled (bool x)
	{
		if (x)
		{
			FlagsHelper.Set(ref states, SubSystemStates.Disabled);
		}
		else
		{
			FlagsHelper.Unset(ref states, SubSystemStates.Disabled);
		}
	}

	public void SetRechargeDisabled (bool x)
	{
		if (x)
		{
			FlagsHelper.Set(ref states, SubSystemStates.RechargeDisabled);
		}
		else
		{
			FlagsHelper.Unset(ref states, SubSystemStates.RechargeDisabled);
		}
	}

	public void SetImmune (bool x)
	{
		if (x)
		{
			FlagsHelper.Set(ref states, SubSystemStates.Immune);
		}
		else
		{
			FlagsHelper.Unset(ref states, SubSystemStates.Immune);
		}
	}
}