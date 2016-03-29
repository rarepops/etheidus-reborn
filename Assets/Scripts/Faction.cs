using UnityEngine;
using System.Collections;

/// <summary>
/// Class that holds information about a faction.
/// </summary>
/// TODO: 1) Implement a way to have faction standing overriden by events (equipment, dealing damage to friendly/neutral targets)
public class Faction
{
	[SerializeField()]
	private int _mainFaction;
	public int mainFaction
	{
		get
		{
			return _mainFaction;
		}
		set
		{
			_mainFaction = value;
		}
	}

	private float[] standing;
	public string name
	{
		get
		{
			return FactionManager.FM.GetFactionName(mainFaction);
		}
	}
	public string description
	{
		get
		{
			return FactionManager.FM.GetFactionDescription(mainFaction);
		}
	}
	public string allies
	{
		get
		{
			return FactionManager.FM.GetFactionAllies(mainFaction);
		}
	}
	public string enemies
	{
		get
		{
			return FactionManager.FM.GetFactionEnemies(mainFaction);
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

	public float GetStanding (int factionID)
	{
		return standing[factionID];
	}

	public void SetStanding(float[] standing,int factionsNumber)
	{
		this.standing = new float[factionsNumber];
		for (int i = 0; i < factionsNumber; i++)
		{
			this.standing[i] = standing[i];
		}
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
