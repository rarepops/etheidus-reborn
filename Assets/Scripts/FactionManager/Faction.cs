using UnityEngine;
using System.Collections;

/// <summary>
/// Class that holds information about a faction.
/// </summary>
/// TODO: 1) Implement a way to have faction standing overriden by events (equipment, dealing damage to friendly/neutral targets)
[System.Serializable()]
public class Faction
{
	[SerializeField()]
	private int _mainFactionID;
	public int mainFactionID
	{
		get
		{
			return _mainFactionID;
		}
		set
		{
			_mainFactionID = value;
		}
	}

	public bool isPlayer
	{
		get
		{
			if (mainFactionID == -1)
			{
				return true;
			}
			return false;
		}
	}

	[SerializeField()]
	private string _name;
	public string name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	[SerializeField()]
	private string _description;
	public string description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}

	[SerializeField()]
	private string _allies;
	public string allies
	{
		get
		{
			return _allies;
		}
	}

	[SerializeField()]
	private string _enemies;
	public string enemies
	{
		get
		{
			return _enemies;
		}
	}

	[SerializeField()]
	private Sprite _sprite;
	public Sprite sprite
	{
		get
		{
			return _sprite;
		}
		set
		{
			_sprite = value;
		}
	}

	[SerializeField()]
	private float[] standing;

	[SerializeField()]
	private int[] wanted;


	public float GetCalculatedStanding (int factionID)
	{
		return wanted[factionID] != 0 ? -100 : standing[factionID];
	}

	public float[] GetStanding ()
	{
		return standing;
	}

	public float GetStanding (int factionID)
	{
		return standing[factionID];
	}

	public void SetStading (int factionID, float value)
	{
		standing[factionID] = value;
	}

	public void SetStanding (float[] standing)
	{
		this.standing = new float[FactionManager.factionsNumber];
		for (int i = 0; i < standing.Length; i++)
		{
			this.standing[i] = standing[i];
		}
	}

	public int[] GetWanted ()
	{
		return wanted;
	}

	public int GetWanted (int factionID)
	{
		return wanted[factionID];
	}

	public void SetWanted (int factionID, int value)
	{
		wanted[factionID] = value;
	}

	public void UpdateWanted ()
	{
		for (int i = 0; i < wanted.Length; ++i)
		{
			if (wanted[i] > 0)
			{
				--wanted[i];
			}
			if (wanted[i] < 0)
			{
				Debug.LogWarning("Wanted is lower than 0! " + this);
				wanted[i] = 0;
			}
		}
	}

	public string ComputeStandingString (FactionStanding factionStanding)
	{
		string tmpString = "";
		int tmpFactions = 0;

		// If mainFactionID >= 3, we will ignore adding the Friendly, Neutral and Hostile factions
		int factionsDelta = 0;
		if (mainFactionID >= 3)
		{
			factionsDelta = 3;
		}
		for (int i = factionsDelta; i < standing.Length; ++i)
		{
			if (standing[i].ToFactionStanding() == factionStanding && i != mainFactionID)
			{
				++tmpFactions;
				tmpString += FactionManager.instance.GetFactionName(i) + ", ";
			}
		}
		if (tmpString == string.Empty)
		{
			tmpString = "None";
		}
		else
		{
			if (tmpFactions == standing.Length - factionsDelta - 1)
			{
				tmpString = "All";
			}
			else
			{
				tmpString = tmpString.TrimEnd(new char[] { ',', ' ' });
			}
		}
		return tmpString;
	}

	public void InitializeStanding ()
	{
		FactionManager.instance.CopyStanding(ref standing, mainFactionID);
		wanted = new int[FactionManager.factionsNumber];
	}

	public Faction ()
	{
		this.mainFactionID = 1;
		this.name = "";
		this.description = "";
		this._allies = "";
		this._enemies = "";
	}

	public Faction (int factionID, bool isPlayer = false)
	{
		this.mainFactionID = factionID;
		InitializeStanding();
		this.name = FactionManager.instance.GetFactionName(mainFactionID);
		this.description = FactionManager.instance.GetFactionDescription(mainFactionID);
		this._allies = ComputeStandingString(FactionStanding.Friendly);
		this._enemies = ComputeStandingString(FactionStanding.Hostile);
		if (isPlayer)
		{
			this.mainFactionID = -1;
		}
	}
}
