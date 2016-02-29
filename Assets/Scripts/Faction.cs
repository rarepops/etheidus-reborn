using UnityEngine;
using System.Collections;

public class Faction
{
	public int mainFaction;
	public float[] standing;

	public void Initialize ()
	{
		FactionManager.FM.CopyStanding(ref standing, mainFaction);
	}

	public string GetName ()
	{
		return FactionManager.FM.factionNames[mainFaction];
	}

	public string GetDescription ()
	{
		return FactionManager.FM.factionDescriptions[mainFaction];
	}

	public string GetAllies ()
	{
		return FactionManager.FM.factionAllies[mainFaction];
	}

	public string GetEnemies ()
	{
		return FactionManager.FM.factionEnemies[mainFaction];
	}
}
