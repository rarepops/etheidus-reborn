using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;


public class FactionManager : MonoBehaviour
{
	public static FactionManager FM;

	public int factionsNumber;
	public List<string> factionNames;
	public List<string> factionDescriptions;
	public List<string> factionAllies;
	public List<string> factionEnemies;
	public Dictionary<string, Sprite> factionSprites;
	public float[][] factionStandings;


	void Awake ()
	{
		if (FM != null)
		{
			Destroy(FM);
		}
		else
		{
			FM = this;
		}
		DontDestroyOnLoad(this);

		Load();
	}

	public float GetStanding (Faction fa1, Faction fa2)
	{
		return fa1.standing[fa2.mainFaction];
	}

	public void CopyStanding (ref Faction fa, int factionID)
	{
		fa.standing = new float[factionsNumber];
		for (int i = 0; i < factionsNumber; i++)
		{
			fa.standing[i] = factionStandings[factionID][i];
		}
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
