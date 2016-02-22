using UnityEngine;
using System.Collections;

public class FactionAI : Faction
{
	public int factionNumber;

	public string GetName ()
	{
		return FactionManager.FM.factionNames[factionNumber];
	}

	public string GetDescription ()
	{
		return FactionManager.FM.factionDescriptions[factionNumber];
	}

	public string GetAllies ()
	{
		return FactionManager.FM.factionAllies[factionNumber];
	}

	public string GetEnemies ()
	{
		return FactionManager.FM.factionEnemies[factionNumber];
	}
}
