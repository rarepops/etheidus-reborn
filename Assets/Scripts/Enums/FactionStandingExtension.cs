using UnityEngine;
using System.Collections;

public static class FactionStandingExtension
{
	public static FactionStanding ToFactionStanding (this float standing)
	{
		if (standing < -30)
		{
			return FactionStanding.Hostile;
		}
		if (standing > 30)
		{
			return FactionStanding.Friendly;
		}
		return FactionStanding.Neutral;
	}

	public static FactionStanding ToFactionStanding (this int standing)
	{
		if (standing < -30)
		{
			return FactionStanding.Hostile;
		}
		if (standing > 30)
		{
			return FactionStanding.Friendly;
		}
		return FactionStanding.Neutral;
	}

	public static FactionStanding ToFactionStanding (this double standing)
	{
		if (standing < -30)
		{
			return FactionStanding.Hostile;
		}
		if (standing > 30)
		{
			return FactionStanding.Friendly;
		}
		return FactionStanding.Neutral;
	}

	public static FactionStanding ToFactionStanding (this decimal standing)
	{
		if (standing < -30)
		{
			return FactionStanding.Hostile;
		}
		if (standing > 30)
		{
			return FactionStanding.Friendly;
		}
		return FactionStanding.Neutral;
	}
}
