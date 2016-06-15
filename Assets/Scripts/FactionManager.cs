using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Class that manages factions.
/// </summary>
/// TODO: 1) Rename these fucking methods, they suck dick
/// TODO: 2) Aid Faction class in implementing it's shit
public class FactionManager : MonoBehaviour
{
	public static FactionManager instance;

	[SerializeField()]
	private int _factionsNumber;
	public int factionsNumber
	{
		get
		{
			return _factionsNumber;
		}
		set
		{
			_factionsNumber = value;
		}
	}

	[SerializeField()]
	private List<string> factionNames;
	[SerializeField()]
	private List<string> factionDescriptions;
	[SerializeField()]
	private List<string> factionAllies;
	[SerializeField()]
	private List<string> factionEnemies;
	private Dictionary<string, Sprite> factionSprites;
	private float[][] factionStandings;


	void Awake ()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
        DontDestroyOnLoad(this);

		Load();
	}

	public string GetFactionName (int factionID)
	{
		return factionNames[factionID];
	}

	public string GetFactionDescription (int factionID)
	{
		return factionDescriptions[factionID];
	}

	public string GetFactionAllies (int factionID)
	{
		return factionAllies[factionID];
	}

	public string GetFactionEnemies (int factionID)
	{
		return factionEnemies[factionID];
	}

	public float GetStanding (Faction fa1, Faction fa2)
	{
		return fa1.GetStanding(fa2.mainFaction);
	}

	public void InitializeStanding (ref Faction fa, int factionID)
	{
		fa.SetStanding(factionStandings[factionID], factionsNumber);
	}

	public void CopyStanding (ref float[] standing, int factionID)
	{
		standing = new float[factionsNumber];
		for (int i = 0; i < factionsNumber; i++)
		{
			standing[i] = factionStandings[factionID][i];
		}
	}

	public FactionStanding FloatToStanding (float standing)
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

	public Faction IntToFaction (int factionID)
	{
		return new Faction(factionID);
	}
	
	public Sprite FindSprite (string spriteID)
	{
		if (factionSprites.ContainsKey(spriteID))
		{
			return factionSprites[spriteID];
		}
		Debug.LogWarning(spriteID + " does not have a sprite.");
		return factionSprites["Undefined"];
	}

	void Load ()
	{
		factionNames = new List<string>();
		factionDescriptions = new List<string>();
		factionAllies = new List<string>();
		factionEnemies = new List<string>();
		factionSprites = new Dictionary<string, Sprite>();

		TextAsset file = (TextAsset) Resources.Load("Text/Factions");
		if (file != null)
		{
			string line;
			StringReader theReader = new StringReader(file.text);
			factionsNumber = int.Parse(theReader.ReadLine());
			factionStandings = new float[factionsNumber][];
			Sprite[] tmpSprites = Resources.LoadAll<Sprite>("Sprites/Factions");
			foreach (Sprite sprite in tmpSprites)
			{
				factionSprites.Add(sprite.name, sprite);
			}
			short n = 0;
			do
			{
				line = theReader.ReadLine();
				factionNames.Add(line);
				line = theReader.ReadLine();
				factionDescriptions.Add(line);
				line = theReader.ReadLine();
				factionAllies.Add(line);
				line = theReader.ReadLine();
				factionEnemies.Add(line);
				line = theReader.ReadLine();
				++n;
			} while (n < factionsNumber);

			n = 0;
			file = (TextAsset) Resources.Load("Text/Factions Matrix");
			if (file != null)
			{
				theReader = new StringReader(file.text);
				do
				{
					line = theReader.ReadLine();
					string[] entries = line.Split(' ');
					if (entries.Length > 0)
					{
						factionStandings[n] = new float[factionsNumber];
						for (int i = 0; i < factionsNumber; i++)
						{
							factionStandings[n][i] = float.Parse(entries[i]);
						}
					}
					else
					{
						Debug.LogError("The line " + (n + 1) + " in Factions Matrix is empty.");
					}
					++n;
				} while (n < factionsNumber);
			}
			else
			{
				Debug.LogError("Factions Matrix.txt was not found!");
			}
			theReader.Close();
		}
		else
		{
			Debug.LogError("Factions.txt was not found!");
		}
	}
}

public enum FactionStanding
{
	Hostile,
	Neutral,
	Friendly
}
