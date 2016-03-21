using UnityEngine;
using System.Collections;

public class Faction
{
	public int mainFaction;
	public float[] standing;
	public string name
	{
		get
		{
			return FactionManager.FM.factionNames[mainFaction];
		}
	}
	public string description
	{
		get
		{
			return FactionManager.FM.factionDescriptions[mainFaction];
		}
	}
	public string allies
	{
		get
		{
			return FactionManager.FM.factionAllies[mainFaction];
		}
	}
	public string enemies
	{
		get
		{
			return FactionManager.FM.factionEnemies[mainFaction];
		}
	}
	public Sprite sprite
	{
		get
		{
			return FactionManager.FM.FindSprite(name);
		}
	}

	
	public void InitializeStanding ()
	{
		FactionManager.FM.CopyStanding(ref standing, mainFaction);
	}

	public Faction ()
	{
		mainFaction = 1;
		InitializeStanding();
	}

	public Faction (int factionID)
	{
		mainFaction = factionID;
		InitializeStanding();
	}
}
